using UnityEngine;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(LineRenderer))]
public class GridLineDrawer : MonoBehaviour
{
    public Tilemap tilemap;
    public Color lineColor = Color.black;
    public float lineWidth = 0.02f;

    void Start()
    {
        DrawGridLines();
    }

    void DrawGridLines()
    {
        BoundsInt bounds = tilemap.cellBounds;
        Vector3 cellSize = tilemap.layoutGrid.cellSize;

        for (int x = bounds.xMin; x <= bounds.xMax; x++)
        {
            for (int y = bounds.yMin; y <= bounds.yMax; y++)
            {
                Vector3Int cellPos = new Vector3Int(x, y, 0);
                if (!tilemap.HasTile(cellPos)) continue;

                Vector3 bottomLeft = tilemap.CellToWorld(cellPos);
                Vector3 bottomRight = bottomLeft + new Vector3(cellSize.x, 0, 0);
                Vector3 topLeft = bottomLeft + new Vector3(0, cellSize.y, 0);
                Vector3 topRight = bottomLeft + new Vector3(cellSize.x, cellSize.y, 0);

                DrawLine(bottomLeft, bottomRight);
                DrawLine(bottomRight, topRight);
                DrawLine(topRight, topLeft);
                DrawLine(topLeft, bottomLeft);
            }
        }
    }

    void DrawLine(Vector3 start, Vector3 end)
    {
        GameObject lineObj = new GameObject("Line");
        lineObj.transform.parent = this.transform;
        LineRenderer lr = lineObj.AddComponent<LineRenderer>();

        lr.startWidth = lineWidth;
        lr.endWidth = lineWidth;
        lr.positionCount = 2;
        lr.SetPosition(0, start + new Vector3(0.01f, 0.01f, 0)); // geser sedikit agar tidak ketumpuk
        lr.SetPosition(1, end + new Vector3(0.01f, 0.01f, 0));
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = lineColor;
        lr.endColor = lineColor;
        lr.sortingOrder = 1;
    }
}
