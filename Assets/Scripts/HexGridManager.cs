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

    // odd-r neighbors (مطابق لطريقة التوليد عندك: صفوف y الفردية لها offsetX)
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

        // 1) reset
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                var t = tiles[x, y];
                if (t == null) continue;

                t.purchasableFor = Team.None;
                t.purchasable = false;
                t.ShowPrice(false);
            }

        // 2) فتح حول مباني Team.A (مع إظهار الأرقام)
        OpenRingForTeam(Team.A, showPricesForTeamA: true);

        // 3) فتح حول مباني Team.B (بدون أرقام)
        OpenRingForTeam(Team.B, showPricesForTeamA: false);
    }

    private void OpenRingForTeam(Team team, bool showPricesForTeamA)
    {
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                var t = tiles[x, y];
                if (t == null) continue;

                if (t.owner == team && t.hasBuilding)
                {
                    foreach (var nt in GetNeighbors(t))
                    {
                        if (nt.owner == team && !nt.hasBuilding)
                        {
                            nt.purchasableFor = team;

                            if (team == Team.A)
                            {
                                nt.purchasable = true; // اللاعب يقدر يضغط
                                nt.RefreshPriceLabel();
                                nt.ShowPrice(showPricesForTeamA);
                            }
                            else
                            {
                                // الخصم AI فقط (بدون أرقام)
                                nt.purchasable = false;
                                nt.ShowPrice(false);
                            }
                        }
                    }
                }
            }
    }

    // للـAI: ما نعتمد على purchasable (هذي للضغط حق اللاعب)، نعتمد على purchasableFor
    public List<Tile> GetPurchasableTiles(Team team)
    {
        List<Tile> list = new List<Tile>();
        if (tiles == null) return list;

        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                var t = tiles[x, y];
                if (t == null) continue;

                if (t.purchasableFor == team && !t.hasBuilding)
                    list.Add(t);
            }

        return list;
    }
}