using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Gold")]
    public int teamAGold = 200;
    public int teamBGold = 200;

    [Header("Income From MainBase")]
    public int incomePerMainBasePerSecond = 5;

    [Header("Selection")]
    public Tile selectedTile;

    private float incomeTimer;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        incomeTimer += Time.deltaTime;
        if (incomeTimer >= 1f)
        {
            incomeTimer = 0f;

            int basesA = CountMainBases(Team.A);
            int basesB = CountMainBases(Team.B);

            teamAGold += basesA * incomePerMainBasePerSecond;
            teamBGold += basesB * incomePerMainBasePerSecond;
        }
    }

    private int CountMainBases(Team team)
    {
        if (HexGridManager.I == null) return 0;

        int count = 0;

        for (int y = 0; y < HexGridManager.I.Height; y++)
        {
            for (int x = 0; x < HexGridManager.I.Width; x++)
            {
                Tile t = HexGridManager.I.GetTile(x, y);
                if (t == null) continue;

                if (t.owner == team && t.hasBuilding && t.isMainBase)
                    count++;
            }
        }

        return count;
    }

    public void SelectTile(Tile tile)
    {
        selectedTile = tile;
        Debug.Log("Selected Tile: " + tile.name);
    }

    // ✅ أساس الأونلاين: كل الشراء يمر من هنا
    public void RequestBuy(Team team, Tile tile)
    {
        ExecuteBuy(team, tile);
    }

    private void ExecuteBuy(Team team, Tile tile)
    {
        if (tile == null) return;

        // لازم تكون قابلة للشراء لهذا الفريق
        if (!tile.IsPurchasableFor(team))
            return;

        int cost = tile.GetPrice();

        if (team == Team.A)
        {
            if (teamAGold < cost) return;
            teamAGold -= cost;
        }
        else if (team == Team.B)
        {
            if (teamBGold < cost) return;
            teamBGold -= cost;
        }

        tile.hasBuilding = true;      // ✅ يصير مركز توسعة
        tile.isMainBase = false;      // مو مبنى رئيسي

        tile.ApplyVisual();
        tile.SpawnBuilding(false);

        // بعدها نعيد حساب الرينج
        if (HexGridManager.I != null)
            HexGridManager.I.RecomputePurchasable();

        Debug.Log($"[{team}] bought {tile.name} for {cost} | Gold A={teamAGold} B={teamBGold}");
    }

    // للتوافق مع شغلك الحالي إذا كنت تناديها
    public void TryBuySelectedTile(int pressedCost)
    {
        if (selectedTile == null) return;
        RequestBuy(Team.A, selectedTile);
    }
}