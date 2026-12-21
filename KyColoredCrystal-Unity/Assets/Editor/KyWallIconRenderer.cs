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
                Vector3 center = new Vector3(0f, size * 0.5f, 0f);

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
        // thickness: the same table as ArchFillerRules in the mod.
        private static readonly float[] GraustenWall =
            { -1.04f, 0f, 0.52f, 0f, 0.35f, 0.49f, -0.05f, 0.96f, -0.51f, 1.36f, -1.04f, 1.72f };

        private static void RenderArches()
        {
            foreach (int thickness in Thicknesses)
            {
                string name = "ky_arch_grausten_wall" + (thickness != 100 ? "_t" + thickness : string.Empty);
                string path = Folder + "/" + name + ".png";
                RenderArch(GraustenWall, 0.17f * thickness / 100f, path);
                ImportLater.Add(path);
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
                Shoot(root, new Vector3(-0.1f, 0.95f, 0f), 1.5f, path);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        // The mod's mesh: the outline as front and back cap and the side faces (fan caps, the outlines are convex).
        private static Mesh Extrude(float[] p, float half)
        {
            int n = p.Length / 2;
            var v = new System.Collections.Generic.List<Vector3>();
            var tri = new System.Collections.Generic.List<int>();
            for (int i = 0; i < n; i++) v.Add(new Vector3(p[i * 2], p[i * 2 + 1], -half));
            for (int i = 0; i < n; i++) v.Add(new Vector3(p[i * 2], p[i * 2 + 1], half));
            for (int i = 1; i < n - 1; i++)
            {
                tri.AddRange(new[] { 0, i + 1, i, n, n + i, n + i + 1 });
            }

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
