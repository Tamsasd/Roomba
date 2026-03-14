using UnityEngine;

public class Floor : MonoBehaviour
{
    public GameObject tilePrefab;

    public int rows = 10;
    public int columns = 10;

    float tileSize = 0;

    private Tile[,] tiles;

    private int totalTiles;

    private void Start()
    {
        tileSize = tilePrefab.GetComponent<Renderer>().bounds.size.x;
        GenerateTiles();
    }

    public void GenerateTiles()
    {
        tiles = new Tile[rows, columns];
        totalTiles = rows * columns;

        Vector3 origin = transform.position;
        float width = columns * tileSize;
        float length = rows * tileSize;
        float startX = origin.x - width / 2 + tileSize / 2;
        float startZ = origin.z - length / 2 + tileSize / 2;

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < columns; c++)
            {
                Vector3 tilePos = new Vector3(
                    startX + c * tileSize,
                    origin.y,
                    startZ + r * tileSize
                );

                GameObject tileObj = Instantiate(tilePrefab, tilePos, Quaternion.identity, transform);
                tileObj.name = $"Tile_{r}_{c}";

                Tile tile = tileObj.GetComponent<Tile>();
                tiles[r, c] = tile;
            }
        }
    }

    public void ResetAllTilesToDirty()
    {
        foreach (Tile tile in tiles)
        {
            tile.SetDirty();
        }
    }

    public float GetCleanPercentage()
    {
        if (totalTiles == 0)
            return 0;

        int cleanCount = 0;

        foreach (Tile tile in tiles)
        {
            if (tile.IsClean)
                cleanCount++;
        }

        return (float)cleanCount / totalTiles;
    }

}