using UnityEngine;

public class BattleCameraDrag : MonoBehaviour
{
    [Header("Target / Pivot")]
    public Transform target;
    public float height = 7f;
    public float distance = 7f;
    public float pitch = 45f;

    [Header("Pan (Drag)")]
    public float panSpeed = 0.02f;
    public float mobilePanSpeed = 0.02f;
    public float smooth = 12f;

    [Header("Zoom")]
    public bool enableZoom = true;
    public float zoomSpeed = 6f;
    public float minDistance = 4f;
    public float maxDistance = 14f;

    [Header("Bounds (World)")]
    public bool useBounds = true;
    public Vector2 minXZ = new Vector2(-10f, -10f);
    public Vector2 maxXZ = new Vector2(10f, 10f);

    Vector3 desiredTargetPos;
    Vector3 velocity;
    Vector3 lastMousePos;

    void Start()
    {
        if (target == null)
        {
            Debug.LogWarning("BattleCameraDrag: target is NULL. Assign HexGrid to target.");
            desiredTargetPos = Vector3.zero;
        }
        else
        {
            desiredTargetPos = target.position;
        }

        UpdateCameraImmediate();
    }

    void Update()
    {
        HandlePan();
        HandleZoom();

        if (useBounds)
        {
            desiredTargetPos.x = Mathf.Clamp(desiredTargetPos.x, minXZ.x, maxXZ.x);
            desiredTargetPos.z = Mathf.Clamp(desiredTargetPos.z, minXZ.y, maxXZ.y);
        }

        if (target != null)
            target.position = Vector3.SmoothDamp(target.position, desiredTargetPos, ref velocity, 1f / smooth);

        UpdateCamera();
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

            desiredTargetPos -= right * (delta.x * panSpeed);
            desiredTargetPos -= forward * (delta.y * panSpeed);
        }

        if (Input.touchCount == 1)
        {
            Touch t = Input.GetTouch(0);
            if (t.phase == TouchPhase.Moved)
            {
                Vector2 d = t.deltaPosition;

                Vector3 right = transform.right;
                Vector3 forward = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;

                desiredTargetPos -= right * (d.x * mobilePanSpeed);
                desiredTargetPos -= forward * (d.y * mobilePanSpeed);
            }
        }
    }

    void HandleZoom()
    {
        if (!enableZoom) return;

        float scroll = Input.mouseScrollDelta.y;
        if (Mathf.Abs(scroll) > 0.001f)
        {
            distance -= scroll * zoomSpeed * 0.2f;
            distance = Mathf.Clamp(distance, minDistance, maxDistance);
        }

        if (Input.touchCount == 2)
        {
            Touch t0 = Input.GetTouch(0);
            Touch t1 = Input.GetTouch(1);

            Vector2 p0Prev = t0.position - t0.deltaPosition;
            Vector2 p1Prev = t1.position - t1.deltaPosition;

            float prevMag = (p0Prev - p1Prev).magnitude;
            float currMag = (t0.position - t1.position).magnitude;

            float diff = currMag - prevMag;

            distance -= diff * (zoomSpeed * 0.001f);
            distance = Mathf.Clamp(distance, minDistance, maxDistance);
        }
    }

    void UpdateCamera()
    {
        Vector3 pivot = (target != null) ? target.position : desiredTargetPos;

        Quaternion rot = Quaternion.Euler(pitch, 0f, 0f);
        Vector3 offset = rot * new Vector3(0f, 0f, -distance);

        Vector3 camPos = pivot + Vector3.up * height + offset;

        transform.position = Vector3.Lerp(transform.position, camPos, Time.deltaTime * smooth);
        transform.rotation = Quaternion.Slerp(transform.rotation, rot, Time.deltaTime * smooth);
    }

    void UpdateCameraImmediate()
    {
        Vector3 pivot = (target != null) ? target.position : desiredTargetPos;

        Quaternion rot = Quaternion.Euler(pitch, 0f, 0f);
        Vector3 offset = rot * new Vector3(0f, 0f, -distance);

        transform.position = pivot + Vector3.up * height + offset;
        transform.rotation = rot;
    }

    // ✅ فلترة: تجاهل أي Renderer على Layer 2 (Ignore Raycast) مثل مباني الـTile
    public void SetBoundsFromChildren()
    {
        if (target == null) return;

        Renderer[] rs = target.GetComponentsInChildren<Renderer>(true);

        bool found = false;
        Bounds b = new Bounds(Vector3.zero, Vector3.zero);

        for (int i = 0; i < rs.Length; i++)
        {
            if (rs[i] == null) continue;

            // تجاهل المباني (Layer 2)
            if (rs[i].gameObject.layer == 2) continue;

            if (!found)
            {
                b = rs[i].bounds;
                found = true;
            }
            else
            {
                b.Encapsulate(rs[i].bounds);
            }
        }

        if (!found) return;

        minXZ = new Vector2(b.min.x, b.min.z);
        maxXZ = new Vector2(b.max.x, b.max.z);
    }
}