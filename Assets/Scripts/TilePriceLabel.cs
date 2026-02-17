using TMPro;
using UnityEngine;

public class TilePriceLabel : MonoBehaviour
{
    [Header("References")]
    public TMP_Text priceText;

    [Header("Follow")]
    public Transform tileRoot;              // البلاطة اللي نلحقها
    public float heightWorld = 0.05f;       // ✅ ارتفاع مناسب فوق البلاطة (جرّب 0.03 - 0.07)

    [Header("Billboard")]
    public bool faceCamera = true;          // يواجه الكاميرا
    public bool keepUpright = true;         // يمنع الميلان لفوق/تحت

    private Camera cam;

    private void Awake()
    {
        CacheRefs();
    }

    private void OnEnable()
    {
        CacheRefs();
    }

    private void CacheRefs()
    {
        if (cam == null) cam = Camera.main;

        if (priceText == null)
            priceText = GetComponentInChildren<TMP_Text>(true);

        // لقّط البلاطة تلقائيًا
        if (tileRoot == null)
        {
            Tile t = GetComponentInParent<Tile>();
            if (t != null) tileRoot = t.transform;
            else if (transform.parent != null) tileRoot = transform.parent;
        }
    }

    private void LateUpdate()
    {
        if (tileRoot == null)
        {
            CacheRefs();
            if (tileRoot == null) return;
        }

        // فوق البلاطة
        transform.position = tileRoot.position + Vector3.up * heightWorld;

        if (!faceCamera) return;

        if (cam == null) cam = Camera.main;
        if (cam == null) return;

        if (keepUpright)
        {
            // يواجه الكاميرا لكن بدون ميلان (Y فقط)
            Vector3 dir = cam.transform.position - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.0001f)
                transform.rotation = Quaternion.LookRotation(-dir, Vector3.up);
        }
        else
        {
            // يواجه الكاميرا بالكامل
            transform.forward = cam.transform.forward;
        }
    }

    public void SetPrice(int value)
    {
        if (priceText != null)
            priceText.text = value.ToString();
    }
}