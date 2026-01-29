using UnityEngine;
using UnityEditor;
using System.IO;

public class TextureImportPostprocessor : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
#if UNITY_2018_1_OR_NEWER
        return;
#else
        if (File.Exists(assetImporter.assetPath + ".meta"))
            return;
#endif

        TextureImporter textureImporter = (TextureImporter)assetImporter;
        
        textureImporter.sRGBTexture = true;
        textureImporter.textureType = TextureImporterType.Sprite;
        textureImporter.spriteImportMode = SpriteImportMode.Single;
        textureImporter.alphaSource = TextureImporterAlphaSource.FromInput;
        textureImporter.alphaIsTransparency = true;
        textureImporter.isReadable = false;
        textureImporter.mipmapEnabled = false;
        textureImporter.wrapMode = TextureWrapMode.Clamp;
        textureImporter.filterMode = FilterMode.Bilinear;
        textureImporter.anisoLevel = 1;
    }
}

