using System;
using System.IO;
using UnityEngine;

public class AccountWallet : MonoBehaviour
{
    public static AccountWallet I { get; private set; }

    [Header("Defaults (used only if no save exists)")]
    [SerializeField] private int defaultStartingGold = 200;

    public int Gold { get; private set; }

    public event Action<int> OnGoldChanged;

    private string SavePath => Path.Combine(Application.persistentDataPath, "account_save.json");

    [Serializable]
    private class SaveData
    {
        public int accountGold;
    }

    // Call this from any scene safely (Home/Battle)
    public static AccountWallet EnsureExists()
    {
        if (I != null) return I;

        var go = new GameObject("AccountWallet");
        I = go.AddComponent<AccountWallet>();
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

        Load();
        Notify();
    }

    public void AddGold(int amount)
    {
        if (amount <= 0) return;

        Gold += amount;
        Save();
        Notify();
    }

    public bool SpendGold(int amount)
    {
        if (amount <= 0) return true;
        if (Gold < amount) return false;

        Gold -= amount;
        Save();
        Notify();
        return true;
    }

    public void SetGold(int newGold)
    {
        Gold = Mathf.Max(0, newGold);
        Save();
        Notify();
    }

    public void Save()
    {
        try
        {
            var data = new SaveData { accountGold = Gold };
            var json = JsonUtility.ToJson(data, prettyPrint: true);
            File.WriteAllText(SavePath, json);
        }
        catch (Exception e)
        {
            Debug.LogWarning($"AccountWallet Save failed: {e.Message}");
        }
    }

    public void Load()
    {
        try
        {
            if (!File.Exists(SavePath))
            {
                Gold = Mathf.Max(0, defaultStartingGold);
                Save();
                return;
            }

            var json = File.ReadAllText(SavePath);
            var data = JsonUtility.FromJson<SaveData>(json);

            Gold = (data != null) ? Mathf.Max(0, data.accountGold) : Mathf.Max(0, defaultStartingGold);
        }
        catch (Exception e)
        {
            Debug.LogWarning($"AccountWallet Load failed: {e.Message}");
            Gold = Mathf.Max(0, defaultStartingGold);
        }
    }

    private void Notify()
    {
        OnGoldChanged?.Invoke(Gold);
    }
}