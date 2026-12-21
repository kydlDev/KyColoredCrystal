// KyBrushImporter.cs - editor tool: sets the import settings of the KY Brush mesh and atlas and puts both into the
// mod's AssetBundle, so a rebuild gives the same result every time.

using UnityEditor;
using UnityEngine;

namespace KyColoredCrystal.EditorTools
{
    public static class KyBrushImporter
    {
        private const string BundleName = "kycoloredcrystal";
        private const string ModelPath = "Assets/KyBrush/KyBrush.fbx";
        private const string AtlasPath = "Assets/KyBrush/ky_brush_atlas.png";
        private const string IconPath = "Assets/KyBrush/ky_brush_icon.png";

        // Menu "Valheim/Prepare KY Brush (import settings + bundle name)"; batch: -executeMethod
        // KyColoredCrystal.EditorTools.KyBrushImporter.Prepare
        [MenuItem("Valheim/Prepare KY Brush (import settings + bundle name)")]
        public static void Prepare()
        {
            var texture = (TextureImporter)AssetImporter.GetAtPath(AtlasPath);
            texture.textureType = TextureImporterType.Default;
            texture.sRGBTexture = true;
            texture.filterMode = FilterMode.Point; // Valheim colour textures are point filtered
            texture.mipmapEnabled = false;
            texture.textureCompression = TextureImporterCompression.Uncompressed;
            texture.assetBundleName = BundleName;
            texture.SaveAndReimport();

            var icon = (TextureImporter)AssetImporter.GetAtPath(IconPath);
            icon.textureType = TextureImporterType.Sprite; // the inventory icon, drawn in Unity (128 x 128)
            icon.spriteImportMode = SpriteImportMode.Single;
            icon.filterMode = FilterMode.Bilinear;
            icon.mipmapEnabled = false;
            icon.alphaIsTransparency = true;
            icon.textureCompression = TextureImporterCompression.Uncompressed;
            icon.assetBundleName = BundleName;
            icon.SaveAndReimport();

            var model = (ModelImporter)AssetImporter.GetAtPath(ModelPath);
            // the game's own material shows the atlas, the mod sets it at run time
            model.materialImportMode = ModelImporterMaterialImportMode.None;
            model.isReadable = true;
            model.meshCompression = ModelImporterMeshCompression.Off;
            model.assetBundleName = BundleName;
            model.SaveAndReimport();

            Debug.Log("KyBrushImporter: " + ModelPath + " and " + AtlasPath + " are in bundle '" + BundleName + "'");
        }
    }
}
