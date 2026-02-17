using UnityEngine;

public class TileClickHandler : MonoBehaviour
{
    private Tile tile;

    private void Awake()
    {
        tile = GetComponent<Tile>();
    }

    private void OnMouseDown()
    {
        if (tile == null) return;

        if (GameManager.Instance != null)
            GameManager.Instance.SelectTile(tile);

        // ✅ شراء مباشر
        if (GameManager.Instance != null && tile.IsPurchasableFor(Team.A))
        {
            GameManager.Instance.RequestBuy(Team.A, tile);
        }
    }
}