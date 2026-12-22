using UnityEngine;

// draws grid lines around the camera, and follows it so the grid looks endless
public class ArenaGrid : MonoBehaviour
{
    public int gridSize = 50;
    public float cellSize = 1f;
    public float lineWidth = 0.02f;
    public int majorLineEvery = 4; // every 4th line is a bit brighter
    public Color gridColor = new Color(0.08f, 0.11f, 0.18f);
    public Color majorLineColor = new Color(0.11f, 0.15f, 0.26f);
    public Material lineMaterial;

    private Transform cam;

    void Start()
    {
        cam = Camera.main.transform;

        float half = gridSize * cellSize / 2;
        for (int i = 0; i <= gridSize; i++)
        {
            float pos = i * cellSize - half;
            bool major = i % majorLineEvery == 0;
            CreateLine(new Vector3(pos, -half), new Vector3(pos, half), major);
            CreateLine(new Vector3(-half, pos), new Vector3(half, pos), major);
        }
    }

    void LateUpdate()
    {
        // move in steps as big as the gap between bright lines, so the lines never seem to move
        float step = cellSize * majorLineEvery;
        float x = Mathf.Round(cam.position.x / step) * step;
        float y = Mathf.Round(cam.position.y / step) * step;
        transform.position = new Vector3(x, y, transform.position.z);
    }

    void CreateLine(Vector3 start, Vector3 end, bool major)
    {
        LineRenderer line = new GameObject("Grid Line").AddComponent<LineRenderer>();
        line.transform.SetParent(transform, false);
        line.useWorldSpace = false;
        line.SetPosition(0, start);
        line.SetPosition(1, end);
        line.widthMultiplier = lineWidth;
        line.material = lineMaterial;

        Color color = gridColor;
        line.sortingOrder = -10;
        if (major)
        {
            color = majorLineColor;
            line.sortingOrder = -9;
        }
        line.startColor = color;
        line.endColor = color;
    }
}
