using UnityEngine;

[DisallowMultipleComponent]
public class BattleUIAnchor : MonoBehaviour
{
    [Header("Optional explicit anchors")]
    public Transform hpAnchor;
    public Transform popupAnchor;

    [Header("Screen tuning")]
    public Vector2 screenOffset = Vector2.zero;
    [Min(0.5f)] public float hpScale = 1f;
    [Min(0.5f)] public float popupScale = 1f;

    [Header("Optional size overrides (leave -1 for auto)")]
    public float hpWidthOverride = -1f;
    public float hpHeightOverride = -1f;

    public Transform ResolveHpAnchor(bool autoCreateIfMissing = true)
    {
        if (hpAnchor != null) return hpAnchor;

        Transform named = transform.Find("HPAnchor");
        if (named != null)
        {
            hpAnchor = named;
            return hpAnchor;
        }

        if (!autoCreateIfMissing) return transform;
        BattleUIAnchorUtility.CreateOrRefreshDefaultAnchors(this, refreshExisting: false);
        return hpAnchor != null ? hpAnchor : transform;
    }

    public Transform ResolvePopupAnchor(bool autoCreateIfMissing = true)
    {
        if (popupAnchor != null) return popupAnchor;

        Transform named = transform.Find("PopupAnchor");
        if (named != null)
        {
            popupAnchor = named;
            return popupAnchor;
        }

        if (!autoCreateIfMissing) return transform;
        BattleUIAnchorUtility.CreateOrRefreshDefaultAnchors(this, refreshExisting: false);
        return popupAnchor != null ? popupAnchor : transform;
    }

    [ContextMenu("Create / Refresh Default Anchors")]
    public void CreateOrRefreshDefaultAnchors()
    {
        BattleUIAnchorUtility.CreateOrRefreshDefaultAnchors(this, refreshExisting: true);
    }
}

public static class BattleUIAnchorUtility
{
    public static void CreateOrRefreshDefaultAnchors(BattleUIAnchor anchor, bool refreshExisting)
    {
        if (anchor == null) return;

        Transform root = anchor.transform;
        Bounds bounds;
        bool hasBounds = TryGetCombinedBounds(root, out bounds);

        Vector3 hpWorld = hasBounds ? GetDefaultHpWorld(root.gameObject, bounds) : root.position + Vector3.up * 1.4f;
        Vector3 popupWorld = hasBounds ? GetDefaultPopupWorld(root.gameObject, bounds) : root.position + Vector3.up * 1.0f;

        if (anchor.hpAnchor == null)
            anchor.hpAnchor = GetOrCreateChild(root, "HPAnchor");
        if (anchor.popupAnchor == null)
            anchor.popupAnchor = GetOrCreateChild(root, "PopupAnchor");

        if (refreshExisting || anchor.hpAnchor.name == "HPAnchor")
        {
            anchor.hpAnchor.position = hpWorld;
            anchor.hpAnchor.rotation = Quaternion.identity;
        }

        if (refreshExisting || anchor.popupAnchor.name == "PopupAnchor")
        {
            anchor.popupAnchor.position = popupWorld;
            anchor.popupAnchor.rotation = Quaternion.identity;
        }
    }

    public static bool TryGetCombinedBounds(Transform root, out Bounds bounds)
    {
        Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
        bool hasBounds = false;
        bounds = new Bounds(root.position, Vector3.zero);

        for (int i = 0; i < renderers.Length; i++)
        {
            Renderer r = renderers[i];
            if (r == null || !r.enabled) continue;

            if (!hasBounds)
            {
                bounds = r.bounds;
                hasBounds = true;
            }
            else
            {
                bounds.Encapsulate(r.bounds);
            }
        }

        return hasBounds;
    }

    public static Vector3 GetDefaultHpWorld(GameObject go, Bounds bounds)
    {
        Vector3 pos = bounds.center;
        float extra = 0.15f;

        if (go.GetComponent<MainBaseDefense>() != null)
            extra = 0.45f;
        else if (go.GetComponent<BarracksBuilding>() != null)
            extra = 0.28f;
        else if (go.GetComponent<GoldMineBuilding>() != null)
            extra = 0.22f;
        else if (go.GetComponent<HeroController>() != null)
            extra = 0.22f;
        else if (go.GetComponent<UnitController>() != null)
            extra = 0.18f;

        pos.x = bounds.center.x;
        pos.z = bounds.center.z;
        pos.y = bounds.max.y + extra;
        return pos;
    }

    public static Vector3 GetDefaultPopupWorld(GameObject go, Bounds bounds)
    {
        Vector3 pos = bounds.center;
        float extra = 0.08f;

        if (go.GetComponent<MainBaseDefense>() != null)
            extra = 0.25f;
        else if (go.GetComponent<BarracksBuilding>() != null || go.GetComponent<GoldMineBuilding>() != null)
            extra = 0.18f;
        else if (go.GetComponent<HeroController>() != null)
            extra = 0.12f;
        else if (go.GetComponent<UnitController>() != null)
            extra = 0.10f;

        pos.y = bounds.center.y + (bounds.size.y * 0.5f) + extra;
        return pos;
    }

    private static Transform GetOrCreateChild(Transform parent, string childName)
    {
        Transform existing = parent.Find(childName);
        if (existing != null) return existing;

        GameObject go = new GameObject(childName);
        Transform t = go.transform;
        t.SetParent(parent, true);
        t.localRotation = Quaternion.identity;
        t.localScale = Vector3.one;
        return t;
    }
}
