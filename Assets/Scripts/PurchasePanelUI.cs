using UnityEngine;

public class PurchasePanelUI : MonoBehaviour
{
    public void Buy(int amount)
    {
        if (GameManager.Instance == null) return;
        GameManager.Instance.TryBuySelectedTile(amount);
    }
}