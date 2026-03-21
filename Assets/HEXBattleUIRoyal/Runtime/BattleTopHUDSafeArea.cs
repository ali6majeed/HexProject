using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
public class BattleTopHUDSafeArea : MonoBehaviour
{
    private RectTransform rect;
    private Rect lastSafeArea;
    private Vector2Int lastScreen;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        Apply();
    }

    private void OnEnable()
    {
        Apply();
    }

    private void Update()
    {
        if (rect == null) rect = GetComponent<RectTransform>();
        if (Screen.safeArea != lastSafeArea || lastScreen.x != Screen.width || lastScreen.y != Screen.height)
            Apply();
    }

    private void Apply()
    {
        if (rect == null) return;

        Rect safe = Screen.safeArea;
        Vector2 min = safe.position;
        Vector2 max = safe.position + safe.size;

        if (Screen.width > 0 && Screen.height > 0)
        {
            min.x /= Screen.width;
            min.y /= Screen.height;
            max.x /= Screen.width;
            max.y /= Screen.height;
        }
        else
        {
            min = Vector2.zero;
            max = Vector2.one;
        }

        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        lastSafeArea = safe;
        lastScreen = new Vector2Int(Screen.width, Screen.height);
    }
}
