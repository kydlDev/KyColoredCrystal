# make_brush.py - builds the KY Brush model (a small paint brush) in the open Blender scene.
# Run: exec(open(r"<this file>").read()) in Blender's Python, or blender -b <file>.blend --python make_brush.py
# Contract: 1 unit = 1 m, origin = middle of the grip, the bristles point along -Y, transforms applied,
# one mesh object "ky_brush" with three materials: ky_brush_wood, ky_brush_metal, ky_brush_bristle.
import bmesh
import bpy
import math

HANDLE_LEN = 0.26   # grip, from the end cap to the ferrule
FERRULE_LEN = 0.05
BRISTLE_LEN = 0.075


def clear():
    obj = bpy.data.objects.get("ky_brush")
    if obj:
        bpy.data.objects.remove(obj, do_unlink=True)
    for m in [m for m in bpy.data.meshes if m.name.startswith("ky_brush") and m.users == 0]:
        bpy.data.meshes.remove(m)


def material(name, rgb, rough, metal):
    mat = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    bsdf.inputs["Base Color"].default_value = (rgb[0], rgb[1], rgb[2], 1.0)
    bsdf.inputs["Roughness"].default_value = rough
    bsdf.inputs["Metallic"].default_value = metal
    mat.diffuse_color = (rgb[0], rgb[1], rgb[2], 1.0)
    return mat


def frustum(bm, y0, y1, r0, r1, sides, mat_index, squash_x=1.0, squash_z=1.0):
    """A cone frustum along Y from y0 (radius r0) to y1 (radius r1); caps filled."""
    rings = []
    for y, r in ((y0, r0), (y1, r1)):
        ring = []
        for i in range(sides):
            a = 2 * math.pi * i / sides
            ring.append(bm.verts.new((math.cos(a) * r * squash_x, y, math.sin(a) * r * squash_z)))
        rings.append(ring)
    for i in range(sides):
        j = (i + 1) % sides
        f = bm.faces.new((rings[0][i], rings[0][j], rings[1][j], rings[1][i]))
        f.material_index = mat_index
    for ring in rings:
        f = bm.faces.new(ring)
        f.material_index = mat_index


def build():
    clear()
    bm = bmesh.new()
    top = HANDLE_LEN / 2
    # handle: thin at the +Y end, a little thicker in the belly (wood = 0)
    frustum(bm, top, top - 0.015, 0.006, 0.011, 8, 0)
    frustum(bm, top - 0.015, -top + 0.06, 0.011, 0.014, 8, 0)
    frustum(bm, -top + 0.06, -top, 0.014, 0.011, 8, 0)
    # ferrule: metal band (1)
    f0 = -top
    frustum(bm, f0, f0 - FERRULE_LEN, 0.011, 0.0145, 8, 1)
    # bristles: a flat tuft that narrows to a point (2)
    b0 = f0 - FERRULE_LEN
    frustum(bm, b0, b0 - BRISTLE_LEN * 0.55, 0.0145, 0.02, 8, 2, 1.0, 0.5)
    frustum(bm, b0 - BRISTLE_LEN * 0.55, b0 - BRISTLE_LEN, 0.02, 0.004, 8, 2, 1.0, 0.5)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces[:])
    mesh = bpy.data.meshes.new("ky_brush")
    bm.to_mesh(mesh)
    bm.free()
    obj = bpy.data.objects.new("ky_brush", mesh)
    (bpy.data.collections.get("Model") or bpy.context.scene.collection).objects.link(obj)
    obj.data.materials.append(material("ky_brush_wood", (0.42, 0.26, 0.13), 0.7, 0.0))
    obj.data.materials.append(material("ky_brush_metal", (0.72, 0.55, 0.2), 0.4, 1.0))
    obj.data.materials.append(material("ky_brush_bristle", (0.93, 0.82, 0.55), 0.9, 0.0))
    for p in mesh.polygons:
        p.use_smooth = False
    return obj


obj = build()
tris = sum(len(p.vertices) - 2 for p in obj.data.polygons)
dims = tuple(round(v, 4) for v in obj.dimensions)
result = {"object": obj.name, "triangles": tris, "size_xyz_m": dims}
