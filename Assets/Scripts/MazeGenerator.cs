using UnityEngine;

public class MazeGenerator : MonoBehaviour
{
    [Header("迷路の設定")]
    public int wallCount = 12; // 生成する壁の数

    void Start()
    {
        GenerateRandomMaze();
    }

    void GenerateRandomMaze()
    {
        // 壁をまとめる親オブジェクトを作成
        GameObject mazeRoot = new GameObject("RandomMaze");

        System.Random rand = new System.Random();
        int spawnedCount = 0;

        // URPマテリアル（青系）を動的に作成して適用
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material wallMat = new Material(shader);
        wallMat.color = new Color(0.2f, 0.5f, 0.8f);

        for (int i = 0; i < wallCount * 2 && spawnedCount < wallCount; i++)
        {
            // X: -12 ~ 12, Z: -12 ~ 12 の範囲でグリッド状にランダム配置
            float x = (float)(rand.Next(-6, 7) * 2);
            float z = (float)(rand.Next(-6, 7) * 2);

            // プレイヤーの初期位置 [0, 0, 0] 周辺（中央）は壁が被らないように除外
            if (Mathf.Abs(x) < 3f && Mathf.Abs(z) < 3f) continue;

            // キューブ（壁）を動的に生成
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = $"Wall_{spawnedCount}";
            wall.transform.position = new Vector3(x, 1f, z);
            wall.transform.localScale = new Vector3(2f, 2f, 2f);
            wall.transform.parent = mazeRoot.transform;

            // マテリアルを適用
            if (wall.TryGetComponent<MeshRenderer>(out var renderer))
            {
                renderer.material = wallMat;
            }

            spawnedCount++;
        }

        Debug.Log($"[MazeGenerator] ランダム迷路の壁 {spawnedCount} 個を生成しました。");
    }
}
