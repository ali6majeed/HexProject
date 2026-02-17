using UnityEngine;

public enum Team { None, A, B }

public enum TileType
{
    Random25,
    Guaranteed50,
    Guaranteed100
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

        // لا نعتمد على prefab settings هنا، لأن الـGenerator هو اللي يقرر
        // if (hasBuilding) SpawnBuilding(isMainBase);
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

    public void SpawnBuilding(bool mainBase)
    {
        Debug.Log($"SpawnBuilding CALLED on tile ({X},{Y}) mainBase={mainBase} owner={owner}", this);

        // إذا فيه مبنى قديم نحذفه ونعيد
        if (buildingInstance != null)
        {
            Destroy(buildingInstance);
            buildingInstance = null;
        }

        hasBuilding = true;
        isMainBase = mainBase;

        // ✅ احسب سطح البلاطة الحقيقي من الـRenderer (عشان ما يدفن المبنى)
        float topY = 0.0f;
        if (tileRenderer != null)
        {
            float worldTop = tileRenderer.bounds.max.y;
            float localTop = transform.InverseTransformPoint(new Vector3(0f, worldTop, 0f)).y;
            topY = localTop;
        }

        // ✅ مسافة إضافية فوق السطح (حسب نوع المبنى)
        float extra = mainBase ? 0.35f : 0.25f;

        if (mainBase)
        {
            buildingInstance = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            buildingInstance.transform.SetParent(transform, false);
            buildingInstance.transform.localPosition = new Vector3(0f, topY + extra, 0f);
            buildingInstance.transform.localScale = new Vector3(0.75f, 0.55f, 0.75f);
        }
        else
        {
            buildingInstance = GameObject.CreatePrimitive(PrimitiveType.Cube);
            buildingInstance.transform.SetParent(transform, false);
            buildingInstance.transform.localPosition = new Vector3(0f, topY + extra, 0f);
            buildingInstance.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
        }

        buildingInstance.name = mainBase ? "MainBase" : "Building";

        // ✅ لا نغير Layer (عشان الكاميرا تشوفه أكيد)
        buildingInstance.layer = gameObject.layer;

        // ✅ نخليه ما يلقط الضغط: نشيل Collider
        var col = buildingInstance.GetComponent<Collider>();
        if (col != null) Destroy(col);

        // لون حسب الفريق
        var r = buildingInstance.GetComponent<Renderer>();
        if (r != null)
        {
            if (owner == Team.A) r.material.color = new Color(0.3f, 0.6f, 1f);
            else if (owner == Team.B) r.material.color = new Color(1f, 0.35f, 0.35f);
            else r.material.color = Color.white;
        }

        ApplyVisual();
    }
}