using UnityEngine;

[RequireComponent(typeof(Collider))]
public class TileStepTint : MonoBehaviour
{
    private Tile tile;

    private void Reset()
    {
        var col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    private void Awake()
    {
        tile = GetComponentInParent<Tile>();

        var col = GetComponent<Collider>();
        if (col != null)
            col.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (tile == null) return;

        // ·« ‰€Ì¯— „·ﬂÌ… «· «Ì·«  «··Ì ⁄·ÌÂ« „»«‰Ì
        if (tile.hasBuilding) return;

        var ch = other.GetComponentInParent<CombatHealth>();
        if (ch == null) return;

        Team stepTeam = Team.None;

        if (ch.ownerTeam == Team.A) stepTeam = Team.A;
        else if (ch.ownerTeam == Team.B) stepTeam = Team.B;
        else return;

        // ≈–« «· «Ì· √’·« ·‰›” «·›—Ìﬁ° ·«  ”ÊÌ ‘Ì¡
        if (tile.owner == stepTeam)
            return;

        // ﬁ·» «·„·ﬂÌ… „»«‘—…
        tile.SetOwner(stepTeam);

        // ≈⁄«œ… Õ”«» «· «Ì·«  «·ﬁ«»·… ··‘—«¡
        if (HexGridManager.I != null)
            HexGridManager.I.RecomputePurchasable();
    }
}