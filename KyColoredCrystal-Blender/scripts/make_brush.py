# make_brush.py - builds the KY Brush model: a wide flat house-painting brush (user reference, 2026-12-21:
# flat handle widening to the band, band with rivets, wide bristle block), rounded edges, hair texture on the bristles.
# Colours come from the KY icon palette (_agent/ICON_STYLE.md): handle #73542B, band #DAA520, bristles #EBDEC4.
# Run: exec(open(r"<this file>").read()) in Blender's Python, or blender -b <file>.blend --python make_brush.py
# Contract: 1 unit = 1 m, origin = middle of the grip, the bristles point along -Y, the flat face looks along Z,
# transforms applied, one mesh object "ky_brush" with materials ky_brush_handle, ky_brush_metal, ky_brush_bristle
# (the bristle material uses textures/ky_brush_hair.png, 64x64, hair strands along Y).
import os

import bmesh
import bpy
import numpy as np

WIDTH = 0.095  # width of the band and the bristle block (x)
BEVEL = 0.0035  # rounding of the edges
ROOT = r"E:\Projects\Valheim\KyColoredCrystal\KyColoredCrystal-Blender"
HAIR_PNG = os.path.join(ROOT, "textures", "ky_brush_hair.png")


def hexcolor(h):
    # sRGB hex of the KydlCore UI palette (_agent/ICON_STYLE.md) -> Blender's linear colour
    c = [int(h[i:i + 2], 16) / 255 for i in (1, 3, 5)]
    return tuple(((v + 0.055) / 1.055) ** 2.4 if v > 0.04045 else v / 12.92 for v in c)


def clear():
    obj = bpy.data.objects.get("ky_brush")
    if obj:
        bpy.data.objects.remove(obj, do_unlink=True)
    for m in [m for m in bpy.data.meshes if m.name.startswith("ky_brush") and m.users == 0]:
        bpy.data.meshes.remove(m)


def hair_image():
    """64x64 hair texture: light #EBDEC4 strands with darker #B3A38C ones, running along the image's V axis."""
    os.makedirs(os.path.dirname(HAIR_PNG), exist_ok=True)
    size = 64
    rng = np.random.default_rng(7)
    light = np.array([0xEB, 0xDE, 0xC4]) / 255
    dark = np.array([0xB3, 0xA3, 0x8C]) / 255
    strands = rng.random(size)  # one value per column = one hair
    pix = np.zeros((size, size, 4))
    for x in range(size):
        t = 0.25 + 0.75 * strands[x]
        for y in range(size):
            wobble = 0.12 * rng.random()
            tip = 0.18 * (y / size)  # a little darker towards the tip (low v = tip side is set by the UV)
            k = min(1.0, max(0.0, t - wobble + tip))
            pix[y, x, :3] = dark * (1 - k) + light * k
            pix[y, x, 3] = 1.0
    img = bpy.data.images.get("ky_brush_hair") or bpy.data.images.new("ky_brush_hair", size, size)
    img.pixels = pix.flatten().tolist()
    img.filepath_raw = HAIR_PNG
    img.file_format = "PNG"
    img.save()
    return img


def material(name, rgb, rough, metal, image=None):
    mat = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    mat.use_nodes = True
    nt = mat.node_tree
    bsdf = nt.nodes.get("Principled BSDF")
    bsdf.inputs["Base Color"].default_value = (rgb[0], rgb[1], rgb[2], 1.0)
    bsdf.inputs["Roughness"].default_value = rough
    bsdf.inputs["Metallic"].default_value = metal
    mat.diffuse_color = (rgb[0], rgb[1], rgb[2], 1.0)
    if image is not None:
        tex = nt.nodes.get("ky_hair") or nt.nodes.new("ShaderNodeTexImage")
        tex.name = "ky_hair"
        tex.image = image
        tex.interpolation = "Closest"  # Valheim textures are point filtered
        nt.links.new(tex.outputs["Color"], bsdf.inputs["Base Color"])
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


def project_uv(bm):
    """Planar UVs: front / back faces use (x, y), side faces use (z, y); strands run along y (the V axis)."""
    layer = bm.loops.layers.uv.verify()
    for f in bm.faces:
        side = abs(f.normal.x) > abs(f.normal.z)
        for loop in f.loops:
            c = loop.vert.co
            u = (c.z if side else c.x) / 0.11 + 0.5
            v = (c.y + 0.235) / 0.085  # bristle block spans y -0.235 .. -0.150: v 0 (tip) .. 1 (band)
            loop[layer].uv = (u, v)


def build():
    clear()
    image = hair_image()
    bm = bmesh.new()
    # handle (0): rounded end at +Y, slim grip, flaring shoulder at the band
    handle = mirrored([(0.010, 0.100), (0.019, 0.090), (0.021, 0.060), (0.018, 0.000), (0.020, -0.040),
                       (0.030, -0.075), (0.044, -0.100)])
    prism(bm, handle, -0.011, 0.011, 0)
    # band (1): flat metal sleeve around the base of the bristles, a little thicker than the handle
    prism(bm, mirrored([(WIDTH / 2, -0.095), (WIDTH / 2, -0.150)]), -0.0155, 0.0155, 1)
    # bristle block (2): wide, a little wider at the tip
    prism(bm, mirrored([(WIDTH / 2, -0.150), (WIDTH / 2 + 0.004, -0.235)]), -0.0135, 0.0135, 2)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces[:])
    bmesh.ops.bevel(bm, geom=list(bm.edges), offset=BEVEL, segments=2, profile=0.5, affect="EDGES")
    # the bevel's new faces come out as material 0: give each the material of the piece it belongs to (by position)
    for f in bm.faces:
        y = f.calc_center_median().y
        if f.material_index == 0 and y < -0.150:
            f.material_index = 2
        elif f.material_index == 0 and y < -0.095:
            f.material_index = 1
    # rivets on the band (1): two small studs on the front face (added after the bevel, they are tiny)
    for x in (-0.03, 0.03):
        prism(bm, [(x - 0.004, -0.108), (x + 0.004, -0.108), (x + 0.004, -0.116), (x - 0.004, -0.116)],
              0.0155, 0.0175, 1)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces[:])
    project_uv(bm)
    mesh = bpy.data.meshes.new("ky_brush")
    bm.to_mesh(mesh)
    bm.free()
    obj = bpy.data.objects.new("ky_brush", mesh)
    (bpy.data.collections.get("Model") or bpy.context.scene.collection).objects.link(obj)
    obj.data.materials.append(material("ky_brush_handle", hexcolor("#73542B"), 0.55, 0.0))
    obj.data.materials.append(material("ky_brush_metal", hexcolor("#DAA520"), 0.35, 1.0))
    obj.data.materials.append(material("ky_brush_bristle", hexcolor("#EBDEC4"), 0.95, 0.0, image))
    for p in mesh.polygons:
        p.use_smooth = True
    return obj


obj = build()
tris = sum(len(p.vertices) - 2 for p in obj.data.polygons)
dims = tuple(round(v, 4) for v in obj.dimensions)
result = {"object": obj.name, "triangles": tris, "size_xyz_m": dims, "texture": HAIR_PNG}
