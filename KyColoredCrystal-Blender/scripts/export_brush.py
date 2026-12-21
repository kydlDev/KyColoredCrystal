# export_brush.py - exports the KY Brush ("ky_brush") to exports/KyBrush.fbx with the contract in exports/README.md.
# Run after make_brush.py: exec(open(r"<this file>").read()) in Blender's Python.
import os

import bpy

ROOT = r"E:\Projects\Valheim\KyColoredCrystal\KyColoredCrystal-Blender"
PATH = os.path.join(ROOT, "exports", "KyBrush.fbx")

os.makedirs(os.path.dirname(PATH), exist_ok=True)
bpy.ops.object.select_all(action="DESELECT")
obj = bpy.data.objects["ky_brush"]
obj.select_set(True)
bpy.context.view_layer.objects.active = obj
bpy.ops.export_scene.fbx(filepath=PATH, use_selection=True, apply_unit_scale=True, apply_scale_options="FBX_SCALE_ALL",
                         axis_forward="-Z", axis_up="Y", bake_space_transform=True, mesh_smooth_type="FACE",
                         object_types={"MESH"}, path_mode="COPY", embed_textures=False)
result = {"fbx": PATH, "exists": os.path.exists(PATH), "bytes": os.path.getsize(PATH)}
