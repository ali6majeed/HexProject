using UnityEngine;

public enum Team { None, A, B }

public enum TileType
{
    Random25,
    Guaranteed50,
    Guaranteed100,
    Guaranteed250
}

public class Tile : MonoBehaviour
{
    [Header("Grid Coords")]
    public int X;
    public int Y;

    [Header("Ownership")]
    public Team owner = Team.None;

    [Header("Building")]
    public bool hasBuilding = false;
    public bool isMainBase = false;

    [Header("Purchase")]
    public Team purchasableFor = Team.None;
    public bool purchasable = false;

    [Header("Visual")]
    public Renderer tileRenderer;

    [Header("Tile Price/Type")]
    public TileType tileType = TileType.Random25;

    [Header("Price Label")]
    public TilePriceLabel priceLabel;

    [Header("Spawn Tweaks")]
    public float mainBaseExtraHeight = 0.15f;
    public float buildingExtraHeight = 0.12f;

    private GameObject buildingInstance;

    private void Awake()
    {
        if (tileRenderer == null)
            tileRenderer = GetComponentInChildren<Renderer>(true);

        if (priceLabel == null)
            priceLabel = GetComponentInChildren<TilePriceLabel>(true);

        if (priceLabel != null)
            priceLabel.tileRoot = transform;

        ApplyVisual();
        RefreshPriceLabel();

        purchasableFor = Team.None;
        purchasable = false;
        ShowPrice(false);
    }

    public void SetCoords(int x, int y)
    {
        X = x;
        Y = y;
    }

    public bool IsPurchasableFor(Team t) => purchasableFor == t;

    public void SetOwner(Team newOwner)
    {
        owner = newOwner;
        ApplyVisual();
    }

    public void ApplyVisual()
    {
        if (tileRenderer == null) return;

        Color baseColor;
        if (owner == Team.None) baseColor = Color.gray;
        else if (owner == Team.A) baseColor = Color.blue;
        else baseColor = Color.red;

        if (hasBuilding)
            baseColor *= 0.65f;

        tileRenderer.material.color = baseColor;
    }

    public int GetPrice()
    {
        switch (tileType)
        {
            case TileType.Random25: return 25;
            case TileType.Guaranteed50: return 50;
            case TileType.Guaranteed100: return 100;
            case TileType.Guaranteed250: return 250;
            default: return 25;
        }
    }

    public void RefreshPriceLabel()
    {
        if (priceLabel == null)
            priceLabel = GetComponentInChildren<TilePriceLabel>(true);

        if (priceLabel != null)
        {
            priceLabel.tileRoot = transform;
            priceLabel.SetPrice(GetPrice());
        }
    }

    public void ShowPrice(bool show)
    {
        if (priceLabel != null)
            priceLabel.gameObject.SetActive(show);
    }

    /// <summary>
    /// Spawns main base or building based on tile price.
    /// Prices:
    /// 25  -> Gold Mine
    /// 50  -> Common card barracks (from deck)
    /// 100 -> Rare card barracks (from deck)
    /// 250 -> Epic card barracks (from deck)
    /// </summary>
    public void SpawnBuilding(bool mainBase)
    {
        Debug.Log($"SpawnBuilding CALLED on tile ({X},{Y}) mainBase={mainBase} owner={owner}", this);

        if (buildingInstance != null)
        {
            Destroy(buildingInstance);
            buildingInstance = null;
        }

        hasBuilding = true;
        isMainBase = mainBase;

        // Find tile top surface height
        float topY = 0.0f;
        if (tileRenderer != null)
        {
            float worldTop = tileRenderer.bounds.max.y;
            Vector3 worldPointOnTop = new Vector3(transform.position.x, worldTop, transform.position.z);
            float localTop = transform.InverseTransformPoint(worldPointOnTop).y;
            topY = localTop;
        }

        GameObject prefab = null;
        var lib = BuildingVisualLibrary.Instance;

        int price = GetPrice();

        // --- MAIN BASE ---
        if (mainBase)
        {
            if (lib != null) prefab = lib.GetMainBase(owner);
        }
        else
        {
            // --- 25 => Gold Mine ---
            if (price == 25)
            {
                if (lib != null) prefab = lib.GetGoldMine(owner);
            }
            // --- 50/100/250 => Barracks from Deck Card ---
            else if (price == 50 || price == 100 || price == 250)
            {
                UnitCard card = null;
                if (BattleLoadoutRuntime.I != null)
                    card = BattleLoadoutRuntime.I.GetCardByPrice(price);

                // إذا ما فيه كرت مختار، نسوي fallback لثكنة عادية (عشان ما يوقف اللعب)
                if (card != null && card.barracksPrefab != null)
                {
                    prefab = card.barracksPrefab;
                }
                else
                {
                    // fallback: common barracks (قديمة) لو موجودة
                    if (lib != null) prefab = lib.GetRandomCommonBarracks50(owner);
                }
            }
            else
            {
                // أي أسعار ثانية
                if (lib != null) prefab = lib.GetNormalBuilding(owner);
            }
        }

        // Instantiate
        if (prefab == null)
        {
            buildingInstance = GameObject.CreatePrimitive(mainBase ? PrimitiveType.Cylinder : PrimitiveType.Cube);
            buildingInstance.name = mainBase ? "MainBase_Fallback" : "Building_Fallback";
        }
        else
        {
            buildingInstance = Instantiate(prefab);
            buildingInstance.name = mainBase ? "MainBase" : prefab.name;
        }

        buildingInstance.transform.SetParent(transform, false);
        buildingInstance.layer = gameObject.layer;

        float extra = mainBase ? mainBaseExtraHeight : buildingExtraHeight;
        buildingInstance.transform.localPosition = new Vector3(0f, topY + extra, 0f);

        if (mainBase)
        {
            buildingInstance.name = (owner == Team.A) ? "MainBase_A" : "MainBase_B";
        }

        // Remove colliders from visuals (عشان ما تخرب الضغط على البلاطات)
        RemoveAllColliders(buildingInstance);

        // Add/ensure components
        if (mainBase)
        {
            EnsureMainBaseComponents(buildingInstance);
        }
        else
        {
            if (price == 25)
            {
                EnsureGoldMineComponents(buildingInstance);
            }
            else if (price == 50 || price == 100 || price == 250)
            {
                EnsureBarracksComponentsFromDeck(buildingInstance, price);
            }
            else
            {
                EnsureGenericBuildingHealth(buildingInstance);
            }
        }

        ApplyVisual();
    }

    private void EnsureMainBaseComponents(GameObject go)
    {
        var ch = go.GetComponent<CombatHealth>();
        if (ch == null) ch = go.AddComponent<CombatHealth>();
        ch.ownerTeam = owner;

        var mb = go.GetComponent<MainBaseDefense>();
        if (mb == null) mb = go.AddComponent<MainBaseDefense>();
        mb.ownerTeam = owner;

        var sp = go.GetComponent<MainBaseHeroSpawner>();
        if (sp == null) sp = go.AddComponent<MainBaseHeroSpawner>();
        sp.ownerTeam = owner;
    }

    private void EnsureGoldMineComponents(GameObject go)
    {
        var ch = go.GetComponent<CombatHealth>();
        if (ch == null) ch = go.AddComponent<CombatHealth>();
        ch.ownerTeam = owner;
        ch.maxHP = 90;
        ch.defense = 1;
        ch.ResetHP();

        var mine = go.GetComponent<GoldMineBuilding>();
        if (mine == null) mine = go.AddComponent<GoldMineBuilding>();

        if (mine.incomePerSecond <= 0)
            mine.incomePerSecond = 1;

        mine.Init(owner);
    }

    private void EnsureBarracksComponentsFromDeck(GameObject go, int price)
    {
        // Health (optional)
        var ch = go.GetComponent<CombatHealth>();
        if (ch == null) ch = go.AddComponent<CombatHealth>();
        ch.ownerTeam = owner;

        // Get chosen card from deck
        UnitCard card = null;
        if (BattleLoadoutRuntime.I != null)
            card = BattleLoadoutRuntime.I.GetCardByPrice(price);

        // Ensure barracks script + init
        var b = go.GetComponent<BarracksBuilding>();
        if (b == null) b = go.AddComponent<BarracksBuilding>();

        b.Init(owner, card);
    }

    private void EnsureGenericBuildingHealth(GameObject go)
    {
        var ch = go.GetComponent<CombatHealth>();
        if (ch == null) ch = go.AddComponent<CombatHealth>();
        ch.ownerTeam = owner;
        ch.maxHP = 120;
        ch.defense = 2;
        ch.ResetHP();
    }

    private void RemoveAllColliders(GameObject root)
    {
        var cols = root.GetComponentsInChildren<Collider>(true);
        for (int i = 0; i < cols.Length; i++)
            Destroy(cols[i]);
    }
}