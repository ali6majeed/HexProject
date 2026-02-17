using UnityEngine;

public class MainBaseHeroSpawner : MonoBehaviour
{
    [Header("Team")]
    public Team ownerTeam = Team.None;

    [Header("Spawn")]
    public GameObject heroPrefab; // ≈–« ›«÷Ì° Ì”ÊÌ Hero fallback (Capsule)
    public Vector3 localSpawnOffset = new Vector3(0f, 0.15f, -0.9f);

    private bool spawned;

    private void Start()
    {
        if (spawned) return;
        spawned = true;

        SpawnHeroOnce();
    }

    private void SpawnHeroOnce()
    {
        GameObject go;

        if (heroPrefab != null)
        {
            go = Instantiate(heroPrefab);
        }
        else
        {
            // fallback „ƒﬁ 
            go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            go.name = "Hero_Fallback";
            // ‰Œ·Ì «·ﬂÊ·Ìœ— „ÊÃÊœ Â‰« ⁄«œÌ („Ê „‘ﬂ·…) ·ﬂ‰ ‰ﬁœ— ‰‘Ì·Â ≈–« Êœﬂ
        }

        go.transform.position = transform.TransformPoint(localSpawnOffset);
        go.transform.rotation = Quaternion.identity;

        //  √ﬂœ ›ÌÂ CombatHealth + HeroController
        var ch = go.GetComponent<CombatHealth>();
        if (ch == null) ch = go.AddComponent<CombatHealth>();
        ch.ownerTeam = ownerTeam;

        var hero = go.GetComponent<HeroController>();
        if (hero == null) hero = go.AddComponent<HeroController>();
        hero.SetTeam(ownerTeam);

        go.name = ownerTeam == Team.A ? "Hero_A" : "Hero_B";
    }
}