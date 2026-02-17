using System.Collections.Generic;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public float thinkEverySeconds = 3f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer < thinkEverySeconds) return;
        timer = 0f;

        if (HexGridManager.I == null || GameManager.Instance == null) return;

        List<Tile> options = HexGridManager.I.GetPurchasableTiles(Team.B);
        if (options.Count == 0) return;

        Tile pick = options[Random.Range(0, options.Count)];
        GameManager.Instance.RequestBuy(Team.B, pick);
    }
}