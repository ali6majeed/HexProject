using System.Reflection;
using UnityEngine;

public static class BattleTopHUDGameOverBridge
{
    private static readonly BindingFlags InstanceFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    public static bool IsBattleEnded()
    {
        GameOverManager manager = Object.FindFirstObjectByType<GameOverManager>();
        if (manager == null) return false;

        FieldInfo endedField = typeof(GameOverManager).GetField("ended", InstanceFlags);
        if (endedField != null && endedField.FieldType == typeof(bool))
            return (bool)endedField.GetValue(manager);

        return false;
    }

    public static bool EndBattleByTimeout(bool playerWon)
    {
        GameOverManager manager = Object.FindFirstObjectByType<GameOverManager>();
        if (manager == null)
        {
            Time.timeScale = 0f;
            Debug.LogWarning("[BattleTopHUD] Timer reached zero, but no GameOverManager was found. Match was paused only.");
            return false;
        }

        MethodInfo privateEndGame = typeof(GameOverManager).GetMethod("EndGame", InstanceFlags);
        if (privateEndGame != null)
        {
            privateEndGame.Invoke(manager, new object[] { playerWon });
            return true;
        }

        SetPrivateField(manager, "ended", true);
        SetPrivateField(manager, "lastResultWon", playerWon);
        SetPrivateField(manager, "rewardClaimed", false);
        Time.timeScale = 0f;

        if (manager.gameOverUI != null)
            manager.gameOverUI.Show(playerWon, manager.Restart, manager.BackHome);

        return true;
    }

    private static void SetPrivateField(object target, string fieldName, object value)
    {
        if (target == null) return;

        FieldInfo field = target.GetType().GetField(fieldName, InstanceFlags);
        if (field != null)
            field.SetValue(target, value);
    }
}
