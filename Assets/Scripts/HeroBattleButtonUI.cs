using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HeroBattleButtonUI : MonoBehaviour
{
    [Header("Player Team")]
    public Team playerTeam = Team.A;

    [Header("UI")]
    public Button heroButton;
    public Image portraitImage;
    public Image radialFillImage;
    public TMP_Text stateText;

    private HeroCommandRouter router;
    private HeroCard heroCard;

    private void Awake()
    {
        router = HeroCommandRouter.GetOrCreate();

        if (heroButton != null)
            heroButton.onClick.AddListener(OnHeroButtonPressed);
    }

    private void Start()
    {
        ResolveHeroCard();
        RefreshVisuals();
    }

    private void Update()
    {
        if (router == null)
            router = HeroCommandRouter.GetOrCreate();

        if (heroCard == null)
            ResolveHeroCard();

        RefreshVisuals();
    }

    private void ResolveHeroCard()
    {
        heroCard = router != null ? router.GetHeroCard(playerTeam) : null;

        if (portraitImage != null)
            portraitImage.sprite = heroCard != null ? heroCard.portrait : null;
    }

    private void RefreshVisuals()
    {
        if (router == null)
        {
            SetState("NO CMD", 0f, false);
            return;
        }

        if (heroCard == null)
        {
            SetState("NO HERO", 0f, false);
            return;
        }

        MainBaseHeroSpawner spawner = router.FindSpawner(playerTeam);
        if (spawner == null)
        {
            SetState("NO BASE", 0f, false);
            return;
        }

        if (!router.IsHeroDeployed(playerTeam))
        {
            SetState("DEPLOY", 1f, true);
            return;
        }

        if (!router.IsHeroAlive(playerTeam))
        {
            SetState("DEAD", 0f, false);
            return;
        }

        if (router.IsHeroAbilityReady(playerTeam))
        {
            SetState("CAST", 1f, true);
            return;
        }

        SetState("CHARGE", router.GetHeroAbilityCharge01(playerTeam), false);
    }

    private void SetState(string label, float fillAmount, bool interactable)
    {
        if (stateText != null)
            stateText.text = label;

        if (radialFillImage != null)
            radialFillImage.fillAmount = Mathf.Clamp01(fillAmount);

        if (heroButton != null)
            heroButton.interactable = interactable;
    }

    private void OnHeroButtonPressed()
    {
        if (router == null)
            router = HeroCommandRouter.GetOrCreate();

        if (router == null) return;

        if (!router.IsHeroDeployed(playerTeam))
        {
            router.RequestDeployHero(playerTeam);
            RefreshVisuals();
            return;
        }

        router.RequestCastHeroAbility(playerTeam);
        RefreshVisuals();
    }
}
