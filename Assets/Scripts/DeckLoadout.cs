using UnityEngine;

[CreateAssetMenu(menuName = "HEX/Deck/Deck Loadout", fileName = "DeckLoadout")]
public class DeckLoadout : ScriptableObject
{
    [Header("Battle (Price -> Card)")]
    public UnitCard selectedCommon;
    public UnitCard selectedRare;
    public UnitCard selectedEpic;

    [Header("My Team (8 Slots)")]
    public UnitCard[] teamSlots = new UnitCard[8];

    [Header("Save")]
    public bool persistTeamSlots = true;

    private const string SlotKeyPrefix = "HEX_TEAM_SLOT_";

    public void EnsureSlots()
    {
        if (teamSlots == null || teamSlots.Length != 8)
            teamSlots = new UnitCard[8];
    }

    public UnitCard GetCardByPrice(int tilePrice)
    {
        if (tilePrice == 50) return selectedCommon;
        if (tilePrice == 100) return selectedRare;
        if (tilePrice == 250) return selectedEpic;
        return null;
    }

    public UnitCard GetSlot(int index)
    {
        EnsureSlots();
        if (index < 0 || index >= teamSlots.Length) return null;
        return teamSlots[index];
    }

    public void SetSlot(int index, UnitCard card)
    {
        EnsureSlots();
        if (index < 0 || index >= teamSlots.Length) return;

        teamSlots[index] = card;

        if (persistTeamSlots)
            SaveSlotsToPrefs();
    }

    public int FindFirstEmptySlot()
    {
        EnsureSlots();
        for (int i = 0; i < teamSlots.Length; i++)
            if (teamSlots[i] == null) return i;
        return -1;
    }

    // ✅ نحفظ بصيغة: "cardId|AssetName"
    private string BuildSaveToken(UnitCard card)
    {
        if (card == null) return "";
        string id = string.IsNullOrEmpty(card.cardId) ? "" : card.cardId;
        string assetName = card.name; // مثل Card_Rare_01
        return id + "|" + assetName;
    }

    public void SaveSlotsToPrefs()
    {
        EnsureSlots();
        for (int i = 0; i < teamSlots.Length; i++)
        {
            string token = BuildSaveToken(teamSlots[i]);
            PlayerPrefs.SetString(SlotKeyPrefix + i, token);
        }
        PlayerPrefs.Save();
    }

    public void LoadSlotsFromPrefs(CardDatabase db)
    {
        EnsureSlots();
        if (!persistTeamSlots) return;
        if (db == null) return;

        for (int i = 0; i < teamSlots.Length; i++)
        {
            string token = PlayerPrefs.GetString(SlotKeyPrefix + i, "");
            teamSlots[i] = string.IsNullOrEmpty(token) ? null : FindCardFromToken(db, token);
        }
    }

    private UnitCard FindCardFromToken(CardDatabase db, string token)
    {
        // token: "id|AssetName"
        string id = "";
        string assetName = token;

        int sep = token.IndexOf('|');
        if (sep >= 0)
        {
            id = token.Substring(0, sep);
            assetName = token.Substring(sep + 1);
        }

        // 1) أفضل تطابق: (name + id) معًا
        if (!string.IsNullOrEmpty(assetName))
        {
            for (int i = 0; i < db.allCards.Count; i++)
            {
                var c = db.allCards[i];
                if (c == null) continue;

                if (c.name == assetName)
                {
                    // لو الـid موجود، تأكد منه
                    if (string.IsNullOrEmpty(id) || c.cardId == id)
                        return c;
                }
            }
        }

        // 2) تطابق بالاسم فقط
        if (!string.IsNullOrEmpty(assetName))
        {
            for (int i = 0; i < db.allCards.Count; i++)
            {
                var c = db.allCards[i];
                if (c != null && c.name == assetName)
                    return c;
            }
        }

        // 3) آخر حل: تطابق بالـcardId (للـBackwards compatibility)
        if (!string.IsNullOrEmpty(id))
        {
            for (int i = 0; i < db.allCards.Count; i++)
            {
                var c = db.allCards[i];
                if (c != null && c.cardId == id)
                    return c;
            }
        }

        return null;
    }

    [ContextMenu("Clear Team Slots Save")]
    public void ClearTeamSlotsSave()
    {
        EnsureSlots();
        for (int i = 0; i < 8; i++)
        {
            teamSlots[i] = null;
            PlayerPrefs.DeleteKey(SlotKeyPrefix + i);
        }
        PlayerPrefs.Save();
        Debug.Log("[DeckLoadout] Cleared saved team slots.");
    }

    [ContextMenu("Log Team Slots")]
    public void LogTeamSlots()
    {
        EnsureSlots();
        for (int i = 0; i < 8; i++)
        {
            var c = teamSlots[i];
            Debug.Log($"Slot {i}: {(c ? c.name : "EMPTY")} | display={(c ? c.displayName : "-")} | id={(c ? c.cardId : "-")}");
        }
    }
}