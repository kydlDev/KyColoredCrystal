# exports - what Blender hands to Unity

## Export contract (user 2026-12-21, same arguments as GunPowdered's `gp_common.py`)
`bpy.ops.export_scene.fbx(use_selection=True, apply_unit_scale=True, apply_scale_options="FBX_SCALE_ALL",
axis_forward="-Z", axis_up="Y", bake_space_transform=True, mesh_smooth_type="FACE", object_types={"MESH"},
path_mode="COPY", embed_textures=False)`. Units = metres, transforms applied. Measure size and facing in Unity before
building prefabs on a new export.

## Files
| File | Made by | Object | Origin | Axes | Notes |
|---|---|---|---|---|---|
| `KyBrush.fbx` | `scripts/make_brush.py` then `scripts/export_brush.py` | `ky_brush`, one material `ky_brush` | middle of the grip | bristles along -Y in Blender (+Z in Unity) | 628 triangles, 0.103 x 0.335 x 0.033 m; UVs into `textures/ky_brush_atlas.png` (128x128: top half hair strands, bottom-left handle brown, bottom-right band gold) |
