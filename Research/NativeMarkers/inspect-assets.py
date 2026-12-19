# <copyright file="inspect-assets.py" company="River-Mochi">
# Copyright (C) 2026 River-Mochi.
# Licensed under the GNU General Public License v3.0 or later,
# with the Cities: Skylines II Linking Exception.
# See LICENSE and LICENSE-EXCEPTION in the project root.
# Copyright and license notices MUST be preserved.
# ================= </copyright> ======================

"""Read-only inspection of the installed native marker assets.

UnityPy is optional for Unity resource inspection; supply its directory with
--packages. The game installation is never written to.
"""
import argparse
import io
import json
import re
import struct
import sys
import zipfile
from pathlib import Path


def save(path, value):
    path.write_text(json.dumps(value, indent=2, ensure_ascii=False) + "\n", encoding="utf-8", newline="\n")


def read_surface(data):
    f = io.BytesIO(data)

    def unpack(fmt):
        return struct.unpack("<" + fmt, f.read(struct.calcsize("<" + fmt)))

    def string():
        length, shift = 0, 0
        while True:
            b = unpack("B")[0]
            length |= (b & 127) << shift
            if b < 128:
                break
            shift += 7
        return f.read(length).decode("utf-8")

    def dictionary(fmt):
        marker = unpack("B")[0]
        assert marker in (0, 255)
        if not marker:
            return None
        result = {}
        for _ in range(unpack("i")[0]):
            key = string()
            if fmt == "texture":
                assert unpack("B")[0] == 255
                value = f.read(16).hex()
            else:
                value = unpack(fmt)
                value = value[0] if len(value) == 1 else value
            result[key] = value
        return result

    version, template, vt = unpack("HiB")
    assert version == 1 and vt == 0
    result = {"version": version, "template": template, "vt": bool(vt)}
    for name, fmt in (("floats", "f"), ("ints", "i"), ("vectors", "4f"), ("colors", "4f"), ("texture_hash_bytes", "texture")):
        result[name] = dictionary(fmt)
    assert unpack("B")[0] == 255
    result["keywords"] = [string() for _ in range(unpack("i")[0])]
    assert f.tell() == len(data), (f.tell(), len(data))
    return result


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--game", type=Path, required=True)
    parser.add_argument("--out", type=Path, required=True)
    parser.add_argument("--packages", type=Path)
    args = parser.parse_args()
    args.out.mkdir(parents=True, exist_ok=True)
    with zipfile.ZipFile(args.game / "Content/Game/Blob.cok") as z:
        surfaces = {}
        for name in z.namelist():
            if re.search(r"Invisible.*\.Material$", name):
                surfaces[name] = read_surface(z.read(name))
        save(args.out / "packaged-surfaces.json", surfaces)
        print(json.dumps(surfaces, indent=2))
    if not args.packages:
        return
    sys.path.insert(0, str(args.packages))
    import UnityPy
    for filename in ("resources.assets", "globalgamemanagers.assets", "sharedassets0.assets"):
        env = UnityPy.load(str(args.game / filename))
        index = []
        for obj in env.objects:
            if obj.type.name not in ("Material", "Shader", "MonoBehaviour", "Mesh", "Texture2D", "ComputeShader"):
                continue
            try:
                name = obj.peek_name()
                index.append({"path_id": obj.path_id, "type": obj.type.name, "name": name})
                if name and re.search(r"invisible|marker|netlane|assetdatabaseresources|undergroundpass", name, re.I):
                    value = obj.read_typetree()
                    save(args.out / f"{filename}-{obj.path_id}.json", value)
                    print(filename, obj.path_id, obj.type.name, name)
            except Exception as ex:
                index.append({"path_id": obj.path_id, "type": obj.type.name, "error": str(ex)})
        save(args.out / f"{filename}-index.json", index)


if __name__ == "__main__":
    main()
