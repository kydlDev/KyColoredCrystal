// KyWallIconRenderer.cs - editor tool: draws the build-menu / F6 icon of every own crystal wall (128 x 128, transparent
// background) from a scaled glass box and puts the PNGs into the mod's AssetBundle. The sprite name is the lower-case
// prefab name of the wall (CrystalPieceRules.PrefabName), the mod looks the icon up by that name.

using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace KyColoredCrystal.EditorTools
{
    public static class KyWallIconRenderer
    {
        private const string BundleName = "kycoloredcrystal";
        private const string Folder = "Assets/KyWalls";
        private const int Pixels = 128;
        private const string GlassMesh = "Assets/KyWalls/Source/crystal_wall_glass.asset";
        private const string GlassNormal = "Assets/KyWalls/Source/crystal_window_n.png";
        private const float VanillaDepth = 0.3f; // the vanilla wall is 1 x 1 x 0.3 m

        private static readonly float[] Sizes = { 4f, 3f, 2f, 1f, 0.5f, 0.25f };
        private static readonly int[] Thicknesses = { 100, 50, 25 };

        [MenuItem("Valheim/Render KY Wall Icons")]
        public static void Render()
        {
            Directory.CreateDirectory(Folder);
            int count = 0;
            foreach (float size in Sizes)
            {
                foreach (int thickness in Thicknesses)
                {
                    if (size == 1f && thickness == 100)
                    {
                        continue; // the vanilla wall
                    }

                    string name = SpriteName(size, thickness);
                    RenderOne(size, thickness, Folder + "/" + name + ".png");
                    count++;
                }
            }

            RenderArches();
            AssetDatabase.Refresh();
            foreach (string path in ImportLater)
            {
                Import(path);
            }

            foreach (float size in Sizes)
            {
                foreach (int thickness in Thicknesses)
                {
                    if (size == 1f && thickness == 100)
                    {
                        continue;
                    }

                    Import(Folder + "/" + SpriteName(size, thickness) + ".png");
                }
            }

            Debug.Log("KyWallIconRenderer: " + count + " icons in " + Folder);
        }

        // "ky_crystal_wall_2x2", "ky_crystal_wall_0_5x0_5_t25"
        private static string SpriteName(float size, int thickness)
        {
            string edge = size.ToString("0.##", CultureInfo.InvariantCulture).Replace('.', '_');
            string name = "ky_crystal_wall_" + edge + "x" + edge;
            return thickness != 100 ? name + "_t" + thickness : name;
        }

        private static void Import(string path)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.filterMode = FilterMode.Bilinear;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.assetBundleName = BundleName;
            importer.SaveAndReimport();
        }

        private static void RenderOne(float size, int thickness, string path)
        {
            var root = new GameObject("KyWallIconRig");
            try
            {
                float depth = VanillaDepth * thickness / 100f;
                Vector3 center = new(0f, size * 0.5f, 0f);

                // the game's own glass mesh (from the vanilla crystal_wall_1x1, node "High": scale 1 x 1 x 0.3)
                var glass = new GameObject("Glass");
                glass.transform.SetParent(root.transform, false);
                glass.transform.localPosition = center;
                glass.transform.localScale = new Vector3(size, size, depth);
                glass.AddComponent<MeshFilter>().sharedMesh = AssetDatabase.LoadAssetAtPath<Mesh>(GlassMesh);
                glass.AddComponent<MeshRenderer>().sharedMaterial = GameGlass();
                // metre grid on the front face (and the border), so a 4 m wall reads bigger than a 2 m one
                float line = 0.02f * Mathf.Max(size, 1f);
                float step = Mathf.Min(1f, size);
                for (float at = 0f; at <= size + 0.001f; at += step)
                {
                    AddLine(root, new Vector3(at - size * 0.5f, size * 0.5f, -depth * 0.5f - 0.002f),
                        new Vector3(line, size, line));
                    AddLine(root, new Vector3(0f, at, -depth * 0.5f - 0.002f), new Vector3(size, line, line));
                }
                Shoot(root, center, Mathf.Max(size, 1f) * 0.8f, path);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        // light, camera, transparent render, 4 x 4 box filter down to the icon size
        private static void Shoot(GameObject root, Vector3 center, float ortho, string path)
        {
            var lightObject = new GameObject("Light");
            lightObject.transform.SetParent(root.transform, false);
            lightObject.transform.rotation = Quaternion.Euler(40f, -30f, 0f);
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.1f;

            var cameraObject = new GameObject("Camera");
            cameraObject.transform.SetParent(root.transform, false);
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = ortho; // walls under 1 m look smaller than 1 m ones
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0f, 0f, 0f, 0f);
            camera.nearClipPlane = 0.01f;
            camera.farClipPlane = 60f;
            Quaternion view = Quaternion.Euler(20f, -40f, 0f);
            cameraObject.transform.rotation = view;
            cameraObject.transform.position = center - view * Vector3.forward * 20f;

            RenderTexture target = RenderTexture.GetTemporary(Pixels * 4, Pixels * 4, 24, RenderTextureFormat.ARGB32);
            camera.targetTexture = target;
            camera.Render();
            RenderTexture.active = target;
            var big = new Texture2D(target.width, target.height, TextureFormat.RGBA32, false);
            big.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
            big.Apply();
            RenderTexture.active = null;
            camera.targetTexture = null;
            RenderTexture.ReleaseTemporary(target);

            File.WriteAllBytes(path, Downscale(big).EncodeToPNG());
            Object.DestroyImmediate(big);
        }

        // The opening outline of each vanilla arch piece (docs/ArchOpenings.md), counter-clockwise, and half its
        // thickness: the same table as ArchFillerRules in the mod (generated from it).
        private sealed class Arch
        {
            public string Id { get; }
            public float Half { get; }
            public float[] Outline { get; }

            public Arch(string id, float half, float[] outline)
            {
                Id = id;
                Half = half;
                Outline = outline;
            }
        }

        private static readonly Arch[] Arches =
        {
            new Arch("grausten_wall", 0.17f,
                new[]
                {
                    -1.04f, 0f, 0.52f, 0f, 0.35f, 0.49f, -0.05f, 0.96f, -0.51f, 1.36f, -1.04f, 1.72f
                }),
            new Arch("grausten_pillar_small", 0.25f,
                new[]
                {
                    -1.00f, 0f, -0.24f, 0f, -0.30f, 0.16f, -0.52f, 0.45f, -0.74f, 0.66f, -1.00f,
                    0.74f
                }),
            new Arch("grausten_pillar", 0.5f,
                new[]
                {
                    -2.01f, 0f, -0.49f, 0f, -0.51f, 0.04f, -0.63f, 0.35f, -1.03f, 0.90f, -1.49f, 1.30f,
                    -2.01f, 1.48f
                }),
            new Arch("stone", 0.5f,
                new[]
                {
                    -1.00f, -0.53f, 0.88f, -0.53f, 0.70f, -0.47f, 0.40f, -0.06f, 0.24f, 0.10f, -0.26f,
                    0.25f, -0.92f, 0.33f, -0.98f, 0.40f, -1.00f, 0.48f
                }),
            new Arch("blackmarble", 0.5f,
                new[]
                {
                    0.00f, -1.00f, 1.00f, -1.00f, 1.00f, 0.01f, 0.51f, -0.01f, 0.19f, -0.17f, 0.01f,
                    -0.50f
                }),
            new Arch("ashwood_wall", 0.11f,
                new[]
                {
                    -0.47f, 0f, 0.50f, 0f, 0.49f, 0.99f, 0.17f, 0.94f, -0.15f, 0.74f, -0.35f, 0.50f,
                    -0.43f, 0.30f, -0.45f, 0.10f
                }),
            new Arch("ashwood_big", 0.2f,
                new[]
                {
                    0.18f, 0f, 2.03f, 0f, 2.03f, 1.81f, 1.94f, 1.80f, 1.56f, 1.58f, 1.00f, 1.09f,
                    0.50f, 0.52f, 0.20f, 0.09f
                }),
            new Arch("darkwood", 0.25f,
                new[]
                {
                    0.20f, 0f, 2.01f, 0f, 2.01f, 1.80f, 1.98f, 1.80f, 1.52f, 1.70f, 0.86f, 1.20f,
                    0.52f, 0.76f, 0.22f, 0.08f
                }),
        };

        private static void RenderArches()
        {
            foreach (Arch arch in Arches)
            {
                foreach (int thickness in Thicknesses)
                {
                    string name = "ky_arch_" + arch.Id + (thickness != 100 ? "_t" + thickness : string.Empty);
                    string path = Folder + "/" + name + ".png";
                    RenderArch(arch.Outline, arch.Half * thickness / 100f, path);
                    ImportLater.Add(path);
                }
            }
        }

        private static readonly System.Collections.Generic.List<string> ImportLater =
            new System.Collections.Generic.List<string>();

        private static void RenderArch(float[] outline, float half, string path)
        {
            var root = new GameObject("KyArchIconRig");
            try
            {
                var glass = new GameObject("Glass");
                glass.transform.SetParent(root.transform, false);
                glass.AddComponent<MeshFilter>().sharedMesh = Extrude(outline, half);
                glass.AddComponent<MeshRenderer>().sharedMaterial = GameGlass();
                float minX = 1e9f, maxX = -1e9f, minY = 1e9f, maxY = -1e9f;
                for (int i = 0; i < outline.Length; i += 2)
                {
                    minX = Mathf.Min(minX, outline[i]); maxX = Mathf.Max(maxX, outline[i]);
                    minY = Mathf.Min(minY, outline[i + 1]); maxY = Mathf.Max(maxY, outline[i + 1]);
                }

                var centre = new Vector3((minX + maxX) / 2f, (minY + maxY) / 2f, 0f);
                Shoot(root, centre, Mathf.Max(maxX - minX, maxY - minY) * 0.75f, path);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        // The mod's mesh: the outline as front and back cap (ear clipping) and the side faces.
        private static Mesh Extrude(float[] p, float half)
        {
            int n = p.Length / 2;
            var v = new System.Collections.Generic.List<Vector3>();
            var tri = new System.Collections.Generic.List<int>();
            for (int i = 0; i < n; i++) v.Add(new Vector3(p[i * 2], p[i * 2 + 1], -half));
            for (int i = 0; i < n; i++) v.Add(new Vector3(p[i * 2], p[i * 2 + 1], half));
            var rest = new System.Collections.Generic.List<int>();
            for (int i = 0; i < n; i++) rest.Add(i);
            while (rest.Count > 3)
            {
                bool clipped = false;
                for (int k = 0; k < rest.Count && !clipped; k++)
                {
                    int ia = rest[(k + rest.Count - 1) % rest.Count], ib = rest[k], ic = rest[(k + 1) % rest.Count];
                    Vector2 a = Pt(p, ia), b = Pt(p, ib), c = Pt(p, ic);
                    if ((b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x) <= 0f) continue;
                    bool inside = false;
                    foreach (int other in rest)
                    {
                        if (other == ia || other == ib || other == ic) continue;
                        if (InTri(Pt(p, other), a, b, c)) { inside = true; break; }
                    }

                    if (inside) continue;
                    tri.AddRange(new[] { ia, ic, ib, n + ia, n + ib, n + ic });
                    rest.RemoveAt(k);
                    clipped = true;
                }

                if (!clipped) break;
            }

            if (rest.Count == 3) tri.AddRange(new[] { rest[0], rest[2], rest[1], n + rest[0], n + rest[1],
                n + rest[2] });
            for (int i = 0; i < n; i++)
            {
                int next = (i + 1) % n, at = v.Count;
                v.Add(v[i]); v.Add(v[next]); v.Add(v[n + next]); v.Add(v[n + i]);
                tri.AddRange(new[] { at, at + 1, at + 2, at, at + 2, at + 3 });
            }

            var mesh = new Mesh { vertices = v.ToArray(), triangles = tri.ToArray() };
            mesh.RecalculateNormals();
            return mesh;
        }

        private static Vector2 Pt(float[] p, int i) { return new Vector2(p[i * 2], p[i * 2 + 1]); }

        private static bool InTri(Vector2 q, Vector2 a, Vector2 b, Vector2 c)
        {
            float d1 = Sign(q, a, b), d2 = Sign(q, b, c), d3 = Sign(q, c, a);
            bool neg = d1 < 0 || d2 < 0 || d3 < 0, pos = d1 > 0 || d2 > 0 || d3 > 0;
            return !(neg && pos);
        }

        private static float Sign(Vector2 p1, Vector2 p2, Vector2 p3)
        {
            return (p1.x - p3.x) * (p2.y - p3.y) - (p2.x - p3.x) * (p1.y - p3.y);
        }
        private static void AddLine(GameObject root, Vector3 position, Vector3 scale)
        {
            GameObject line = GameObject.CreatePrimitive(PrimitiveType.Cube);
            line.transform.SetParent(root.transform, false);
            line.transform.localPosition = position;
            line.transform.localScale = scale;
            // opaque, so no depth sorting hides a line behind the glass
            var material = new Material(Shader.Find("Standard"));
            material.color = new Color(0.55f, 0.75f, 0.95f, 1f);
            line.GetComponent<Renderer>().sharedMaterial = material;
        }
        // 4 x 4 box filter, premultiplied so the transparent border does not leave a dark halo.
        private static Texture2D Downscale(Texture2D big)
        {
            var small = new Texture2D(Pixels, Pixels, TextureFormat.RGBA32, false);
            Color[] source = big.GetPixels();
            int width = big.width;
            for (int y = 0; y < Pixels; y++)
            {
                for (int x = 0; x < Pixels; x++)
                {
                    float r = 0f, g = 0f, b = 0f, a = 0f;
                    for (int dy = 0; dy < 4; dy++)
                    {
                        for (int dx = 0; dx < 4; dx++)
                        {
                            Color c = source[(y * 4 + dy) * width + x * 4 + dx];
                            r += c.r * c.a;
                            g += c.g * c.a;
                            b += c.b * c.a;
                            a += c.a;
                        }
                    }

                    small.SetPixel(x, y, a > 0f ? new Color(r / a, g / a, b / a, a / 16f) : Color.clear);
                }
            }

            small.Apply();
            return small;
        }

        // The values of the game's crystal_window material (alpha blended, blue-white emission, normal map x 1.2,
        // tiling 6); the game's own shader is not in this project, so Unity's Standard shader stands in for it.
        private static Material GameGlass()
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(GlassNormal);
            if (importer.textureType != TextureImporterType.NormalMap)
            {
                importer.textureType = TextureImporterType.NormalMap;
                importer.SaveAndReimport();
            }

            Material material = Glass(new Color(0.55f, 0.75f, 1f, 0.5f));
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", new Color(0.6687626f, 0.79607844f, 1f) * 0.4f);
            material.EnableKeyword("_NORMALMAP");
            material.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>(GlassNormal));
            material.SetTextureScale("_BumpMap", new Vector2(6f, 6f));
            material.SetFloat("_BumpScale", 1.2f);
            material.SetFloat("_Metallic", 0.5f);
            material.SetFloat("_Glossiness", 0.9f);
            return material;
        }
        private static Material Glass(Color colour)
        {
            var material = new Material(Shader.Find("Standard"));
            material.SetFloat("_Mode", 3f); // transparent
            material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
            material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            material.SetInt("_ZWrite", 0);
            material.EnableKeyword("_ALPHAPREMULTIPLY_ON");
            material.renderQueue = 3000;
            material.color = colour;
            material.SetFloat("_Glossiness", 0.8f);
            return material;
        }
    }
}
