using UnityEngine;
using UnityEditor;

public class ConvertToURP
{
    [MenuItem("Tools/Convert Materials To URP")]
    static void Convert()
    {
        string[] guids = AssetDatabase.FindAssets("t:Material");

        Shader urpShader =
            Shader.Find("Universal Render Pipeline/Lit");

        foreach (string guid in guids)
        {
            string path =
                AssetDatabase.GUIDToAssetPath(guid);

            Material mat =
                AssetDatabase.LoadAssetAtPath<Material>(path);

            if (mat == null)
                continue;

            Texture main =
                mat.GetTexture("_MainTexture");

            Texture normal =
                mat.GetTexture("_NormalMap");

            Texture ao =
                mat.GetTexture("_Occlusion");

            mat.shader = urpShader;

            if (main)
                mat.SetTexture("_BaseMap", main);

            if (normal)
                mat.SetTexture("_BumpMap", normal);

            if (ao)
                mat.SetTexture("_OcclusionMap", ao);

            EditorUtility.SetDirty(mat);
        }

        AssetDatabase.SaveAssets();

        Debug.Log("Converted Materials To URP");
    }
}