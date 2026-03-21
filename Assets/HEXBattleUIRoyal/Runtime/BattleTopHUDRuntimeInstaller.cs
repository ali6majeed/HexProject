using UnityEngine;
using UnityEngine.SceneManagement;

public class BattleTopHUDRuntimeInstaller : MonoBehaviour
{
    private const string InstallerName = "__HEX_BattleTopHUD_RuntimeInstaller";
    private float nextTryTime;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void InstallOnSceneLoad()
    {
        BattleTopHUDRuntimeInstaller existing = Object.FindFirstObjectByType<BattleTopHUDRuntimeInstaller>();
        if (existing != null) return;

        GameObject go = new GameObject(InstallerName);
        go.hideFlags = HideFlags.DontSave;
        go.AddComponent<BattleTopHUDRuntimeInstaller>();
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
        nextTryTime = Time.unscaledTime + 0.40f;

        BattleTopHUDRuntimeRoot current = Object.FindFirstObjectByType<BattleTopHUDRuntimeRoot>();
        bool shouldExist = ShouldExistInCurrentScene();

        if (current != null)
        {
            if (!shouldExist)
                Destroy(current.gameObject);
            return;
        }

        if (!shouldExist) return;

        GameObject root = new GameObject("HEX_BattleTopHUD_Runtime");
        root.AddComponent<BattleTopHUDRuntimeRoot>();
    }

    private bool ShouldExistInCurrentScene()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        if (!string.IsNullOrEmpty(sceneName) && sceneName.ToLowerInvariant().Contains("battle"))
            return true;

        if (Object.FindFirstObjectByType<GameManager>() != null) return true;
        if (Object.FindFirstObjectByType<GameOverManager>() != null) return true;
        if (Object.FindFirstObjectByType<HexGridManager>() != null) return true;
        if (GameObject.Find("PurchasePanel") != null) return true;
        if (GameObject.Find("HeroButton_Right") != null) return true;

        return false;
    }
}
