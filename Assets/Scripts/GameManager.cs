using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Gold")]
    public int teamAGold = 200;
    public int teamBGold = 200;

    [Header("Selection")]
    public Tile selectedTile;

    private void Awake()
    {
        Instance = this;
    }

    public void SelectTile(Tile tile)
    {
        selectedTile = tile;
        Debug.Log("Selected Tile: " + tile.name);
    }

    // ✅ أساس الأونلاين: كل الشراء يمر من هنا
    public void RequestBuy(Team team, Tile tile)
    {
        // لاحقًا للأونلاين: بدل Execute مباشرة، نرسل Network Command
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

        // ✅ صار مبنى (مركز توسعة)
        tile.hasBuilding = true;

        // ✅ تحديث اللون مباشرة (يصير أغمق لأن hasBuilding=true)
        tile.ApplyVisual();

        // ✅ نعيد حساب الرينج للفريقين
        if (HexGridManager.I != null)
            HexGridManager.I.RecomputePurchasable();

        Debug.Log($"[{team}] bought {tile.name} for {cost} | Gold A={teamAGold} B={teamBGold}");
    }

    // للتوافق مع شغلك الحالي إذا كنت تناديها
    public void TryBuySelectedTile(int pressedCost)
    {
        if (selectedTile == null) return;

        // نخليها للـTeam.A فقط (اللاعب)
        RequestBuy(Team.A, selectedTile);
    }
}