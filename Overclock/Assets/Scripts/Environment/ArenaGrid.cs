using UnityEngine;

public class ArenaGrid : MonoBehaviour
{
    public int gridWidth = 50;
    public int gridHeight = 50;
    public float cellSize = 1f;
    public float lineWidth = 0.02f;

    public Color gridColor = new Color(0.106f, 0.145f, 0.231f);
    public Material lineMaterial;

    private Transform cam;

    void Start()
    {
        cam = Camera.main.transform;
        GenerateGrid();
    }

    // The grid is only drawn around the camera. It follows the camera in steps of whole
    // cells, so the lines never seem to move and the grid looks like it goes on forever.
    void LateUpdate()
    {
        transform.position = new Vector3(
            Mathf.Round(cam.position.x / cellSize) * cellSize,
            Mathf.Round(cam.position.y / cellSize) * cellSize,
            transform.position.z
        );
    }

    void GenerateGrid()
    {
        float width = gridWidth * cellSize;
        float height = gridHeight * cellSize;

        Vector3 offset = new Vector3(-width / 2, -height / 2, 0);

        // Vertical lines
        for (int x = 0; x <= gridWidth; x++)
        {
            CreateLine(
                offset + new Vector3(x * cellSize, 0, 0),
                offset + new Vector3(x * cellSize, height, 0)
            );
        }

        // Horizontal lines
        for (int y = 0; y <= gridHeight; y++)
        {
            CreateLine(
                offset + new Vector3(0, y * cellSize, 0),
                offset + new Vector3(width, y * cellSize, 0)
            );
        }
    }

    void CreateLine(Vector3 start, Vector3 end)
    {
        GameObject line = new GameObject("Grid Line");
        line.transform.SetParent(transform, false);

        LineRenderer lr = line.AddComponent<LineRenderer>();

        lr.useWorldSpace = false;
        lr.positionCount = 2;
        lr.SetPosition(0, start);
        lr.SetPosition(1, end);

        lr.startWidth = lineWidth;
        lr.endWidth = lineWidth;

        lr.material = lineMaterial;
        lr.startColor = gridColor;
        lr.endColor = gridColor;

        lr.sortingOrder = -10;
    }
}
