using UnityEngine;
using UnityEngine.Tilemaps;

public class GridManager : MonoBehaviour
{
    public Tilemap tilemap;

    public Vector3Int WorldToGridPosition(Vector3 worldPos)
    {
        return tilemap.WorldToCell(worldPos);
    }

    public Vector3 GridToWorldPosition(Vector3Int gridPos)
    {
        return tilemap.CellToWorld(gridPos) + new Vector3(0.5f, 0.5f, 0f); // Tengah tile
    }

    public bool IsWalkable(Vector3Int pos)
    {
        return tilemap.HasTile(pos); // Hanya tile yang ada
    }

    public bool IsOccupied(Vector3Int gridPos)
    {
        foreach (PlayerMover player in Object.FindObjectsByType<PlayerMover>(FindObjectsSortMode.None))
        {
            if (WorldToGridPosition(player.transform.position) == gridPos)
                return true;
        }

        foreach (EnemyTarget enemy in Object.FindObjectsByType<EnemyTarget>(FindObjectsSortMode.None))
        {
            if (WorldToGridPosition(enemy.transform.position) == gridPos)
                return true;
        }

        return false;
    }
}
