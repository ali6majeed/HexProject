using UnityEngine;

[RequireComponent(typeof(Collider))]
public class TileStepTint : MonoBehaviour
{
    [Header("Tint Colors")]
    public Color teamAColor = new Color(0.1f, 0.6f, 1f, 1f);
    public Color teamBColor = new Color(1f, 0.2f, 0.2f, 1f);
    public Color contestedColor = new Color(1f, 0.85f, 0.2f, 1f);

    [Header("Behavior")]
    [Range(0f, 1f)] public float tintStrength = 0.85f;

    [Tooltip("Renderer to tint (leave empty to auto-find on parent Tile root).")]
    public Renderer targetRenderer;

    [Tooltip("URP Lit uses _BaseColor. If your shader is different, change this.")]
    public string colorProperty = "_BaseColor";

    private MaterialPropertyBlock mpb;

    // Persistent owner state (so color stays)
    public enum Owner { None, TeamA, TeamB, Contested }
    [SerializeField] private Owner currentOwner = Owner.None;

    private void Reset()
    {
        // Ensure trigger collider
        var col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    private void Awake()
    {
        if (targetRenderer == null)
        {
            // Usually StepTrigger is child of Tile root
            // Try parent first
            var parent = transform.parent;
            if (parent != null) targetRenderer = parent.GetComponentInParent<Renderer>();
        }

        mpb = new MaterialPropertyBlock();

        // Apply initial owner tint (if any)
        ApplyTint();
    }

    private void OnTriggerEnter(Collider other)
    {
        // We need to know which team stepped on tile
        // Your units already have CombatHealth with OwnerTeam in inspector
        // So we read it:
        var ch = other.GetComponentInParent<CombatHealth>();
        if (ch == null) return;

        Owner stepOwner = Owner.None;

        if (ch.ownerTeam == Team.A) stepOwner = Owner.TeamA;
        else if (ch.ownerTeam == Team.B) stepOwner = Owner.TeamB;
        else return;

        // If empty -> claim
        if (currentOwner == Owner.None)
        {
            currentOwner = stepOwner;
            ApplyTint();
            return;
        }

        // If same team -> keep
        if ((currentOwner == Owner.TeamA && stepOwner == Owner.TeamA) ||
            (currentOwner == Owner.TeamB && stepOwner == Owner.TeamB))
        {
            return;
        }

        // If other team steps -> flip color „»«‘—… (“Ì ÿ·»ﬂ)
        currentOwner = stepOwner;
        ApplyTint();
    }

    private void ApplyTint()
    {
        if (targetRenderer == null) return;

        // Read current color from shared material (no instancing)
        Color baseColor = Color.white;
        var sharedMat = targetRenderer.sharedMaterial;
        if (sharedMat != null && sharedMat.HasProperty(colorProperty))
            baseColor = sharedMat.GetColor(colorProperty);

        Color tint = Color.clear;
        switch (currentOwner)
        {
            case Owner.TeamA: tint = teamAColor; break;
            case Owner.TeamB: tint = teamBColor; break;
            case Owner.Contested: tint = contestedColor; break;
            default:
                // No owner: reset to base
                mpb.Clear();
                mpb.SetColor(colorProperty, baseColor);
                targetRenderer.SetPropertyBlock(mpb);
                return;
        }

        // Blend base with tint (no new materials)
        Color final = Color.Lerp(baseColor, tint, tintStrength);

        mpb.Clear();
        mpb.SetColor(colorProperty, final);
        targetRenderer.SetPropertyBlock(mpb);
    }
}