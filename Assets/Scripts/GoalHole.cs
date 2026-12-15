using UnityEngine;

// Put this on the Goal prefab, then click the three dots on this component > Build Goal Hole.
// It makes a glowing cup in the floor. The ball drops in and the level is won.
[RequireComponent(typeof(BoxCollider))]
public class GoalHole : MonoBehaviour
{
    public float size = 1f;            // same as the maze tileSize
    public float depth = 1f;           // how deep the cup is
    public float wallThickness = 0.1f;

    [Header("Look")]
    public Material cupMaterial;       // inside of the cup
    public Material glowMaterial;      // rim and bottom (use an Emission material)
    public Color lightColor = new Color(1f, 0.85f, 0.3f);
    public float lightIntensity = 3f;

    [ContextMenu("Build Goal Hole")]
    public void Build()
    {
        Transform old = transform.Find("Cup");
        if (old != null) DestroyImmediate(old.gameObject);

        Transform cup = new GameObject("Cup").transform;
        cup.SetParent(transform, false);

        float half = size / 2f;
        float t = wallThickness;
        float outer = size + 2f * t;

        // bottom of the cup
        MakeBox(cup, "Bottom", new Vector3(0f, -depth, 0f), new Vector3(outer, t, outer), glowMaterial);

        // 4 walls of the cup (just outside the tile, so the gap is a full tile wide)
        MakeBox(cup, "WallFront", new Vector3(0f, -depth / 2f, half + t / 2f), new Vector3(outer, depth, t), cupMaterial);
        MakeBox(cup, "WallBack", new Vector3(0f, -depth / 2f, -half - t / 2f), new Vector3(outer, depth, t), cupMaterial);
        MakeBox(cup, "WallRight", new Vector3(half + t / 2f, -depth / 2f, 0f), new Vector3(t, depth, size), cupMaterial);
        MakeBox(cup, "WallLeft", new Vector3(-half - t / 2f, -depth / 2f, 0f), new Vector3(t, depth, size), cupMaterial);

        // glowing rim around the top of the hole
        float rimH = 0.04f;
        MakeBox(cup, "RimFront", new Vector3(0f, rimH / 2f, half + t / 2f), new Vector3(outer, rimH, t), glowMaterial);
        MakeBox(cup, "RimBack", new Vector3(0f, rimH / 2f, -half - t / 2f), new Vector3(outer, rimH, t), glowMaterial);
        MakeBox(cup, "RimRight", new Vector3(half + t / 2f, rimH / 2f, 0f), new Vector3(t, rimH, size), glowMaterial);
        MakeBox(cup, "RimLeft", new Vector3(-half - t / 2f, rimH / 2f, 0f), new Vector3(t, rimH, size), glowMaterial);

        // light shining out of the hole so players can see the goal from far away
        GameObject lightObj = new GameObject("GoalLight");
        lightObj.transform.SetParent(cup, false);
        lightObj.transform.localPosition = new Vector3(0f, 0.3f, 0f);
        Light glow = lightObj.AddComponent<Light>();
        glow.type = LightType.Point;
        glow.color = lightColor;
        glow.intensity = lightIntensity;
        glow.range = 3f;

        // the win trigger sits inside the cup, so the ball has to drop in
        BoxCollider trigger = GetComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.center = new Vector3(0f, -depth * 0.6f, 0f);
        trigger.size = new Vector3(size * 0.9f, depth * 0.6f, size * 0.9f);

#if UNITY_EDITOR
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
#endif
    }

    void MakeBox(Transform parent, string name, Vector3 localPos, Vector3 localScale, Material mat)
    {
        GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = name;
        box.transform.SetParent(parent, false);
        box.transform.localPosition = localPos;
        box.transform.localScale = localScale;
        if (mat != null) box.GetComponent<Renderer>().sharedMaterial = mat;
    }
}