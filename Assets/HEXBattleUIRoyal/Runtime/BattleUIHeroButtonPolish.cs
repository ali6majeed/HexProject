using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BattleUIHeroButtonPolish : MonoBehaviour
{
    private HeroBattleButtonUI heroUi;
    private RectTransform root;
    private Image portrait;
    private Image cooldownFill;
    private TMP_Text stateText;
    private Button heroButton;
    private Image buttonImage;

    private Image backdrop;
    private Image innerShadow;
    private Image frameOverlay;
    private Image labelPlate;
    private TMP_Text heroLabel;

    private float nextFindTime;
    private BattleTopHUDSettingsData settings;

    public void ApplySettings(BattleTopHUDSettingsData newSettings)
    {
        settings = newSettings != null ? newSettings.Clone() : BattleTopHUDSettingsData.CreateDefault();
        settings.Sanitize();
        ApplyStyle();
    }

    private void Update()
    {
        if (heroUi == null && Time.unscaledTime >= nextFindTime)
        {
            nextFindTime = Time.unscaledTime + 0.5f;
            TryBind();
        }

        if (heroUi == null || root == null) return;
        if (settings == null)
            settings = BattleTopHUDSettingsProvider.LoadRuntimeSettings();
        ApplyStyle();
    }

    private void LateUpdate()
    {
        if (heroUi == null || stateText == null || cooldownFill == null) return;

        if (stateText.text == "CHARGE")
        {
            int pct = Mathf.RoundToInt(Mathf.Clamp01(cooldownFill.fillAmount) * 100f);
            stateText.text = "CHARGE " + pct + "%";
        }
    }

    private void TryBind()
    {
        GameObject right = GameObject.Find("HeroButton_Right");
        if (right == null) return;

        heroUi = right.GetComponent<HeroBattleButtonUI>();
        if (heroUi == null) return;

        root = right.GetComponent<RectTransform>();
        portrait = heroUi.portraitImage;
        cooldownFill = heroUi.radialFillImage;
        stateText = heroUi.stateText;
        heroButton = heroUi.heroButton;
        buttonImage = right.GetComponent<Image>();

        EnsureChildren();
        ApplyStyle();
    }

    private void EnsureChildren()
    {
        if (root == null) return;

        if (backdrop == null)
        {
            backdrop = CreateImageChild("BattleUI_Backdrop", root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 6f), new Vector2(118f, 132f), 0);
            backdrop.transform.SetAsFirstSibling();
        }

        if (innerShadow == null)
        {
            innerShadow = CreateImageChild("BattleUI_InnerShadow", root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 24f), new Vector2(108f, 108f), 1);
            innerShadow.transform.SetAsFirstSibling();
        }

        if (frameOverlay == null)
            frameOverlay = CreateImageChild("BattleUI_FrameOverlay", root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(150f, 174f), 2);

        if (labelPlate == null)
            labelPlate = CreateImageChild("BattleUI_LabelPlate", root, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, -34f), new Vector2(106f, 30f), 3);

        if (heroLabel == null)
        {
            GameObject go = new GameObject("HeroLabel", typeof(RectTransform));
            go.layer = 5;
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.SetParent(root, false);
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.anchoredPosition = new Vector2(0f, -54f);
            rt.sizeDelta = new Vector2(120f, 28f);

            heroLabel = go.AddComponent<TextMeshProUGUI>();
            heroLabel.font = TMP_Settings.defaultFontAsset;
            heroLabel.fontSize = 17f;
            heroLabel.fontStyle = FontStyles.Bold;
            heroLabel.alignment = TextAlignmentOptions.Center;
            heroLabel.color = new Color(1f, 0.96f, 0.84f, 1f);
            heroLabel.enableWordWrapping = false;
            heroLabel.raycastTarget = false;
            heroLabel.text = "HERO";

            Outline outline = go.AddComponent<Outline>();
            outline.effectColor = new Color(0f, 0f, 0f, 0.7f);
            outline.effectDistance = new Vector2(1f, -1f);
        }
    }

    private Image CreateImageChild(string name, RectTransform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition, Vector2 size, int siblingIndex)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.layer = 5;
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = anchoredPosition;
        rt.sizeDelta = size;
        rt.SetSiblingIndex(Mathf.Clamp(siblingIndex, 0, parent.childCount));
        return go.GetComponent<Image>();
    }

    private void ApplyStyle()
    {
        if (root == null) return;
        if (settings == null) settings = BattleTopHUDSettingsProvider.LoadRuntimeSettings();

        root.sizeDelta = new Vector2(138f, 166f) * settings.heroButtonScale;
        root.anchoredPosition = settings.heroButtonOffset;

        Sprite bgSprite = BattleUIStyleRuntime.LoadSlicedSprite("hero_button_bg");
        Sprite frameSprite = BattleUIStyleRuntime.LoadSimpleSprite("hero_button_frame");
        Sprite plateSprite = BattleUIStyleRuntime.LoadSlicedSprite("hero_label_plate");

        if (buttonImage != null)
            buttonImage.color = new Color(1f, 1f, 1f, 0f);

        if (backdrop != null)
        {
            backdrop.sprite = bgSprite;
            backdrop.type = bgSprite != null ? Image.Type.Sliced : Image.Type.Simple;
            backdrop.color = bgSprite != null ? Color.white : new Color(0.10f, 0.12f, 0.16f, 0.92f);
            backdrop.rectTransform.sizeDelta = new Vector2(118f, 132f) * settings.heroButtonScale;
            backdrop.rectTransform.anchoredPosition = new Vector2(0f, 6f * settings.heroButtonScale);
        }

        if (innerShadow != null)
        {
            innerShadow.sprite = null;
            innerShadow.color = new Color(0f, 0f, 0f, 0.22f);
            innerShadow.rectTransform.sizeDelta = new Vector2(108f, 108f) * settings.heroPortraitScale * settings.heroButtonScale;
            innerShadow.rectTransform.anchoredPosition = new Vector2(0f, (settings.heroPortraitYOffset - 12f) * settings.heroButtonScale);
        }

        if (frameOverlay != null)
        {
            frameOverlay.sprite = frameSprite;
            frameOverlay.type = Image.Type.Simple;
            frameOverlay.preserveAspect = true;
            frameOverlay.color = frameSprite != null ? Color.white : new Color(1f, 0.91f, 0.48f, 0.55f);
            frameOverlay.rectTransform.sizeDelta = new Vector2(150f, 174f) * settings.heroButtonScale;
        }

        if (labelPlate != null)
        {
            labelPlate.sprite = plateSprite;
            labelPlate.type = plateSprite != null ? Image.Type.Sliced : Image.Type.Simple;
            labelPlate.color = plateSprite != null ? Color.white : new Color(0.12f, 0.13f, 0.17f, 0.92f);
            labelPlate.rectTransform.sizeDelta = new Vector2(106f, 30f) * settings.heroButtonScale;
            labelPlate.rectTransform.anchoredPosition = new Vector2(0f, (settings.heroLabelYOffset + 20f) * settings.heroButtonScale);
        }

        if (portrait != null)
        {
            portrait.color = Color.white;
            portrait.preserveAspect = true;
            RectTransform rt = portrait.rectTransform;
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0f, settings.heroPortraitYOffset * settings.heroButtonScale);
            rt.sizeDelta = new Vector2(92f, 92f) * settings.heroPortraitScale * settings.heroButtonScale;
            portrait.transform.SetAsLastSibling();
        }

        if (cooldownFill != null)
        {
            cooldownFill.color = new Color(1f, 0.83f, 0.18f, 0.46f);
            RectTransform rt = cooldownFill.rectTransform;
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0f, settings.heroPortraitYOffset * settings.heroButtonScale);
            rt.sizeDelta = new Vector2(104f, 104f) * settings.heroPortraitScale * settings.heroButtonScale;
        }

        if (stateText != null)
        {
            stateText.fontSize = 18f * settings.heroButtonScale;
            stateText.fontStyle = FontStyles.Bold;
            stateText.color = new Color(1f, 0.96f, 0.84f, 1f);
            stateText.alignment = TextAlignmentOptions.Center;
            RectTransform rt = stateText.rectTransform;
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.anchoredPosition = new Vector2(0f, settings.heroStateTextYOffset * settings.heroButtonScale);
            rt.sizeDelta = new Vector2(144f, 24f) * settings.heroButtonScale;
            stateText.transform.SetAsLastSibling();
        }

        if (heroLabel != null)
        {
            heroLabel.text = "HERO";
            heroLabel.fontSize = settings.heroLabelFontSize * settings.heroButtonScale;
            heroLabel.rectTransform.anchoredPosition = new Vector2(0f, settings.heroLabelYOffset * settings.heroButtonScale);
            heroLabel.rectTransform.sizeDelta = new Vector2(120f, 28f) * settings.heroButtonScale;
        }

        if (heroButton != null)
            heroButton.transition = Selectable.Transition.ColorTint;
    }
}
