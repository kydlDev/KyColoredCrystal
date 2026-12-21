# make_brush.py - builds the KY Brush model: a wide flat house-painting brush (user reference, 2026-12-21:
# flat handle widening to the band, band with rivets, wide bristle block; colours from the KY icon palette: handle brown #73542B, band gold #DAA520, bristles #EBDEC4).
# Run: exec(open(r"<this file>").read()) in Blender's Python, or blender -b <file>.blend --python make_brush.py
# Contract: 1 unit = 1 m, origin = middle of the grip, the bristles point along -Y, the flat face looks along Z,
# transforms applied, one mesh object "ky_brush" with materials ky_brush_handle, ky_brush_metal, ky_brush_bristle.
import bmesh
import bpy

WIDTH = 0.095  # width of the band and the bristle block (x)


def clear():
    obj = bpy.data.objects.get("ky_brush")
    if obj:
        bpy.data.objects.remove(obj, do_unlink=True)
    for m in [m for m in bpy.data.meshes if m.name.startswith("ky_brush") and m.users == 0]:
        bpy.data.meshes.remove(m)


def hexcolor(h):
    # sRGB hex of the KydlCore UI palette (_agent/ICON_STYLE.md) -> Blender's linear colour
    c = [int(h[i:i + 2], 16) / 255 for i in (1, 3, 5)]
    return tuple(((v + 0.055) / 1.055) ** 2.4 if v > 0.04045 else v / 12.92 for v in c)


def material(name, rgb, rough, metal):
    mat = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    bsdf.inputs["Base Color"].default_value = (rgb[0], rgb[1], rgb[2], 1.0)
    bsdf.inputs["Roughness"].default_value = rough
    bsdf.inputs["Metallic"].default_value = metal
    mat.diffuse_color = (rgb[0], rgb[1], rgb[2], 1.0)
    return mat


def prism(bm, outline, z0, z1, mat_index):
    """A flat piece: the (x, y) outline (a closed polygon) extruded from z0 to z1."""
    lo = [bm.verts.new((x, y, z0)) for x, y in outline]
    hi = [bm.verts.new((x, y, z1)) for x, y in outline]
    n = len(outline)
    for face in (lo[::-1], hi):
        bm.faces.new(face).material_index = mat_index
    for i in range(n):
        j = (i + 1) % n
        bm.faces.new((lo[i], lo[j], hi[j], hi[i])).material_index = mat_index


def mirrored(right_side):
    """Right-side points from the top end down to the bottom, mirrored into one closed outline."""
    return right_side + [(-x, y) for x, y in reversed(right_side)]


def build():
    clear()
    bm = bmesh.new()
    # handle (0): rounded end at +Y, slim grip, flaring shoulder at the band
    handle = mirrored([(0.010, 0.100), (0.019, 0.090), (0.021, 0.060), (0.018, 0.000), (0.020, -0.040),
                       (0.030, -0.075), (0.044, -0.100)])
    prism(bm, handle, -0.011, 0.011, 0)
    # band (1): flat metal sleeve around the base of the bristles, a little thicker than the handle
    prism(bm, mirrored([(WIDTH / 2, -0.095), (WIDTH / 2, -0.150)]), -0.0155, 0.0155, 1)
    # rivets on the band (1): two small studs on the front face
    for x in (-0.03, 0.03):
        prism(bm, [(x - 0.004, -0.108), (x + 0.004, -0.108), (x + 0.004, -0.116), (x - 0.004, -0.116)],
              0.0155, 0.0175, 1)
    # bristle block (2): wide, a little thinner at the tip
    prism(bm, mirrored([(WIDTH / 2, -0.150), (WIDTH / 2 + 0.004, -0.235)]), -0.0135, 0.0135, 2)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces[:])
    mesh = bpy.data.meshes.new("ky_brush")
    bm.to_mesh(mesh)
    bm.free()
    obj = bpy.data.objects.new("ky_brush", mesh)
    (bpy.data.collections.get("Model") or bpy.context.scene.collection).objects.link(obj)
    obj.data.materials.append(material("ky_brush_handle", hexcolor("#73542B"), 0.55, 0.0))
    obj.data.materials.append(material("ky_brush_metal", hexcolor("#DAA520"), 0.35, 1.0))
    obj.data.materials.append(material("ky_brush_bristle", hexcolor("#EBDEC4"), 0.95, 0.0))
    for p in mesh.polygons:
        p.use_smooth = False
    return obj


obj = build()
tris = sum(len(p.vertices) - 2 for p in obj.data.polygons)
dims = tuple(round(v, 4) for v in obj.dimensions)
result = {"object": obj.name, "triangles": tris, "size_xyz_m": dims}
