#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public static class BattleUIAnchorEditorTools
{
    [MenuItem("Tools/HEX Battle UI/Add Or Refresh Anchors On Selection")]
    private static void AddOrRefreshAnchorsOnSelection()
    {
        GameObject[] targets = Selection.gameObjects;
        if (targets == null || targets.Length == 0)
        {
            Debug.LogWarning("[HEX Battle UI] Select one or more prefab roots or scene objects first.");
            return;
        }

        for (int i = 0; i < targets.Length; i++)
        {
            GameObject go = targets[i];
            if (go == null) continue;

            Undo.RegisterFullObjectHierarchyUndo(go, "HEX Battle UI Add Anchors");
            BattleUIAnchor anchor = go.GetComponent<BattleUIAnchor>();
            if (anchor == null)
                anchor = Undo.AddComponent<BattleUIAnchor>(go);

            BattleUIAnchorUtility.CreateOrRefreshDefaultAnchors(anchor, refreshExisting: true);
            EditorUtility.SetDirty(go);
        }

        Debug.Log("[HEX Battle UI] Anchors created/refreshed. Now move HPAnchor / PopupAnchor visually in Scene or Prefab Mode.");
    }

    [MenuItem("Tools/HEX Battle UI/Select Existing HP Anchor", true)]
    [MenuItem("Tools/HEX Battle UI/Select Existing Popup Anchor", true)]
    private static bool ValidateSelectionHelpers()
    {
        return Selection.activeGameObject != null;
    }

    [MenuItem("Tools/HEX Battle UI/Select Existing HP Anchor")]
    private static void SelectHpAnchor()
    {
        SelectChildByName("HPAnchor");
    }

    [MenuItem("Tools/HEX Battle UI/Select Existing Popup Anchor")]
    private static void SelectPopupAnchor()
    {
        SelectChildByName("PopupAnchor");
    }

    private static void SelectChildByName(string childName)
    {
        if (Selection.activeGameObject == null) return;

        Transform child = Selection.activeGameObject.transform.Find(childName);
        if (child == null)
        {
            Debug.LogWarning($"[HEX Battle UI] No child named {childName} found under {Selection.activeGameObject.name}.");
            return;
        }

        Selection.activeGameObject = child.gameObject;
        EditorGUIUtility.PingObject(child.gameObject);
    }
}
#endif
