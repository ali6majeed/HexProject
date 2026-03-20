using UnityEngine;
using UnityEngine.SceneManagement;

public class BattleUIRuntimeInstaller : MonoBehaviour
{
    private const string InstallerName = "__HEX_BattleUI_RuntimeInstaller";
    private float nextTryTime;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void InstallOnSceneLoad()
    {
        BattleUIRuntimeInstaller existing = Object.FindFirstObjectByType<BattleUIRuntimeInstaller>();
        if (existing != null) return;

        GameObject go = new GameObject(InstallerName);
        go.hideFlags = HideFlags.DontSave;
        go.AddComponent<BattleUIRuntimeInstaller>();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        nextTryTime = Time.unscaledTime;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        nextTryTime = Time.unscaledTime + 0.05f;
    }

    private void Update()
    {
        if (Time.unscaledTime < nextTryTime) return;
        nextTryTime = Time.unscaledTime + 0.5f;

        BattleUIRuntimeRoot current = Object.FindFirstObjectByType<BattleUIRuntimeRoot>();
        if (current != null)
        {
            if (!ShouldExistInCurrentScene())
                Destroy(current.gameObject);
            return;
        }

        if (!ShouldExistInCurrentScene()) return;

        GameObject go = new GameObject("HEX_BattleUI_Runtime");
        go.AddComponent<BattleUIRuntimeRoot>();
    }

    private bool ShouldExistInCurrentScene()
    {
        if (GameObject.Find("HeroButton_Right") != null) return true;
        if (Object.FindFirstObjectByType<GameManager>() != null) return true;
        if (Object.FindFirstObjectByType<BattleLoadoutRuntime>() != null) return true;
        if (Object.FindFirstObjectByType<CombatHealth>() != null) return true;
        return false;
    }
}
