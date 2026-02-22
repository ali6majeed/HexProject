using UnityEngine;

[DefaultExecutionOrder(1000)]
public class BattleCameraDrag : MonoBehaviour
{
    [Header("Pivot")]
    public Transform pivot;                 // CameraPivot
    public Transform startPivotLocal;       // StartPivot_A (مكان بداية اللاعب)
    public bool snapPivotOnStart = true;

    [Header("Lock Start (prevents any early overrides)")]
    public bool lockStartForSeconds = true;
    public float lockSeconds = 0.5f;

    [Header("Pan (Drag)")]
    public float panSpeed = 0.02f;
    public float mobilePanSpeed = 0.02f;
    public float smooth = 12f;

    [Header("Zoom")]
    public bool enableZoom = true;
    public float zoomSpeed = 6f;
    public float minDistance = 6f;
    public float maxDistance = 30f;

    [Header("Bounds (World)")]
    public bool useBounds = true;
    public Vector2 minXZ = new Vector2(-10f, -10f);
    public Vector2 maxXZ = new Vector2(10f, 10f);

    [Header("Look At Pivot")]
    public bool lookAtPivot = true;

    Vector3 desiredPivotPos;
    Vector3 pivotVel;
    Vector3 lastMousePos;

    // ✅ هذا هو السر: نخزن أوفست الكاميرا من الـ Pivot (يعني نفس “زومك” اللي ضبطته يدويًا)
    Vector3 offset;
    float lockTimer;

    void Start()
    {
        if (pivot == null)
        {
            Debug.LogWarning("BattleCameraDrag: pivot is NULL. Assign CameraPivot.");
            return;
        }

        if (snapPivotOnStart && startPivotLocal != null)
            pivot.position = startPivotLocal.position;

        desiredPivotPos = pivot.position;

        // خذ نفس الوضع الحالي للكاميرا كـ offset (بدون أي حسابات ثانية)
        offset = transform.position - pivot.position;
        ClampOffset();

        lockTimer = lockStartForSeconds ? lockSeconds : 0f;

        if (lookAtPivot)
            transform.rotation = Quaternion.LookRotation(pivot.position - transform.position, Vector3.up);
    }

    void LateUpdate()
    {
        if (pivot == null) return;

        if (lockTimer > 0f)
        {
            lockTimer -= Time.deltaTime;
            desiredPivotPos = pivot.position; // قفل البداية
        }
        else
        {
            HandlePan();
            HandleZoom();
        }

        if (useBounds)
        {
            desiredPivotPos.x = Mathf.Clamp(desiredPivotPos.x, minXZ.x, maxXZ.x);
            desiredPivotPos.z = Mathf.Clamp(desiredPivotPos.z, minXZ.y, maxXZ.y);
        }

        pivot.position = Vector3.SmoothDamp(pivot.position, desiredPivotPos, ref pivotVel, 1f / smooth);

        Vector3 desiredCamPos = pivot.position + offset;
        transform.position = Vector3.Lerp(transform.position, desiredCamPos, Time.deltaTime * smooth);

        if (lookAtPivot)
        {
            Quaternion desiredRot = Quaternion.LookRotation(pivot.position - transform.position, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, Time.deltaTime * smooth);
        }
    }

    void HandlePan()
    {
        if (Input.GetMouseButtonDown(1) || Input.GetMouseButtonDown(2))
            lastMousePos = Input.mousePosition;

        if (Input.GetMouseButton(1) || Input.GetMouseButton(2))
        {
            Vector3 delta = Input.mousePosition - lastMousePos;
            lastMousePos = Input.mousePosition;

            Vector3 right = transform.right;
            Vector3 forward = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;

            desiredPivotPos -= right * (delta.x * panSpeed);
            desiredPivotPos -= forward * (delta.y * panSpeed);
        }

        if (Input.touchCount == 1)
        {
            Touch t = Input.GetTouch(0);
            if (t.phase == TouchPhase.Moved)
            {
                Vector2 d = t.deltaPosition;

                Vector3 right = transform.right;
                Vector3 forward = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;

                desiredPivotPos -= right * (d.x * mobilePanSpeed);
                desiredPivotPos -= forward * (d.y * mobilePanSpeed);
            }
        }
    }

    void HandleZoom()
    {
        if (!enableZoom) return;

        float scroll = Input.mouseScrollDelta.y;
        if (Mathf.Abs(scroll) > 0.001f)
        {
            float dist = offset.magnitude;
            dist -= scroll * zoomSpeed * 0.2f;
            dist = Mathf.Clamp(dist, minDistance, maxDistance);
            offset = offset.normalized * dist;
        }
    }

    void ClampOffset()
    {
        float dist = offset.magnitude;
        dist = Mathf.Clamp(dist, minDistance, maxDistance);
        offset = offset.normalized * dist;
    }
}