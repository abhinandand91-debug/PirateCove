using UnityEditor;

namespace PirateCove.Editor
{
    // Import settings for the models and textures that Tools/Blender produces
    public static class PirateCoveImporter
    {
        public const string Art = "Assets/_Project/Art";

        public static void Apply()
        {
            Model("Symbols");
            Model("Machine");
            Texture("T_Symbols_Albedo", true);
            Texture("T_Machine_Albedo", true);
            Texture("T_Symbols_Surface", false);
            Texture("T_Machine_Surface", false);
            Backdrop();
            Reflections();
        }

        private static void Model(string name)
        {
            var importer = (ModelImporter)AssetImporter.GetAtPath(Art + "/Models/" + name + ".fbx");
            importer.bakeAxisConversion = false;
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
            importer.animationType = ModelImporterAnimationType.None;
            importer.importAnimation = false;
            importer.importCameras = false;
            importer.importLights = false;
            importer.importTangents = ModelImporterTangents.None;
            importer.isReadable = false;
            importer.SaveAndReimport();
        }

        private static void Texture(string name, bool isColour)
        {
            TextureImporter importer = TextureAt(name + ".png");
            importer.sRGBTexture = isColour;
            importer.maxTextureSize = 2048;
            importer.anisoLevel = 4;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.SaveAndReimport();
        }

        private static void Backdrop()
        {
            TextureImporter importer = TextureAt("T_Backdrop.png");
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.mipmapEnabled = false;
            importer.maxTextureSize = 4096;
            importer.wrapMode = UnityEngine.TextureWrapMode.Clamp;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.SaveAndReimport();
        }

        private static void Reflections()
        {
            TextureImporter importer = TextureAt("T_Reflections.hdr");
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.textureShape = TextureImporterShape.TextureCube;
            settings.generateCubemap = TextureImporterGenerateCubemap.Cylindrical;
            settings.cubemapConvolution = TextureImporterCubemapConvolution.Specular;
            settings.seamlessCubemap = true;
            settings.mipmapEnabled = true;
            importer.SetTextureSettings(settings);
            importer.maxTextureSize = 512;
            importer.SaveAndReimport();
        }

        private static TextureImporter TextureAt(string file)
        {
            return (TextureImporter)AssetImporter.GetAtPath(Art + "/Textures/" + file);
        }
    }
}
