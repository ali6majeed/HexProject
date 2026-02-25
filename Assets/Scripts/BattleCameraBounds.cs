using System.Collections;
using UnityEngine;

public class BattleCameraBounds : MonoBehaviour
{
    [Header("What to clamp")]
    [Tooltip("Put your camera pivot/rig here (the object BattleCameraDrag moves). If empty, we'll clamp this transform.")]
    public Transform pivot;

    [Header("Padding inside the map bounds")]
    public float paddingX = 0.3f;
    public float paddingZ = 0.3f;

    [Header("Auto Recalc")]
    [Tooltip("How long to wait for tiles to spawn (seconds).")]
    public float waitForTilesSeconds = 2f;

    private bool hasBounds;
    private float minX, maxX, minZ, maxZ;

    private void Reset()
    {
        pivot = transform;
    }

    private void OnEnable()
    {
        if (pivot == null) pivot = transform;
        StartCoroutine(CoRecalculateWhenReady());
    }

    [ContextMenu("Recalculate Bounds")]
    public void RecalculateBounds()
    {
        hasBounds = false;

#if UNITY_2022_2_OR_NEWER
        var tiles = Object.FindObjectsByType<Tile>(FindObjectsSortMode.None);
#else
        var tiles = FindObjectsOfType<Tile>();
#endif
        if (tiles == null || tiles.Length == 0) return;

        minX = maxX = tiles[0].transform.position.x;
        minZ = maxZ = tiles[0].transform.position.z;

        for (int i = 1; i < tiles.Length; i++)
        {
            var p = tiles[i].transform.position;
            if (p.x < minX) minX = p.x;
            if (p.x > maxX) maxX = p.x;
            if (p.z < minZ) minZ = p.z;
            if (p.z > maxZ) maxZ = p.z;
        }

        hasBounds = true;
    }

    private IEnumerator CoRecalculateWhenReady()
    {
        // Wait until the grid finishes spawning
        float t = 0f;
        while (t < waitForTilesSeconds)
        {
#if UNITY_2022_2_OR_NEWER
            var tiles = Object.FindObjectsByType<Tile>(FindObjectsSortMode.None);
#else
            var tiles = FindObjectsOfType<Tile>();
#endif
            if (tiles != null && tiles.Length > 0)
            {
                RecalculateBounds();
                yield break;
            }

            t += Time.unscaledDeltaTime;
            yield return null;
        }

        // If no tiles found, just don't clamp (so we never "break" movement)
        hasBounds = false;
    }

    private void LateUpdate()
    {
        if (!hasBounds || pivot == null) return;

        // Safety: don't allow padding to exceed half the map size (which would lock the camera)
        float halfX = Mathf.Abs(maxX - minX) * 0.5f;
        float halfZ = Mathf.Abs(maxZ - minZ) * 0.5f;

        float px = Mathf.Clamp(paddingX, 0f, Mathf.Max(0f, halfX - 0.01f));
        float pz = Mathf.Clamp(paddingZ, 0f, Mathf.Max(0f, halfZ - 0.01f));

        float clampMinX = minX + px;
        float clampMaxX = maxX - px;
        float clampMinZ = minZ + pz;
        float clampMaxZ = maxZ - pz;

        Vector3 pos = pivot.position;
        pos.x = Mathf.Clamp(pos.x, clampMinX, clampMaxX);
        pos.z = Mathf.Clamp(pos.z, clampMinZ, clampMaxZ);
        pivot.position = pos;
    }
}