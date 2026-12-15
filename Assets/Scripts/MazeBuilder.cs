using UnityEngine;

public class MazeBuilder : MonoBehaviour
{
    [Header("# wall   . floor   O hole   S start   G goal hole")]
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
    public float wallHeight = 1.5f;
    public float floorThickness = 0.2f;

    [Tooltip("Width of the gap in a hole tile. Must be a little bigger than the ball, or the ball rolls over it.")]
    public float holeSize = 0.8f;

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

                // full floor everywhere except holes and the goal hole
                if (t != 'O' && t != 'G')
                    SpawnFloor(root, pos, new Vector3(tileSize, floorThickness, tileSize));

                if (t == '#')
                {
                    GameObject wall = Spawn(wallPrefab, root, pos + Vector3.up * wallHeight / 2f);
                    if (wall != null) wall.transform.localScale = new Vector3(tileSize, wallHeight, tileSize);
                }
                else if (t == 'O')
                {
                    BuildHole(root, pos);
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

        // invisible lid on top of the walls, so the ball can never jump over a wall
        GameObject lid = new GameObject("InvisibleLid");
        lid.transform.SetParent(root, false);
        BoxCollider lidBox = lid.AddComponent<BoxCollider>();
        lidBox.center = new Vector3(0f, wallHeight + 0.25f, 0f);
        lidBox.size = new Vector3(width * tileSize, 0.5f, rows.Length * tileSize);

#if UNITY_EDITOR
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
#endif
    }

    // A hole tile = a smaller gap in the middle with floor strips around it
    void BuildHole(Transform root, Vector3 pos)
    {
        float gap = Mathf.Min(holeSize, tileSize);
        float border = (tileSize - gap) / 2f;

        if (border > 0.001f)
        {
            float side = gap / 2f + border / 2f;
            // front and back strips (full width)
            SpawnFloor(root, pos + new Vector3(0f, 0f, side), new Vector3(tileSize, floorThickness, border));
            SpawnFloor(root, pos + new Vector3(0f, 0f, -side), new Vector3(tileSize, floorThickness, border));
            // left and right strips (between them)
            SpawnFloor(root, pos + new Vector3(side, 0f, 0f), new Vector3(border, floorThickness, gap));
            SpawnFloor(root, pos + new Vector3(-side, 0f, 0f), new Vector3(border, floorThickness, gap));
        }

        GameObject hole = Spawn(holePrefab, root, pos + Vector3.down * 1f);
        if (hole != null) hole.transform.localScale = new Vector3(gap, 1f, gap);
    }

    void SpawnFloor(Transform root, Vector3 pos, Vector3 size)
    {
        GameObject floor = Spawn(floorPrefab, root, pos + Vector3.down * floorThickness / 2f);
        if (floor != null) floor.transform.localScale = size;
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
        GameObject obj = Instantiate(prefab, parent);
        obj.transform.localPosition = localPos;
        obj.transform.localRotation = Quaternion.identity;
        return obj;
    }
}