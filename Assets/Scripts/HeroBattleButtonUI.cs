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

    [Header("Optional Auto Find")]
    public bool autoFindSpawner = true;
    public MainBaseHeroSpawner spawner;

    private HeroCard heroCard;
    private HeroController liveHero;

    private void Awake()
    {
        if (heroButton != null)
            heroButton.onClick.AddListener(OnHeroButtonPressed);
    }

    private void Start()
    {
        ResolveHeroCard();
        TryFindSpawner();
        RefreshVisuals();
    }

    private void Update()
    {
        if (liveHero == null && spawner != null)
            liveHero = spawner.CurrentHero;

        if (autoFindSpawner && spawner == null)
            TryFindSpawner();

        RefreshVisuals();
    }

    private void ResolveHeroCard()
    {
        heroCard = BattleLoadoutRuntime.I != null ? BattleLoadoutRuntime.I.GetSelectedHero() : null;

        if (portraitImage != null)
            portraitImage.sprite = heroCard != null ? heroCard.portrait : null;
    }

    private void TryFindSpawner()
    {
        MainBaseHeroSpawner[] all = Object.FindObjectsByType<MainBaseHeroSpawner>(FindObjectsSortMode.None);
        for (int i = 0; i < all.Length; i++)
        {
            if (all[i] != null && all[i].ownerTeam == playerTeam)
            {
                spawner = all[i];
                return;
            }
        }
    }

    private void RefreshVisuals()
    {
        if (heroCard == null)
        {
            SetState("NO HERO", 0f, false);
            return;
        }

        if (spawner == null)
        {
            SetState("NO BASE", 0f, false);
            return;
        }

        if (!spawner.HasDeployedOnce)
        {
            SetState("DEPLOY", 1f, true);
            return;
        }

        if (liveHero == null || !liveHero.IsAlive)
        {
            SetState("DEAD", 0f, false);
            return;
        }

        if (liveHero.AbilityReady)
        {
            SetState("CAST", 1f, true);
            return;
        }

        SetState("CHARGE", liveHero.AbilityChargeNormalized, false);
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
        if (heroCard == null || spawner == null) return;

        if (!spawner.HasDeployedOnce)
        {
            liveHero = spawner.Deploy(heroCard);
            RefreshVisuals();
            return;
        }

        if (liveHero != null)
            liveHero.UseAbility();

        RefreshVisuals();
    }
}
