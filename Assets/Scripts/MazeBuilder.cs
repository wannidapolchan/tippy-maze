using UnityEngine;

public class MazeBuilder : MonoBehaviour
{
    [Header("# wall . floor O hole S start G goal")]
    [TextArea(8, 30)]
    public string layout =
        "#########\n" +
        "#S..#...#\n" +
        "#.#.#.#.#\n" +
        "#.#...#O#\n" +
        "#.#####.#\n" +
        "#...O..G#\n" +
        "#########";

    public float tileSize = 1f;
    public float wallHeight = 1.5f; // ball jump must NOT clear this
    public float floorThickness = 0.2f;

    [Header("Prefabs")]
    public GameObject floorPrefab;
    public GameObject wallPrefab;
    public GameObject holePrefab;
    public GameObject goalPrefab;
    public GameObject spawnPointPrefab;

    [ContextMenu("Build Maze")]
    public void BuildMaze()
    {
        ClearMaze();

        Transform root = new GameObject("Maze").transform;
        root.SetParent(transform, false);

        string[] rows = layout.Replace("\r", "").Split('\n');
        int width = 0;
        foreach (string row in rows) width = Mathf.Max(width, row.Length);

        // center the maze on the board
        Vector3 offset = new Vector3((width - 1) * tileSize / 2f, 0f,
                                     -(rows.Length - 1) * tileSize / 2f);

        for (int r = 0; r < rows.Length; r++)
        {
            for (int c = 0; c < rows[r].Length; c++)
            {
                char t = rows[r][c];
                if (t == ' ') continue;

                Vector3 pos = new Vector3(c * tileSize, 0f, -r * tileSize) - offset;

                if (t != 'O')
                {
                    GameObject floor = Spawn(floorPrefab, root, pos + Vector3.down * floorThickness / 2f);
                    if (floor != null) floor.transform.localScale = new Vector3(tileSize, floorThickness, tileSize);
                }

                if (t == '#')
                {
                    GameObject wall = Spawn(wallPrefab, root, pos + Vector3.up * wallHeight / 2f);
                    if (wall != null) wall.transform.localScale = new Vector3(tileSize, wallHeight, tileSize);
                }
                else if (t == 'O')
                {
                    Spawn(holePrefab, root, pos + Vector3.down * 1f);
                }
                else if (t == 'S')
                {
                    GameObject sp = Spawn(spawnPointPrefab, root, pos + Vector3.up * 0.5f);
                    if (sp != null) sp.name = "SpawnPoint";   // BallController finds it by this name
                }
                else if (t == 'G')
                {
                    Spawn(goalPrefab, root, pos);
                }
            }
        }

#if UNITY_EDITOR
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
#endif
    }

    [ContextMenu("Clear Maze")]
    public void ClearMaze()
    {
        Transform old = transform.Find("Maze");
        if (old != null) DestroyImmediate(old.gameObject);
    }

    GameObject Spawn(GameObject prefab, Transform parent, Vector3 localPos)
    {
        if (prefab == null) return null;

        GameObject obj;
#if UNITY_EDITOR
        obj = (GameObject)UnityEditor.PrefabUtility.InstantiatePrefab(prefab, parent);
#else
        obj = Instantiate(prefab, parent);
#endif
        obj.transform.localPosition = localPos;
        obj.transform.localRotation = Quaternion.identity;
        return obj;
    }
}
