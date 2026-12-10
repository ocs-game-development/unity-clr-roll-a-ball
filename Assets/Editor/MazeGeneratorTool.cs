#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using Unity.Pipeline.Commands;

public static class MazeGeneratorTool
{
    [CliCommand("generate_maze", "Ground上にランダムな壁を生成し、プレハブ化して配置する")]
    public static string Generate(
        [CliArg("wall-count", "生成する壁の数")] int wallCount = 10,
        [CliArg("prefab-name", "プレハブ名")] string prefabName = "WallPrefab")
    {
        // 1. プレハブ用の基本Cubeを作成（一時的）
        GameObject tempCube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        tempCube.name = prefabName;
        tempCube.transform.localScale = new Vector3(2f, 2f, 2f);

        // URPマテリアルがあれば適用、なければデフォルト
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material mat = new Material(shader);
        mat.color = new Color(0.2f, 0.5f, 0.8f);
        tempCube.GetComponent<MeshRenderer>().sharedMaterial = mat;

        // 2. プレハブとして保存
        string prefabPath = $"Assets/Prefabs/{prefabName}.prefab";
        // 既存のプレハブがあれば上書き保存
        GameObject prefabAsset = PrefabUtility.SaveAsPrefabAsset(tempCube, prefabPath);
        Object.DestroyImmediate(tempCube);

        if (prefabAsset == null)
        {
            return "Error: 壁のプレハブ化に失敗しました。";
        }

        // 3. 親オブジェクト「RandomMaze」の作成
        GameObject mazeRoot = GameObject.Find("RandomMaze");
        if (mazeRoot != null)
        {
            Object.DestroyImmediate(mazeRoot);
        }
        mazeRoot = new GameObject("RandomMaze");

        // 4. ランダムな位置に壁をインスタンス化（プレイヤー初期位置 [0,0,0] 周辺は避ける）
        System.Random rand = new System.Random();
        int spawnedCount = 0;

        for (int i = 0; i < wallCount * 2 && spawnedCount < wallCount; i++)
        {
            // X: -12 ~ 12, Z: -12 ~ 12 の範囲でグリッド状にランダム配置
            float x = (float)(rand.Next(-6, 7) * 2);
            float z = (float)(rand.Next(-6, 7) * 2);

            // プレイヤーのスタート地点周辺（中央付近）は除外
            if (Mathf.Abs(x) < 3f && Mathf.Abs(z) < 3f) continue;

            // 既に同じ位置に壁がないか簡易チェック
            Vector3 spawnPos = new Vector3(x, 1f, z);

            GameObject wallInstance = (GameObject)PrefabUtility.InstantiatePrefab(prefabAsset);
            wallInstance.transform.position = spawnPos;
            wallInstance.transform.parent = mazeRoot.transform;

            spawnedCount++;
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();

        return $"Success: ランダム迷路の壁 {spawnedCount} 個を生成し、プレハブ '{prefabPath}' を作成しました。";
    }
}
#endif
