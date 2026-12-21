# make_brush.py - builds the KY Brush model: a wide flat house-painting brush (user reference, 2026-12-21:
# flat handle widening to the band, band with rivets, wide bristle block), rounded edges, hair texture on the bristles.
# Colours come from the KY icon palette (_agent/ICON_STYLE.md): handle #73542B, band and rivets #DAA520, hair #EBDEC4 /
# #B3A38C.
# Run: exec(open(r"<this file>").read()) in Blender's Python, or blender -b <file>.blend --python make_brush.py
# Contract: 1 unit = 1 m, origin = middle of the grip, the bristles point along -Y, the flat face looks along Z,
# transforms applied, one mesh object "ky_brush" with ONE material "ky_brush" that uses the atlas
# textures/ky_brush_atlas.png (128x128: top half = hair strands, bottom-left = handle brown, bottom-right = band gold).
import os

import bmesh
import bpy
import numpy as np

WIDTH = 0.095  # width of the band and the bristle block (x)
BEVEL = 0.0035  # rounding of the edges
ROOT = r"E:\Projects\Valheim\KyColoredCrystal\KyColoredCrystal-Blender"
ATLAS_PNG = os.path.join(ROOT, "textures", "ky_brush_atlas.png")
SIZE = 128


def rgb(h):
    return np.array([int(h[i:i + 2], 16) for i in (1, 3, 5)]) / 255


def clear():
    obj = bpy.data.objects.get("ky_brush")
    if obj:
        bpy.data.objects.remove(obj, do_unlink=True)
    for m in [m for m in bpy.data.meshes if m.name.startswith("ky_brush") and m.users == 0]:
        bpy.data.meshes.remove(m)


def atlas_image():
    """128x128 atlas. Top half (v 0.5..1): one hair per column - 128 individual strands, each with its own tone and
    a few dark flecks, the tip (v 0.5) a little darker. Bottom-left: handle colour. Bottom-right: band colour."""
    os.makedirs(os.path.dirname(ATLAS_PNG), exist_ok=True)
    rng = np.random.default_rng(11)
    light, dark = rgb("#EBDEC4"), rgb("#B3A38C")
    pix = np.ones((SIZE, SIZE, 4))
    half = SIZE // 2
    pix[:half, :half, :3] = rgb("#73542B")
    pix[:half, half:, :3] = rgb("#DAA520")
    for x in range(SIZE):
        tone = rng.random() ** 0.7  # most hairs light, some dark
        for y in range(half, SIZE):
            fleck = 0.35 if rng.random() < 0.07 else 0.0
            tip = 0.25 * (1 - (y - half) / half)  # darker towards the tip
            k = float(np.clip(0.15 + 0.85 * tone - fleck - tip, 0.0, 1.0))
            pix[y, x, :3] = dark * (1 - k) + light * k
    img = bpy.data.images.get("ky_brush_atlas") or bpy.data.images.new("ky_brush_atlas", SIZE, SIZE)
    img.pixels = pix.flatten().tolist()
    img.filepath_raw = ATLAS_PNG
    img.file_format = "PNG"
    img.save()
    return img


def atlas_material(image):
    mat = bpy.data.materials.get("ky_brush") or bpy.data.materials.new("ky_brush")
    mat.use_nodes = True
    nt = mat.node_tree
    bsdf = nt.nodes.get("Principled BSDF")
    bsdf.inputs["Roughness"].default_value = 0.8
    bsdf.inputs["Metallic"].default_value = 0.0
    tex = nt.nodes.get("ky_atlas") or nt.nodes.new("ShaderNodeTexImage")
    tex.name = "ky_atlas"
    tex.image = image
    tex.interpolation = "Closest"  # Valheim textures are point filtered
    nt.links.new(tex.outputs["Color"], bsdf.inputs["Base Color"])
    return mat


def prism(bm, outline, z0, z1):
    """A flat piece: the (x, y) outline (a closed polygon) extruded from z0 to z1."""
    lo = [bm.verts.new((x, y, z0)) for x, y in outline]
    hi = [bm.verts.new((x, y, z1)) for x, y in outline]
    n = len(outline)
    for face in (lo[::-1], hi):
        bm.faces.new(face)
    for i in range(n):
        j = (i + 1) % n
        bm.faces.new((lo[i], lo[j], hi[j], hi[i]))


def mirrored(right_side):
    """Right-side points from the top end down to the bottom, mirrored into one closed outline."""
    return right_side + [(-x, y) for x, y in reversed(right_side)]


def project_uv(bm):
    """Atlas UVs by position: bristles (y < -0.150) take the hair half, the band (-0.150..-0.095) its gold block,
    everything above the handle's brown block. Hair strands run along y (the V axis)."""
    layer = bm.loops.layers.uv.verify()
    for f in bm.faces:
        y = f.calc_center_median().y
        side = abs(f.normal.x) > abs(f.normal.z)
        for loop in f.loops:
            c = loop.vert.co
            if y < -0.150:
                u = min(0.98, max(0.02, (c.z if side else c.x) / 0.11 + 0.5))
                v = 0.5 + 0.5 * min(0.98, max(0.04, (c.y + 0.235) / 0.085))
            elif y < -0.095:
                u, v = 0.75, 0.25
            else:
                u, v = 0.25, 0.25
            loop[layer].uv = (u, v)


def build():
    clear()
    image = atlas_image()
    bm = bmesh.new()
    # handle: rounded end at +Y, slim grip, flaring shoulder at the band
    handle = mirrored([(0.010, 0.100), (0.019, 0.090), (0.021, 0.060), (0.018, 0.000), (0.020, -0.040),
                       (0.030, -0.075), (0.044, -0.100)])
    prism(bm, handle, -0.011, 0.011)
    # band: flat metal sleeve around the base of the bristles, a little thicker than the handle
    prism(bm, mirrored([(WIDTH / 2, -0.095), (WIDTH / 2, -0.150)]), -0.0155, 0.0155)
    # bristle block: wide, a little wider at the tip
    prism(bm, mirrored([(WIDTH / 2, -0.150), (WIDTH / 2 + 0.004, -0.235)]), -0.0135, 0.0135)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces[:])
    bmesh.ops.bevel(bm, geom=list(bm.edges), offset=BEVEL, segments=2, profile=0.5, affect="EDGES")
    # two rivets on the band's front face (added after the bevel, they are tiny)
    for x in (-0.03, 0.03):
        prism(bm, [(x - 0.004, -0.108), (x + 0.004, -0.108), (x + 0.004, -0.116), (x - 0.004, -0.116)],
              0.0155, 0.0175)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces[:])
    project_uv(bm)
    mesh = bpy.data.meshes.new("ky_brush")
    bm.to_mesh(mesh)
    bm.free()
    obj = bpy.data.objects.new("ky_brush", mesh)
    (bpy.data.collections.get("Model") or bpy.context.scene.collection).objects.link(obj)
    obj.data.materials.append(atlas_material(image))
    for p in mesh.polygons:
        p.use_smooth = True
    return obj


obj = build()
tris = sum(len(p.vertices) - 2 for p in obj.data.polygons)
dims = tuple(round(v, 4) for v in obj.dimensions)
result = {"object": obj.name, "triangles": tris, "size_xyz_m": dims, "texture": ATLAS_PNG}
