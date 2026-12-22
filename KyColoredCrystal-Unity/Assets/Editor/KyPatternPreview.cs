// KyPatternPreview.cs - editor tool: pictures of every crystal pattern on dark, bright and original crystal.

using System.IO;
using UnityEditor;
using UnityEngine;

namespace KyColoredCrystal.EditorTools
{
    public static class KyPatternPreview
    {
        private const string Mesh = "Assets/KyWalls/Source/crystal_wall_glass.asset";
        private const string Normal = "Assets/KyWalls/Source/crystal_window_n.png";
        private const string ShaderPath = "Assets/KyPatterns/KCC_Pattern.shader";
        private const string Photos = "E:/Projects/Valheim/Photos/KyColoredCrystal/";
        private static readonly string[] Names = { "bubbles", "frosted", "cracked", "faceted", "stars", "stained-crys" +
            "tal",
            "chipped", "honeycomb" };

        // original glass, dark, middle, bright, solid dark
        private static readonly Color[] Crystals =
        {
            new Color(1f, 1f, 1f, 0.376f), new Color(0.35f, 0.02f, 0.05f, 0.75f), new Color(0.05f, 0.35f, 0.75f, 0.7f),
            new Color(1f, 0.85f, 0.25f, 0.75f)
        };

        [MenuItem("Valheim/Preview KY Patterns")]
        public static void Render()
        {
            string stamp = System.DateTime.Now.ToString("yyyyMMdd-HHmm");
            for (int pattern = 0; pattern < Names.Length; pattern++)
            {
                Shoot(pattern, 0f, 1800, 620, Photos + stamp + "_pattern-" + Names[pattern] + ".png");
            }

            Debug.Log("KyPatternPreview: pictures in " + Photos + stamp);
        }

        [MenuItem("Valheim/Preview KY Patterns (moving)")]
        public static void RenderMoving()
        {
            string folder = Path.Combine(Path.GetDirectoryName(Application.dataPath), "../_agent/lab/patterns");
            Directory.CreateDirectory(folder);
            foreach (int pattern in new[] { 0, 4 })
            {
                for (int frame = 0; frame < 72; frame++)
                {
                    string file = Names[pattern] + "_" + frame.ToString("00") + ".jpg";
                    Shoot(pattern, frame / 18f, 1200, 414, Path.Combine(folder, file));
                }
            }

            Debug.Log("KyPatternPreview: frames in " + folder);
        }

        /// Dark crystal: the pattern goes towards white. Bright crystal: towards black (user 2026-12-22).
        public static Color Contrast(Color crystal)
        {
            float bright = 0.299f * crystal.r + 0.587f * crystal.g + 0.114f * crystal.b;
            Color towards = bright > 0.5f ? Color.black : Color.white;
            Color mixed = Color.Lerp(crystal, towards, 0.75f);
            return new Color(mixed.r, mixed.g, mixed.b, 1f);
        }

        private static void Shoot(int pattern, float seconds, int width, int height, string path)
        {
            var root = new GameObject("KyPatternRig");
            AmbientSettings before = AmbientSettings.Take();
            try
            {
                RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
                RenderSettings.ambientLight = new Color(0.45f, 0.5f, 0.55f);
                Box(root, new Vector3(0f, -0.05f, 0f), new Vector3(30f, 0.1f, 30f), new Color(0.27f, 0.36f, 0.16f));
                Box(root, new Vector3(0f, 0.5f, 3.2f), new Vector3(30f, 1f, 0.3f), new Color(0.36f, 0.27f, 0.18f));
                for (int i = 0; i < Crystals.Length; i++)
                {
                    var wall = new GameObject("Wall");
                    wall.transform.SetParent(root.transform, false);
                    wall.transform.localPosition = new Vector3((i - 1.5f) * 2.35f, 1f, 0f);
                    wall.transform.localRotation = Quaternion.Euler(0f, 14f, 0f);
                    wall.transform.localScale = new Vector3(2f, 2f, 0.3f);
                    wall.AddComponent<MeshFilter>().sharedMesh = AssetDatabase.LoadAssetAtPath<Mesh>(Mesh);
                    var layer = new Material(AssetDatabase.LoadAssetAtPath<Shader>(ShaderPath));
                    layer.SetFloat("_Pattern", pattern);
                    layer.SetFloat("_TimeShift", 40f + seconds - Shader.GetGlobalVector("_Time").y);
                    layer.SetColor("_Color", Contrast(Crystals[i]));
                    wall.AddComponent<MeshRenderer>().sharedMaterials = new[] { Glass(Crystals[i]), layer };
                }

                var sun = new GameObject("Sun");
                sun.transform.SetParent(root.transform, false);
                sun.transform.rotation = Quaternion.Euler(42f, -28f, 0f);
                Light light = sun.AddComponent<Light>();
                light.type = LightType.Directional;
                light.color = new Color(1f, 0.96f, 0.88f);
                light.intensity = 1.05f;

                var eye = new GameObject("Eye");
                eye.transform.SetParent(root.transform, false);
                eye.transform.position = new Vector3(0f, 1.7f, -8.6f);
                eye.transform.LookAt(new Vector3(0f, 1f, 0f));
                Camera camera = eye.AddComponent<Camera>();
                camera.fieldOfView = 23f;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(0.52f, 0.70f, 0.86f);
                RenderTexture target = RenderTexture.GetTemporary(width, height, 24, RenderTextureFormat.ARGB32,
                    RenderTextureReadWrite.sRGB, 8);
                camera.targetTexture = target;
                camera.Render();
                RenderTexture.active = target;
                var picture = new Texture2D(width, height, TextureFormat.RGB24, false);
                picture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                picture.Apply();
                RenderTexture.active = null;
                camera.targetTexture = null;
                RenderTexture.ReleaseTemporary(target);
                File.WriteAllBytes(path, path.EndsWith(".jpg") ? picture.EncodeToJPG(88) : picture.EncodeToPNG());
                Object.DestroyImmediate(picture);
            }
            finally
            {
                before.Restore();
                Object.DestroyImmediate(root);
            }
        }

        private static void Box(GameObject root, Vector3 at, Vector3 size, Color colour)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.transform.SetParent(root.transform, false);
            box.transform.localPosition = at;
            box.transform.localScale = size;
            var material = new Material(Shader.Find("Standard")) { color = colour };
            material.SetFloat("_Glossiness", 0.05f);
            box.GetComponent<Renderer>().sharedMaterial = material;
        }

        // the values of the game's crystal_window material (faded, metallic 1, gloss 0.9)
        private static Material Glass(Color colour)
        {
            var material = new Material(Shader.Find("Standard"));
            material.SetFloat("_Mode", 2f);
            material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            material.SetInt("_ZWrite", 0);
            material.EnableKeyword("_ALPHABLEND_ON");
            material.EnableKeyword("_NORMALMAP");
            material.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>(Normal));
            material.SetFloat("_BumpScale", 1.2f);
            material.SetFloat("_Metallic", 0.35f);
            material.SetFloat("_Glossiness", 0.9f);
            material.renderQueue = 3000;
            material.color = colour;
            return material;
        }

        private struct AmbientSettings
        {
            private UnityEngine.Rendering.AmbientMode _mode;
            private Color _light;

            public static AmbientSettings Take()
            {
                return new AmbientSettings { _mode = RenderSettings.ambientMode, _light = RenderSettings.ambientLight };
            }

            public void Restore()
            {
                RenderSettings.ambientMode = _mode;
                RenderSettings.ambientLight = _light;
            }
        }
    }
}