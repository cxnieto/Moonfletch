using UnityEditor;
using UnityEngine;

public class MoonfletchImport : AssetPostprocessor
{
    private void OnPreprocessTexture()
    {
        var importer = (TextureImporter)assetImporter;
        if (assetPath.StartsWith("Assets/Resources/Ui/"))
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.spritePixelsPerUnit = 100f;
            bool hatch = assetPath.EndsWith("hatch.png");
            importer.wrapMode = hatch ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            importer.filterMode = hatch ? FilterMode.Point : FilterMode.Bilinear;
            importer.spriteBorder = System.IO.Path.GetFileNameWithoutExtension(assetPath) switch
            {
                "panel" => new Vector4(64f, 64f, 64f, 64f),
                "button" or "button_on" => new Vector4(40f, 40f, 40f, 40f),
                _ => Vector4.zero
            };
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
            return;
        }
        if (!assetPath.EndsWith("Art/Palette.png")) return;
        importer.filterMode = FilterMode.Point;
        importer.mipmapEnabled = false;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
    }

    private void OnPreprocessModel()
    {
        if (!assetPath.StartsWith("Assets/Resources/Models/")) return;
        var importer = (ModelImporter)assetImporter;
        importer.materialImportMode = ModelImporterMaterialImportMode.None;
        importer.importAnimation = false;
        importer.importCameras = false;
        importer.importLights = false;
        importer.importBlendShapes = true;
        importer.animationType = ModelImporterAnimationType.None;
    }
}
