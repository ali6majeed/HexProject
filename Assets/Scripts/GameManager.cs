using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Gold")]
    public int teamAGold = 200;
    public int teamBGold = 200;

    [Header("Income From MainBase")]
    public int incomePerMainBasePerSecond = 5;

    [Header("Income From Gold Mines (auto)")]
    [SerializeField] private int mineIncomeA = 0;
    [SerializeField] private int mineIncomeB = 0;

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

            // ✅ Base Income (MainBase) + ✅ Mine Income (Stacking)
            teamAGold += (basesA * incomePerMainBasePerSecond) + mineIncomeA;
            teamBGold += (basesB * incomePerMainBasePerSecond) + mineIncomeB;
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

    // ✅ Gold Mine Income Register/Unregister
    public void RegisterGoldMine(GoldMineBuilding mine)
    {
        if (mine == null) return;

        int inc = Mathf.Max(0, mine.incomePerSecond);

        if (mine.ownerTeam == Team.A) mineIncomeA += inc;
        else if (mine.ownerTeam == Team.B) mineIncomeB += inc;
    }

    public void UnregisterGoldMine(GoldMineBuilding mine)
    {
        if (mine == null) return;

        int inc = Mathf.Max(0, mine.incomePerSecond);

        if (mine.ownerTeam == Team.A) mineIncomeA -= inc;
        else if (mine.ownerTeam == Team.B) mineIncomeB -= inc;

        // Safety: never go negative
        if (mineIncomeA < 0) mineIncomeA = 0;
        if (mineIncomeB < 0) mineIncomeB = 0;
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

        tile.SetOwner(team);          // ✅ مهم جدًا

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