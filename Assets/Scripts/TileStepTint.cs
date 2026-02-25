using UnityEngine;
using TMPro;

[DisallowMultipleComponent]
public class TileStepTint : MonoBehaviour
{
    [Header("Target")]
    [Tooltip("Drag the GrassTile_Model MeshRenderer here (recommended). If empty, we'll auto-find a valid mesh renderer.")]
    public Renderer targetRenderer;

    [Header("Tint Colors")]
    public Color teamAColor = new Color(0.20f, 0.55f, 1.00f, 1f);
    public Color teamBColor = new Color(1.00f, 0.25f, 0.25f, 1f);

    [Header("Behavior")]
    [Range(0f, 1f)] public float tintStrength = 0.85f;

    [Header("Runtime (Debug)")]
    public Team lockedTeam = Team.None; // ¬Œ— ›—Ìﬁ Êÿ√ «·»·«ÿ… (Ì»ﬁÏ)

    private Tile tile;
    private MaterialPropertyBlock mpb;

    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorId = Shader.PropertyToID("_Color");

    private void Awake()
    {
        tile = GetComponentInParent<Tile>();
        mpb = new MaterialPropertyBlock();

        // Ensure trigger
        var col = GetComponent<Collider>();
        if (col != null) col.isTrigger = true;

        // Auto-find a good renderer if not assigned
        if (targetRenderer == null && tile != null)
            targetRenderer = FindBestMeshRenderer(tile.transform);
    }

    private void OnEnable()
    {
        // ·Ê ﬂ«‰ ›ÌÂ ·Ê‰ „Õ›ÊŸ° —Ã¯⁄Â
        if (lockedTeam != Team.None)
            ApplyTintForTeam(lockedTeam);
    }

    private Renderer FindBestMeshRenderer(Transform root)
    {
        var rs = root.GetComponentsInChildren<Renderer>(true);

        foreach (var r in rs)
        {
            if (r == null) continue;
            if (r.GetComponent<TMP_Text>() != null) continue; // skip price text

            var mf = r.GetComponent<MeshFilter>();
            if (mf != null && mf.sharedMesh != null) return r;
        }

        foreach (var r in rs)
        {
            if (r != null && r.GetComponent<TMP_Text>() == null) return r;
        }

        return null;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (targetRenderer == null) return;

        Team team = GetTeamFrom(other);
        if (team == Team.None) return;

        // À»  «··Ê‰° Ê·« Ì €Ì— ≈·« ≈–« ›—Ìﬁ À«‰Ì œŒ·
        if (team != lockedTeam)
        {
            lockedTeam = team;
            ApplyTintForTeam(lockedTeam);
        }
    }

    // „Â„: „« ‰”ÊÌ ‘Ì¡ ⁄‰œ «·Œ—ÊÃ («··Ê‰ Ì»ﬁÏ)
    private void OnTriggerExit(Collider other) { }

    private Team GetTeamFrom(Collider other)
    {
        var ch = other.GetComponentInParent<CombatHealth>();
        if (ch != null) return ch.ownerTeam;
        return Team.None;
    }

    private void ApplyTintForTeam(Team team)
    {
        if (targetRenderer == null) return;

        Color target = (team == Team.A) ? teamAColor : teamBColor;
        Color mixed = Color.Lerp(Color.white, target, tintStrength);

        targetRenderer.GetPropertyBlock(mpb);
        mpb.SetColor(BaseColorId, mixed);
        mpb.SetColor(ColorId, mixed);
        targetRenderer.SetPropertyBlock(mpb);
    }

    // ·Ê «Õ Ã Â ·«Õﬁ« („À·« “— Reset)
    public void ClearTint()
    {
        lockedTeam = Team.None;
        mpb.Clear();
        if (targetRenderer != null)
            targetRenderer.SetPropertyBlock(mpb);
    }
}