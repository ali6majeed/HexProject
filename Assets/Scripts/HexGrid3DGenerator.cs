using UnityEngine;

public class HexGrid3DGenerator : MonoBehaviour
{
    [Header("Prefab")]
    public GameObject tilePrefab;

    [Header("Grid Size")]
    public int width = 9;
    public int height = 16;

    [Header("Spacing")]
    public float hexRadius = 0.6f;

    [Header("Prices")]
    public bool randomizePrices = true;

    void Start()
    {
        Generate();
    }

    public void Generate()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
            Destroy(transform.GetChild(i).gameObject);

        float w = Mathf.Sqrt(3f) * hexRadius;
        float h = 1.5f * hexRadius;

        float gridWidthWorld = (width - 1) * w + (w / 2f);
        float gridHeightWorld = (height - 1) * h;
        Vector3 centerOffset = new Vector3(-gridWidthWorld / 2f, 0f, -gridHeightWorld / 2f);

        int mid = height / 2;

        Tile[,] grid = new Tile[width, height];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float offsetX = (y % 2 == 1) ? w / 2f : 0f;
                Vector3 pos = new Vector3(x * w + offsetX, 0f, y * h) + centerOffset;

                GameObject tileGO = Instantiate(tilePrefab, transform);
                tileGO.transform.localPosition = pos;
                tileGO.name = $"Tile_{x}_{y}";

                Tile tile = tileGO.GetComponent<Tile>();
                if (tile != null)
                {
                    tile.SetCoords(x, y);
                    tile.SetOwner((y < mid) ? Team.A : Team.B);

                    tile.tileType = PickType();
                    tile.RefreshPriceLabel();

                    tile.ShowPrice(false);

                    tile.hasBuilding = false;
                    tile.isMainBase = false;
                    tile.purchasableFor = Team.None;
                    tile.purchasable = false;

                    grid[x, y] = tile;
                }
            }
        }

        if (HexGridManager.I == null)
            gameObject.AddComponent<HexGridManager>();

        HexGridManager.I.Register(grid, width, height);

        // MainBase A
        int baseAX = width / 2;
        int baseAY = 1;
        Tile baseA = grid[baseAX, baseAY];
        if (baseA != null)
        {
            baseA.hasBuilding = true;
            baseA.isMainBase = true;
            baseA.SetOwner(Team.A);
            baseA.ApplyVisual();
            baseA.SpawnBuilding(true);
        }

        // MainBase B
        int baseBX = width / 2;
        int baseBY = height - 2;
        Tile baseB = grid[baseBX, baseBY];
        if (baseB != null)
        {
            baseB.hasBuilding = true;
            baseB.isMainBase = true;
            baseB.SetOwner(Team.B);
            baseB.ApplyVisual();
            baseB.SpawnBuilding(true);
        }

        HexGridManager.I.RecomputePurchasable();
    }

    private TileType PickType()
    {
        if (!randomizePrices)
            return TileType.Random25;

        int r = Random.Range(0, 100);

        // توزيع بسيط (تقدر تغيّره لاحقاً):
        // 60% => 25
        // 25% => 50
        // 10% => 100
        // 5%  => 250
        if (r < 60) return TileType.Random25;
        if (r < 85) return TileType.Guaranteed50;
        if (r < 95) return TileType.Guaranteed100;
        return TileType.Guaranteed250;
    }
}