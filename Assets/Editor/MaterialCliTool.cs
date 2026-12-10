#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using Unity.Pipeline.Commands;

public static class MaterialCliTool
{
    [CliCommand("material_tool", "URPマテリアルを作成・色設定し、指定した複数のオブジェクトに割り当てる")]
    public static string Apply(
        [CliArg("mat-name", "作成するマテリアル名", Required = true)] string matName,
        [CliArg("hex", "16進数カラーコード (例: #FF4444)")] string color = "#FFFFFF",
        [CliArg("targets", "適用対象オブジェクトのパス (カンマ区切り)")] string targets = "",
        [CliArg("folder", "保存先フォルダ")] string folder = "Assets/Materials",
        [CliArg("metallic", "メタリック値 (0.0〜1.0)")] float metallic = 0f,
        [CliArg("smoothness", "スムースネス値 (0.0〜1.0)")] float smoothness = 0.5f)
    {
        string cleanFolder = folder.Trim().TrimEnd('/');
        EnsureFolderExists(cleanFolder);

        // URP Lit シェーダーの安全なフォールバック検索
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("URP/Lit");
        if (shader == null) shader = Shader.Find("Standard");

        if (shader == null)
        {
            return "Error: 利用可能なシェーダー（URP/Lit または Standard）が見つかりませんでした。";
        }

        string assetPath = $"{cleanFolder}/{matName}.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(assetPath);
        if (mat == null)
        {
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, assetPath);
        }
        else if (mat.shader != shader)
        {
            mat.shader = shader;
        }

        if (ColorUtility.TryParseHtmlString(color, out Color parsedColor))
        {
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", parsedColor);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", parsedColor);
            mat.color = parsedColor;
        }
        else
        {
            return $"Error: カラーコード '{color}' の形式が不正です（例: #FF4444）。";
        }

        if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", Mathf.Clamp01(metallic));
        if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", Mathf.Clamp01(smoothness));

        EditorUtility.SetDirty(mat);

        int appliedCount = 0;
        List<string> missingTargets = new List<string>();

        if (!string.IsNullOrWhiteSpace(targets))
        {
            string[] targetList = targets.Split(',');
            foreach (string rawTarget in targetList)
            {
                string path = rawTarget.Trim();
                if (string.IsNullOrEmpty(path)) continue;

                GameObject go = FindGameObjectByPath(path);
                if (go != null)
                {
                    MeshRenderer renderer = go.GetComponent<MeshRenderer>();
                    if (renderer != null)
                    {
                        Undo.RecordObject(renderer, "Assign Material via CLI");
                        renderer.sharedMaterial = mat;
                        EditorUtility.SetDirty(renderer);
                        appliedCount++;
                    }
                    else
                    {
                        missingTargets.Add($"{path} (MeshRendererがありません)");
                    }
                }
                else
                {
                    missingTargets.Add($"{path} (オブジェクトが見つかりません)");
                }
            }
        }

        AssetDatabase.SaveAssets();
        if (appliedCount > 0)
        {
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        }

        string result = $"Success: '{assetPath}' (Color: {color}) を {appliedCount} 個のオブジェクトに適用しました。";
        if (missingTargets.Count > 0)
        {
            result += $" [Warning: 未適用 -> {string.Join(", ", missingTargets)}]";
        }
        return result;
    }

    private static void EnsureFolderExists(string folderPath)
    {
        if (AssetDatabase.IsValidFolder(folderPath)) return;
        string[] parts = folderPath.Split('/');
        string current = parts.GetValue(0).ToString();
        for (int i = 1; i < parts.Length; i++)
        {
            string part = parts.GetValue(i).ToString();
            string next = $"{current}/{part}";
            if (!AssetDatabase.IsValidFolder(next))
            {
                AssetDatabase.CreateFolder(current, part);
            }
            current = next;
        }
    }

    private static GameObject FindGameObjectByPath(string path)
    {
        GameObject found = GameObject.Find(path);
        if (found != null) return found;

        string cleanPath = path.TrimStart('/');
        string[] segments = cleanPath.Split('/');
        string rootName = segments.GetValue(0).ToString();

        var activeScene = EditorSceneManager.GetActiveScene();
        foreach (GameObject root in activeScene.GetRootGameObjects())
        {
            if (root.name != rootName) continue;
            Transform current = root.transform;
            bool match = true;
            for (int i = 1; i < segments.Length; i++)
            {
                current = current.Find(segments.GetValue(i).ToString());
                if (current == null) { match = false; break; }
            }
            if (match && current != null) return current.gameObject;
        }
        return null;
    }
}
#endif
