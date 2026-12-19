# <copyright file="resolve-details.py" company="River-Mochi">
# Copyright (C) 2026 River-Mochi.
# Licensed under the GNU General Public License v3.0 or later,
# with the Cities: Skylines II Linking Exception.
# See LICENSE and LICENSE-EXCEPTION in the project root.
# Copyright and license notices MUST be preserved.
# ================= </copyright> ======================

"""Resolve the material library, surface users, texture alpha and DXBC evidence."""
import ctypes
import io
import json
import struct
import sys
import zipfile
from collections import Counter
from pathlib import Path

sys.path.insert(0, sys.argv[1])
import UnityPy
import texture2ddecoder
from UnityPy.export.ShaderConverter import ShaderProgram
from UnityPy.helpers import CompressionHelper
from UnityPy.streams import EndianBinaryReader

game, out = Path(sys.argv[2]), Path(sys.argv[3])
env = UnityPy.load(str(game / "resources.assets"))
res = env.file

def save(name, data):
    (out / name).write_text(json.dumps(data, indent=2) + "\n", encoding="utf-8", newline="\n")

class Reader:
    def __init__(self, data):
        self.f = io.BytesIO(data)
    def unpack(self, fmt):
        return struct.unpack("<" + fmt, self.f.read(struct.calcsize("<" + fmt)))
    def integer(self):
        return self.unpack("i")[0]
    def align(self):
        self.f.seek((self.f.tell() + 3) & ~3)
    def string(self):
        value = self.f.read(self.integer()).decode("utf-8")
        self.align()
        return value
    def pptr(self):
        file, path = self.unpack("iq")
        return {"file": file, "path": path}
    def mono(self):
        self.pptr()
        self.unpack("B")
        self.align()
        script = self.pptr()
        return self.string(), script

r = Reader(res.objects[128852].get_raw_data())
name, script = r.mono()
assert name == "AssetDatabaseResources"
for _ in range(8):
    r.pptr()
library = []
for _ in range(r.integer()):
    row = {"hash": r.integer(), "material": r.pptr(), "no_decal": r.pptr(), "vt": r.unpack("B")[0]}
    r.align()
    row["mip_bias"] = r.integer()
    row["stacks"] = [[r.string() for _ in range(r.integer())] for _ in range(r.integer())]
    ptr = row["material"]
    assert ptr["file"] == 0
    row["name"] = res.objects[ptr["path"]].peek_name()
    library.append(row)
save("material-library.json", library)
print("Template 21:", [x for x in library if x["hash"] == 21], flush=True)

with zipfile.ZipFile(game / "Content/Game/Blob.cok") as z:
    surface_names = [n for n in z.namelist() if n.startswith("Invisible") and n.endswith(".Material")]
    hashes = {n: z.read(n + ".cid").decode() for n in surface_names}
    # Colossal.Hash128.ToString writes the low nibble first, unlike UUID formatting.
    patterns = {n: bytes.fromhex("".join(h[i + 1] + h[i] for i in range(0, 32, 2))) for n, h in hashes.items()}
    users = []
    for obj in res.objects.values():
        if obj.type.name != "MonoBehaviour":
            continue
        raw = obj.get_raw_data()
        matched = [n for n, b in patterns.items() if b in raw]
        if matched:
            r = Reader(raw)
            name, script = r.mono()
            row = {"path_id": obj.path_id, "name": name, "script": script, "surface_matches": matched}
            # Resolve the MonoScript class before interpreting RenderPrefab layout.
            ms = obj.assets_file.externals[script["file"] - 1] if script["file"] else None
            row["script_file"] = str(ms.path) if ms else "resources.assets"
            # RenderPrefab and NetPiecePrefab share these serialized base fields.
            active, version, prefab_format = r.unpack("iii")
            components = [r.pptr() for _ in range(r.integer())]
            geometry = r.f.read(16)
            surfaces = [r.f.read(16) for _ in range(r.integer())]
            hash_text = lambda b: "".join(f"{v:02x}"[::-1] for v in b)
            row.update(active=active, version=version, prefab_format=prefab_format,
                       components=components, geometry_id=hash_text(geometry),
                       surface_ids=[hash_text(b) for b in surfaces])
            users.append(row)
    geometry_ids = {u["geometry_id"] for u in users}
    geometry_names = {}
    for n in z.namelist():
        if n.endswith(".Geometry.cid"):
            content_id = z.read(n).decode()
            if content_id in geometry_ids:
                geometry_names[content_id] = n[:-4]
    for row in users:
        row["geometry_entry"] = geometry_names.get(row["geometry_id"])
    save("surface-users.json", users)
    print("Surface users:", [(x["path_id"], x["name"]) for x in users], flush=True)
    textures = []
    for n in z.namelist():
        if not (n.startswith("PathwayLane_") or n.startswith("PathwayLaneOneway_")) or not n.endswith(".Texture2D"):
            continue
        raw = z.read(n)
        r = Reader(raw)
        version, width, height = r.unpack("HHH")
        depth = r.unpack("H")[0] if version >= 4 else 1
        mips = r.unpack("B")[0]
        if version >= 3:
            fmt = r.unpack("B")[0]
        else:
            length = r.unpack("B")[0]
            fmt = r.f.read(length).decode()
        dimension = r.unpack("B")[0] if version >= 4 else 2
        sampler = r.unpack("BBB") if version >= 2 else (2, 0, 16)
        payload = r.f.read()
        row = {"entry": n, "asset_id": z.read(n + ".cid").decode(), "version": version, "width": width, "height": height, "mips": mips, "format": fmt, "sampler": sampler, "payload_offset": len(raw) - len(payload)}
        if fmt in (100, 101, "RGBA_DXT5_SRGB", "RGBA_DXT5_UNorm") and version <= 4:
            pixels = texture2ddecoder.decode_bc3(payload[:((width+3)//4)*((height+3)//4)*16], width, height)
            hist = Counter(pixels[3::4])
            row["top_mip_alpha_histogram"] = dict(sorted(hist.items()))
            row["top_mip_alpha_range"] = [min(hist), max(hist)]
            mip_offset = 0
            row["mip_alpha_ranges"] = []
            for mip in range(mips):
                w, h = max(1, width >> mip), max(1, height >> mip)
                size = ((w + 3) // 4) * ((h + 3) // 4) * 16
                rgba = texture2ddecoder.decode_bc3(payload[mip_offset:mip_offset + size], w, h)
                alpha = rgba[3::4]
                row["mip_alpha_ranges"].append([mip, min(alpha), max(alpha)])
                mip_offset += size
            assert mip_offset == len(payload)
        textures.append(row)
    save("texture-alpha.json", textures)
    print("Textures:", [(t["entry"], t.get("mip_alpha_ranges")) for t in textures], flush=True)

shader = res.objects[606].read()
shader_tree = res.objects[606].read_typetree()
material = res.objects[111].read_typetree()
props = shader_tree["m_ParsedForm"]["m_PropInfo"]["m_Props"]
save("shader-summary.json", {
    "shader": shader_tree["m_ParsedForm"]["m_Name"],
    "shader_path_id": 606, "template_path_id": 111,
    "properties": [{"name": p["m_Name"], "type": p["m_Type"], "default": [p[f"m_DefValue[{i}]"] for i in range(4)]} for p in props],
    "template_keywords": material["m_ValidKeywords"], "template_queue": material["m_CustomRenderQueue"],
    "template_floats": dict(material["m_SavedProperties"]["m_Floats"]),
    "template_colors": dict(material["m_SavedProperties"]["m_Colors"]),
    "passes": [{"name": p["m_State"]["m_Name"], "blend": p["m_State"]["rtBlend0"], "zWrite": p["m_State"]["zWrite"], "zTest": p["m_State"]["zTest"]} for p in shader_tree["m_ParsedForm"]["m_SubShaders"][0]["m_Passes"]]
})

# D3DDisassemble only reads compiled programs. COM blobs are released after use.
dll = ctypes.WinDLL("d3dcompiler_47.dll")
disasm = dll.D3DDisassemble
disasm.argtypes = [ctypes.c_void_p, ctypes.c_size_t, ctypes.c_uint, ctypes.c_char_p, ctypes.POINTER(ctypes.c_void_p)]
disasm.restype = ctypes.c_long
index = []
for platform, offsets, compressed, decompressed in zip(shader.platforms, shader.offsets, shader.compressedLengths, shader.decompressedLengths):
    for segment, (offset, size, fullsize) in enumerate(zip(offsets, compressed, decompressed)):
        payload = CompressionHelper.decompress_lz4(bytes(shader.compressedBlob)[offset:offset+size], fullsize)
        programs = ShaderProgram(EndianBinaryReader(payload, endian="<"), shader.object_reader.version)
        for i, sub in enumerate(programs.m_SubPrograms):
            code = bytes(sub.m_ProgramCode)
            start = code.find(b"DXBC")
            if start < 0:
                continue
            code = code[start:]
            blob = ctypes.c_void_p()
            hr = disasm(code, len(code), 0, None, ctypes.byref(blob))
            if hr != 0:
                continue
            table = ctypes.cast(blob, ctypes.POINTER(ctypes.POINTER(ctypes.c_void_p))).contents
            pointer = ctypes.WINFUNCTYPE(ctypes.c_void_p, ctypes.c_void_p)(table[3])(blob)
            length = ctypes.WINFUNCTYPE(ctypes.c_size_t, ctypes.c_void_p)(table[4])(blob)
            text = ctypes.string_at(pointer, length).rstrip(b"\x00").decode("utf-8")
            ctypes.WINFUNCTYPE(ctypes.c_ulong, ctypes.c_void_p)(table[2])(blob)
            filename = f"shader-606-{platform}-{segment}-{i}.asm.txt"
            (out / filename).write_text(text.replace("\r\n", "\n"), encoding="utf-8", newline="\n")
            index.append({"file": filename, "type": str(sub.m_ProgramType), "keywords": sub.m_Keywords})
save("shader-disassembly-index.json", index)
print("Disassembled variants:", len(index), flush=True)
