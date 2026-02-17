using TMPro;
using UnityEngine;

public class HexTile : MonoBehaviour
{
    public enum Territory
    {
        Player,
        Enemy,
        Neutral
    }

    [Header("Tile Data")]
    public int X;
    public int Y;
    public int Price;

    [Header("Territory")]
    public Territory territory = Territory.Neutral;

    [Header("Visual")]
    [SerializeField] private Renderer tileRenderer;

    [Header("Materials (Optional)")]
    [SerializeField] private Material playerMat;
    [SerializeField] private Material enemyMat;
    [SerializeField] private Material neutralMat;

    [Header("Label")]
    [SerializeField] private TMP_Text priceText;
    [SerializeField] private Transform labelRoot;
    [SerializeField] private float labelHeight = 0.22f;

    private void Reset()
    {
        tileRenderer = GetComponentInChildren<Renderer>();
        priceText = GetComponentInChildren<TMP_Text>();
        if (priceText != null) labelRoot = priceText.transform;
    }

    public void Setup(int x, int y, int price, Territory t)
    {
        X = x;
        Y = y;
        SetPrice(price);
        SetTerritory(t);
        PlaceLabel();
    }

    public void SetPrice(int price)
    {
        Price = price;
        if (priceText != null) priceText.text = price.ToString();
    }

    public void SetTerritory(Territory t)
    {
        territory = t;
        ApplyTerritoryVisual();
    }

    private void ApplyTerritoryVisual()
    {
        if (tileRenderer == null) return;

        // ≈–« „« Õÿ¯Ì  Materials° ‰” Œœ„ √·Ê«‰ «› —«÷Ì…
        if (playerMat == null && enemyMat == null && neutralMat == null)
        {
            if (territory == Territory.Player) tileRenderer.material.color = Color.blue;
            else if (territory == Territory.Enemy) tileRenderer.material.color = Color.red;
            else tileRenderer.material.color = Color.gray;
            return;
        }

        // ≈–« Õÿ¯Ì  Materials ›Ì «·‹Inspector
        if (territory == Territory.Player && playerMat != null) tileRenderer.material = playerMat;
        else if (territory == Territory.Enemy && enemyMat != null) tileRenderer.material = enemyMat;
        else if (neutralMat != null) tileRenderer.material = neutralMat;
    }

    private void PlaceLabel()
    {
        if (labelRoot == null) return;

        Vector3 p = labelRoot.localPosition;
        p.x = 0f;
        p.z = 0f;
        p.y = labelHeight;
        labelRoot.localPosition = p;
    }

    // «Õ Ì«ÿ ·Ê  »Ì  €Ì¯— ·Ê‰ ÌœÊÌ« ·√Ì ”»»
    public void SetColor(Color c)
    {
        if (tileRenderer != null) tileRenderer.material.color = c;
    }
}