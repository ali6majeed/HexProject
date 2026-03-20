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

    private GameObject backdrop;
    private GameObject innerShadow;
    private TMP_Text heroLabel;

    private float nextFindTime;

    private void Update()
    {
        if (heroUi == null && Time.unscaledTime >= nextFindTime)
        {
            nextFindTime = Time.unscaledTime + 0.5f;
            TryBind();
        }

        if (heroUi == null || root == null) return;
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
            backdrop = new GameObject("BattleUI_Backdrop", typeof(RectTransform), typeof(Image));
            backdrop.layer = 5;
            RectTransform rt = backdrop.GetComponent<RectTransform>();
            rt.SetParent(root, false);
            rt.SetAsFirstSibling();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(-6f, -6f);
            rt.offsetMax = new Vector2(6f, 22f);

            Image img = backdrop.GetComponent<Image>();
            img.color = new Color(0.08f, 0.09f, 0.12f, 0.88f);
        }

        if (innerShadow == null)
        {
            innerShadow = new GameObject("BattleUI_InnerShadow", typeof(RectTransform), typeof(Image));
            innerShadow.layer = 5;
            RectTransform rt = innerShadow.GetComponent<RectTransform>();
            rt.SetParent(root, false);
            rt.SetAsFirstSibling();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(3f, 3f);
            rt.offsetMax = new Vector2(-3f, -3f);

            Image img = innerShadow.GetComponent<Image>();
            img.color = new Color(1f, 1f, 1f, 0.03f);
        }

        if (heroLabel == null)
        {
            GameObject go = new GameObject("HeroLabel", typeof(RectTransform));
            go.layer = 5;
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.SetParent(root, false);
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.anchoredPosition = new Vector2(0f, -14f);
            rt.sizeDelta = new Vector2(130f, 24f);

            heroLabel = go.AddComponent<TextMeshProUGUI>();
            heroLabel.font = TMP_Settings.defaultFontAsset;
            heroLabel.fontSize = 18f;
            heroLabel.fontStyle = FontStyles.Bold;
            heroLabel.alignment = TextAlignmentOptions.Center;
            heroLabel.color = new Color(1f, 0.97f, 0.86f, 1f);
            heroLabel.enableWordWrapping = false;
            heroLabel.raycastTarget = false;
            heroLabel.text = "HERO";

            Outline outline = go.AddComponent<Outline>();
            outline.effectColor = new Color(0f, 0f, 0f, 0.6f);
            outline.effectDistance = new Vector2(1f, -1f);
        }
    }

    private void ApplyStyle()
    {
        if (root == null) return;

        root.sizeDelta = new Vector2(116f, 116f);

        if (buttonImage != null)
        {
            buttonImage.color = new Color(0.12f, 0.13f, 0.17f, 0.92f);
            Outline outline = buttonImage.GetComponent<Outline>();
            if (outline == null) outline = buttonImage.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(1f, 0.91f, 0.48f, 0.55f);
            outline.effectDistance = new Vector2(2f, -2f);

            Shadow shadow = buttonImage.GetComponent<Shadow>();
            if (shadow == null) shadow = buttonImage.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.35f);
            shadow.effectDistance = new Vector2(0f, -3f);
        }

        if (portrait != null)
        {
            portrait.color = Color.white;
            portrait.preserveAspect = true;
            RectTransform rt = portrait.rectTransform;
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0f, 10f);
            rt.sizeDelta = new Vector2(74f, 74f);
        }

        if (cooldownFill != null)
        {
            cooldownFill.color = new Color(1f, 0.83f, 0.18f, 0.42f);
            RectTransform rt = cooldownFill.rectTransform;
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0f, 10f);
            rt.sizeDelta = new Vector2(84f, 84f);
        }

        if (stateText != null)
        {
            stateText.fontSize = 16f;
            stateText.fontStyle = FontStyles.Bold;
            stateText.color = new Color(1f, 0.97f, 0.86f, 1f);
            stateText.alignment = TextAlignmentOptions.Center;
            RectTransform rt = stateText.rectTransform;
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.anchoredPosition = new Vector2(0f, 8f);
            rt.sizeDelta = new Vector2(140f, 24f);
        }

        if (heroLabel != null)
            heroLabel.text = "HERO";

        if (heroButton != null)
            heroButton.transition = Selectable.Transition.ColorTint;
    }
}
