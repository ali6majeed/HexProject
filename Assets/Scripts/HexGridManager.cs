using System.Collections.Generic;
using UnityEngine;

public class HexGridManager : MonoBehaviour
{
    public static HexGridManager I;

    private Tile[,] tiles;
    private int width;
    private int height;

    public int Width => width;
    public int Height => height;

    private void Awake()
    {
        if (I != null && I != this)
        {
            Destroy(gameObject);
            return;
        }
        I = this;
    }

    public void Register(Tile[,] grid, int w, int h)
    {
        tiles = grid;
        width = w;
        height = h;
    }

    public Tile GetTile(int x, int y)
    {
        if (tiles == null) return null;
        if (x < 0 || y < 0 || x >= width || y >= height) return null;
        return tiles[x, y];
    }

    // odd-r neighbors
    public List<Tile> GetNeighbors(Tile t)
    {
        List<Tile> n = new List<Tile>(6);
        int x = t.X;
        int y = t.Y;

        bool odd = (y % 2 == 1);

        int[,] dirsEven = new int[,] { { +1, 0 }, { 0, -1 }, { -1, -1 }, { -1, 0 }, { -1, +1 }, { 0, +1 } };
        int[,] dirsOdd = new int[,] { { +1, 0 }, { +1, -1 }, { 0, -1 }, { -1, 0 }, { 0, +1 }, { +1, +1 } };

        var dirs = odd ? dirsOdd : dirsEven;

        for (int i = 0; i < 6; i++)
        {
            Tile nt = GetTile(x + dirs[i, 0], y + dirs[i, 1]);
            if (nt != null) n.Add(nt);
        }

        return n;
    }

    public void RecomputePurchasable()
    {
        if (tiles == null) return;

        // 1) Reset
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                var t = tiles[x, y];
                if (t == null) continue;

                t.purchasableFor = Team.None;
                t.purchasable = false;
                t.ShowPrice(false);
            }
        }

        // 2) افتح المحايد حول Team.A
        MarkNeutralFrontierForTeam(Team.A);

        // 3) افتح المحايد حول Team.B
        MarkNeutralFrontierForTeam(Team.B);

        // 4) أظهر الأسعار فقط للاعب Team.A
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                var t = tiles[x, y];
                if (t == null) continue;

                if (t.purchasableFor == Team.A)
                {
                    t.purchasable = true;
                    t.RefreshPriceLabel();
                    t.ShowPrice(true);
                }
                else
                {
                    t.purchasable = false;
                    t.ShowPrice(false);
                }
            }
        }
    }

    private void MarkNeutralFrontierForTeam(Team team)
    {
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                var t = tiles[x, y];
                if (t == null) continue;

                // أي تايل مملوكة للفريق تعتبر نقطة توسع
                if (t.owner != team || !t.hasBuilding)
                    continue;

                foreach (var nt in GetNeighbors(t))
                {
                    if (nt == null) continue;
                    if (nt.hasBuilding) continue;

                    // إذا التايل للخصم: ممنوع شراء
                    if (nt.owner != Team.None && nt.owner != team) continue;

                    // إذا التايل لك وفاضية: تظل قابلة للشراء لك
                    if (nt.owner == team)
                    {
                        nt.purchasableFor = team;
                        continue;
                    }

                    // إذا التايل محايدة: نفس منطق الفتح القديم
                    if (nt.purchasableFor == Team.None)
                    {
                        nt.purchasableFor = team;
                    }
                    else if (nt.purchasableFor != team)
                    {
                        nt.purchasableFor = Team.None;
                    }
                }
            }
        }
    }

    public List<Tile> GetPurchasableTiles(Team team)
    {
        List<Tile> list = new List<Tile>();
        if (tiles == null) return list;

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                var t = tiles[x, y];
                if (t == null) continue;

                if (t.purchasableFor == team && !t.hasBuilding)
                    list.Add(t);
            }
        }

        return list;
    }
}