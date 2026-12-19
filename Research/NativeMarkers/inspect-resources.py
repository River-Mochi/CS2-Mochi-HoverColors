# <copyright file="inspect-resources.py" company="River-Mochi">
# Copyright (C) 2026 River-Mochi.
# Licensed under the GNU General Public License v3.0 or later,
# with the Cities: Skylines II Linking Exception.
# See LICENSE and LICENSE-EXCEPTION in the project root.
# Copyright and license notices MUST be preserved.
# ================= </copyright> ======================

"""Resolve marker resource references using UnityPy, without modifying assets."""
import json
import re
import sys
from pathlib import Path

sys.path.insert(0, sys.argv[1])
import UnityPy

game, out = Path(sys.argv[2]), Path(sys.argv[3])
env = UnityPy.load(str(game / "resources.assets"))
resource = env.file
print(type(resource), flush=True)

def save(name, value):
    (out / name).write_text(json.dumps(value, indent=2, ensure_ascii=False) + "\n", encoding="utf-8", newline="\n")

selected = []
for obj in resource.objects.values():
    if obj.type.name == "Material":
        data = obj.read_typetree()
        if re.search(r"Curved|Overlay", data["m_Name"]):
            save(f"material-{obj.path_id}.json", data)
            selected.append({"id": obj.path_id, "name": data["m_Name"], "shader": data["m_Shader"]})
    elif obj.type.name == "MonoBehaviour":
        data = obj.read(check_read=False)
        name = data.m_Name
        if name and re.search(r"invisible|pathwaylane|cardrivelane|assetdatabase|^resources$", name, re.I):
            entry = {"id": obj.path_id, "name": name, "script": str(data.m_Script)}
            try:
                tree = obj.read_typetree()
                save(f"prefab-{obj.path_id}.json", tree)
                entry["tree"] = True
            except Exception as ex:
                entry["error"] = str(ex)
                (out / f"prefab-{obj.path_id}.bin").write_bytes(obj.get_raw_data())
            selected.append(entry)
            print(entry, flush=True)
save("selected-resources.json", selected)
for shader_id in {x["shader"]["m_PathID"] for x in selected if "shader" in x and x["shader"]["m_FileID"] == 0}:
    obj = resource.objects[shader_id]
    data = obj.read_typetree()
    save(f"shader-{shader_id}.json", data)
    print("shader", shader_id, data.get("m_ParsedForm", {}).get("m_Name"), flush=True)
