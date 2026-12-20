using UnityEngine;

public class ArenaGrid : MonoBehaviour
{
    public int gridWidth = 50000000;
    public int gridHeight = 500000000;
    public float cellSize = 1f;
    public float lineWidth = 0.02f;

    public Color gridColor = new Color(0.106f, 0.145f, 0.231f);
    public Material lineMaterial;

    void Start()
    {
        GenerateGrid();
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
