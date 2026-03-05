using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class HexUnitProgression : MonoBehaviour
{
    public static HexUnitProgression I { get; private set; }

    private string SavePath => Path.Combine(Application.persistentDataPath, "unit_progress.json");

    [Serializable]
    public class Entry
    {
        public string cardId;
        public int level = 1;
        public int shards = 0;
        public bool unlocked = true;
    }

    [Serializable]
    private class SaveData
    {
        public List<Entry> entries = new List<Entry>();
    }

    private SaveData data = new SaveData();
    private readonly Dictionary<string, Entry> map = new Dictionary<string, Entry>();

    public static HexUnitProgression EnsureExists()
    {
        if (I != null) return I;

        var go = new GameObject("HexUnitProgression");
        I = go.AddComponent<HexUnitProgression>();
        DontDestroyOnLoad(go);
        return I;
    }

    private void Awake()
    {
        if (I != null && I != this)
        {
            Destroy(gameObject);
            return;
        }
        I = this;
        DontDestroyOnLoad(gameObject);

        AccountWallet.EnsureExists();
        Load();
    }

    private void RebuildMap()
    {
        map.Clear();
        if (data == null) data = new SaveData();
        if (data.entries == null) data.entries = new List<Entry>();

        for (int i = 0; i < data.entries.Count; i++)
        {
            var e = data.entries[i];
            if (e == null || string.IsNullOrEmpty(e.cardId)) continue;
            map[e.cardId] = e;
        }
    }

    private Entry GetOrCreate(string cardId, bool defaultUnlocked = true)
    {
        if (string.IsNullOrEmpty(cardId)) return null;

        if (!map.TryGetValue(cardId, out var e) || e == null)
        {
            e = new Entry { cardId = cardId, level = 1, shards = 0, unlocked = defaultUnlocked };
            data.entries.Add(e);
            map[cardId] = e;
            Save();
        }

        e.level = Mathf.Max(1, e.level);
        e.shards = Mathf.Max(0, e.shards);

        return e;
    }

    public int GetLevel(string cardId, int defaultLevel = 1)
    {
        var e = GetOrCreate(cardId, true);
        return e == null ? defaultLevel : Mathf.Max(1, e.level);
    }

    public int GetShards(string cardId)
    {
        var e = GetOrCreate(cardId, true);
        return e == null ? 0 : Mathf.Max(0, e.shards);
    }

    public bool IsUnlocked(UnitCard card)
    {
        if (card == null) return false;
        var e = GetOrCreate(card.cardId, card.startsUnlocked);
        if (e == null) return card.startsUnlocked;

        if (card.unlockShardsRequired <= 0) e.unlocked = true;
        return e.unlocked;
    }

    public void AddShards(string cardId, int amount)
    {
        if (amount <= 0) return;
        var e = GetOrCreate(cardId, true);
        if (e == null) return;

        e.shards += amount;
        Save();
    }

    public bool TryUpgrade(UnitCard card, out string reason)
    {
        reason = "";
        if (card == null) { reason = "No card"; return false; }

        AccountWallet.EnsureExists();
        EnsureExists();

        var e = GetOrCreate(card.cardId, card.startsUnlocked);
        if (e == null) { reason = "No progress"; return false; }

        if (!IsUnlocked(card))
        {
            reason = "Locked";
            return false;
        }

        int lvl = Mathf.Max(1, e.level);
        if (lvl >= card.maxLevel)
        {
            reason = "Max";
            return false;
        }

        int goldCost = card.GetUpgradeGoldCost(lvl);
        int shardCost = card.GetUpgradeShardsCost(lvl);

        if (card.requireShards && e.shards < shardCost)
        {
            reason = "Not enough shards";
            return false;
        }

        if (AccountWallet.I == null || !AccountWallet.I.SpendGold(goldCost))
        {
            reason = "Not enough gold";
            return false;
        }

        if (card.requireShards)
            e.shards = Mathf.Max(0, e.shards - shardCost);

        e.level = Mathf.Min(card.maxLevel, lvl + 1);
        Save();
        return true;
    }

    public void Load()
    {
        try
        {
            if (!File.Exists(SavePath))
            {
                data = new SaveData();
                RebuildMap();
                Save();
                return;
            }

            string json = File.ReadAllText(SavePath);
            data = JsonUtility.FromJson<SaveData>(json) ?? new SaveData();
            if (data.entries == null) data.entries = new List<Entry>();
            RebuildMap();
        }
        catch
        {
            data = new SaveData();
            RebuildMap();
        }
    }

    public void Save()
    {
        try
        {
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(SavePath, json);
        }
        catch { }
    }
}