using UnityEngine;

public class BorderForestSpawner : MonoBehaviour
{
    [Header("References")]
    public Transform mapCenter;
    public Transform topBorder;
    public Transform bottomBorder;
    public Transform leftBorder;
    public Transform rightBorder;

    [Header("Prefab")]
    public GameObject treePrefab;

    [Header("Placement")]
    [Min(0.1f)] public float spacing = 5.0f;
    [Min(0f)] public float sideJitter = 0.15f;
    [Min(0f)] public float alongJitter = 0.10f;
    public float inwardOffset = 0.7f;

    [Header("Rotation")]
    public bool randomYaw = false;                 // Îáå OFF áÃäß ÈÊÚÏá íÏæí
    public Vector2 randomYawRange = new Vector2(0, 0);

    [Header("Random Scale")]
    public Vector2 randomScaleRange = new Vector2(0.8f, 1.0f);
    public int seed = 12345;

    [Header("Ground")]
    public bool snapToGround = true;
    public LayerMask groundMask = ~0;
    public float rayStartHeight = 10f;
    public float rayDistance = 50f;

    [Header("Run")]
    public bool runOnStart = false;
    public bool clearPrevious = true;

    private void Start()
    {
        if (runOnStart) Generate();
    }

    [ContextMenu("Generate Border Forest")]
    public void Generate()
    {
        if (treePrefab == null)
        {
            Debug.LogWarning("[BorderForestSpawner] treePrefab not assigned.");
            return;
        }

        Random.InitState(seed);

        if (topBorder != null) GenerateOnEdge_AutoAxis(topBorder);
        if (bottomBorder != null) GenerateOnEdge_AutoAxis(bottomBorder);
        if (leftBorder != null) GenerateOnEdge_AutoAxis(leftBorder);
        if (rightBorder != null) GenerateOnEdge_AutoAxis(rightBorder);
    }

    [ContextMenu("Clear Generated Forest")]
    public void ClearGenerated()
    {
        if (topBorder != null) ClearOnEdge(topBorder);
        if (bottomBorder != null) ClearOnEdge(bottomBorder);
        if (leftBorder != null) ClearOnEdge(leftBorder);
        if (rightBorder != null) ClearOnEdge(rightBorder);
    }

    private void GenerateOnEdge_AutoAxis(Transform edge)
    {
        if (clearPrevious) ClearOnEdge(edge);

        if (!TryGetBounds(edge, out Bounds b))
        {
            Debug.LogWarning($"[BorderForestSpawner] Can't get bounds for {edge.name} (need Collider/Renderer).");
            return;
        }

        // Auto choose longest axis on XZ
        bool useX = b.size.x >= b.size.z;
        Vector3 dirAxis = useX ? Vector3.right : Vector3.forward;
        float length = useX ? b.size.x : b.size.z;

        if (length <= 0.01f) return;

        int count = Mathf.Max(1, Mathf.FloorToInt(length / spacing) + 1);

        Vector3 center = b.center;
        Vector3 start = center - dirAxis * (length * 0.5f);
        Vector3 end = center + dirAxis * (length * 0.5f);

        // inward direction (toward mapCenter)
        Vector3 inwardDir = Vector3.zero;
        if (mapCenter != null)
        {
            Vector3 c2 = new Vector3(center.x, 0f, center.z);
            Vector3 m2 = new Vector3(mapCenter.position.x, 0f, mapCenter.position.z);
            Vector3 d = (m2 - c2);
            if (d.sqrMagnitude > 0.0001f) inwardDir = d.normalized;
        }

        Transform container = GetOrCreateContainer(edge);

        for (int i = 0; i < count; i++)
        {
            float t = (count == 1) ? 0.5f : (i / (float)(count - 1));
            Vector3 pos = Vector3.Lerp(start, end, t);

            // jitter
            float jSide = Random.Range(-sideJitter, sideJitter);
            float jAlong = Random.Range(-alongJitter, alongJitter);

            pos += dirAxis * jAlong;
            // side offset perpendicular to dirAxis on XZ
            Vector3 sideDir = useX ? Vector3.forward : Vector3.right;
            pos += sideDir * jSide;

            // inward offset
            if (inwardDir != Vector3.zero && Mathf.Abs(inwardOffset) > 0.0001f)
                pos += inwardDir * inwardOffset;

            if (snapToGround)
                pos = Snap(pos);

            Quaternion rot = Quaternion.identity;
            if (randomYaw)
            {
                float yaw = Random.Range(randomYawRange.x, randomYawRange.y);
                rot = Quaternion.Euler(0f, yaw, 0f);
            }

            GameObject go = Instantiate(treePrefab, pos, rot, container);

            float s = Random.Range(randomScaleRange.x, randomScaleRange.y);
            go.transform.localScale = go.transform.localScale * s;

            if (go.GetComponent<BorderForestGenerated>() == null)
                go.AddComponent<BorderForestGenerated>();
        }
    }

    private Transform GetOrCreateContainer(Transform edge)
    {
        const string containerName = "_GeneratedForest";
        Transform t = edge.Find(containerName);
        if (t != null) return t;

        GameObject go = new GameObject(containerName);
        go.transform.SetParent(edge, false);
        go.transform.localPosition = Vector3.zero;
        go.transform.localRotation = Quaternion.identity;
        go.transform.localScale = Vector3.one;
        return go.transform;
    }

    private void ClearOnEdge(Transform edge)
    {
        Transform container = edge.Find("_GeneratedForest");
        if (container == null) return;

        for (int i = container.childCount - 1; i >= 0; i--)
            DestroyImmediate(container.GetChild(i).gameObject);
    }

    private bool TryGetBounds(Transform t, out Bounds b)
    {
        Collider col = t.GetComponent<Collider>();
        if (col != null) { b = col.bounds; return true; }

        Renderer r = t.GetComponent<Renderer>();
        if (r != null) { b = r.bounds; return true; }

        b = new Bounds(t.position, Vector3.one);
        return false;
    }

    private Vector3 Snap(Vector3 pos)
    {
        Vector3 origin = pos + Vector3.up * rayStartHeight;
        if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, rayDistance, groundMask, QueryTriggerInteraction.Ignore))
            pos.y = hit.point.y;
        return pos;
    }
}

public class BorderForestGenerated : MonoBehaviour { }