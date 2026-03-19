using UnityEngine;

public class MainBaseHeroSpawner : MonoBehaviour
{
    [Header("Team")]
    public Team ownerTeam = Team.None;

    [Header("Spawn")]
    public Transform spawnPoint;
    public GameObject fallbackHeroPrefab;
    public Vector3 localSpawnOffset = new Vector3(0f, 0.15f, -0.9f);

    [Header("Runtime")]
    [SerializeField] private bool deployedOnce;
    [SerializeField] private HeroController currentHero;

    public bool HasDeployedOnce => deployedOnce;
    public bool HasLivingHero => currentHero != null && currentHero.IsAlive;
    public HeroController CurrentHero => currentHero;

    public bool CanDeploy(HeroCard heroCard)
    {
        if (heroCard == null) return false;
        if (ownerTeam == Team.None) return false;
        if (deployedOnce) return false;
        if (HasLivingHero) return false;
        return true;
    }

    public HeroController Deploy(HeroCard heroCard)
    {
        if (!CanDeploy(heroCard)) return null;

        GameObject prefab = heroCard.heroPrefab != null ? heroCard.heroPrefab : fallbackHeroPrefab;
        GameObject go;

        if (prefab != null)
        {
            go = Instantiate(prefab, GetSpawnPosition(), GetSpawnRotation());
        }
        else
        {
            go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            go.transform.position = GetSpawnPosition();
            go.transform.rotation = GetSpawnRotation();
            go.name = "Hero_Fallback";
        }

        CombatHealth ch = go.GetComponent<CombatHealth>();
        if (ch == null) ch = go.AddComponent<CombatHealth>();
        ch.ownerTeam = ownerTeam;

        HeroController hero = go.GetComponent<HeroController>();
        if (hero == null) hero = go.AddComponent<HeroController>();
        hero.Initialize(heroCard, ownerTeam);

        currentHero = hero;
        deployedOnce = true;

        go.name = ownerTeam == Team.A ? $"Hero_A_{heroCard.displayName}" : $"Hero_B_{heroCard.displayName}";
        return hero;
    }

    private Vector3 GetSpawnPosition()
    {
        if (spawnPoint != null) return spawnPoint.position;
        return transform.TransformPoint(localSpawnOffset);
    }

    private Quaternion GetSpawnRotation()
    {
        if (spawnPoint != null) return spawnPoint.rotation;
        return transform.rotation;
    }

    [ContextMenu("Reset Hero Deployment Debug")]
    public void ResetDeploymentDebug()
    {
        deployedOnce = false;
        currentHero = null;
    }
}
