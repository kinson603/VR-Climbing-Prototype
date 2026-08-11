using UnityEngine;
using UnityEditor;

public class AutoAssignURPTextures
{
    [MenuItem("Tools/Auto Assign URP Textures")]
    static void AssignTextures()
    {
        string[] materialGUIDs =
            AssetDatabase.FindAssets("t:Material");

        int count = 0;

        foreach (string guid in materialGUIDs)
        {
            string matPath =
                AssetDatabase.GUIDToAssetPath(guid);

            Material mat =
                AssetDatabase.LoadAssetAtPath<Material>(matPath);

            if (mat == null)
                continue;

            // 只處理 URP/Lit
            if (mat.shader.name !=
                "Universal Render Pipeline/Lit")
                continue;

            // Material 名稱
            string baseName = mat.name;

            // 找 Texture
            Texture2D bc =
                FindTexture(baseName + "_BC");

            Texture2D nm =
                FindTexture(baseName + "_NM");

            Texture2D oc =
                FindTexture(baseName + "_OC");

            // Base Map
            if (bc != null)
            {
                mat.SetTexture("_BaseMap", bc);
            }

            // Normal Map
            if (nm != null)
            {
                SetTextureAsNormalMap(nm);

                mat.SetTexture("_BumpMap", nm);
                mat.EnableKeyword("_NORMALMAP");
            }

            // Occlusion Map
            if (oc != null)
            {
                mat.SetTexture("_OcclusionMap", oc);
            }

            EditorUtility.SetDirty(mat);

            count++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"Finished Assigning Textures: {count} materials");
    }

    static Texture2D FindTexture(string textureName)
    {
        string[] guids =
            AssetDatabase.FindAssets(textureName + " t:Texture");

        foreach (string guid in guids)
        {
            string path =
                AssetDatabase.GUIDToAssetPath(guid);

            Texture2D tex =
                AssetDatabase.LoadAssetAtPath<Texture2D>(path);

            if (tex != null &&
                tex.name == textureName)
            {
                return tex;
            }
        }

        return null;
    }

    static void SetTextureAsNormalMap(Texture2D texture)
    {
        string path = AssetDatabase.GetAssetPath(texture);

        TextureImporter importer =
            AssetImporter.GetAtPath(path)
            as TextureImporter;

        if (importer != null)
        {
            if (importer.textureType !=
                TextureImporterType.NormalMap)
            {
                importer.textureType =
                    TextureImporterType.NormalMap;

                importer.SaveAndReimport();
            }
        }
    }
}