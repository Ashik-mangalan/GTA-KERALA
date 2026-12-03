#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System;
using System.Collections.Generic;

/// <summary>
/// Non-destructive workflow helper for replacing Veyrapuram greybox objects
/// with imported art prefabs. It only edits the selected city generator's children.
/// </summary>
public class GtaKeralaCityAssetUpgradeWindow : EditorWindow
{
    [Serializable]
    class Replacement
    {
        public string label;
        public string[] nameHints;
        public GameObject prefab;
        public Vector3 scale = Vector3.one;
    }

    [SerializeField] Transform cityRoot;
    [SerializeField] Replacement[] replacements =
    {
        new Replacement { label = "Houses", nameHints = new[] { "RESIDENTIAL BUILDING", "OLD TOWN BUILDING", "HOUSE" } },
        new Replacement { label = "Shops", nameHints = new[] { "OLD TOWN SHOP", "MARKET SHOP", "SHOP UNIT" } },
        new Replacement { label = "Office / tall buildings", nameHints = new[] { "DOWNTOWN BUILDING", "OFFICE" } },
        new Replacement { label = "Trees", nameHints = new[] { "TROPICAL TREE", "STREET TREE", "PALM", "COCONUT" } },
        new Replacement { label = "Street lights", nameHints = new[] { "STREET LIGHT POLE" } },
        new Replacement { label = "Bus shelters", nameHints = new[] { "BUS SHELTER" } }
    };

    [MenuItem("GTA KERALA/City Upgrade/Prefab Replacement Tool")]
    static void Open()
    {
        GetWindow<GtaKeralaCityAssetUpgradeWindow>("City Asset Upgrade");
    }

    void OnGUI()
    {
        EditorGUILayout.HelpBox(
            "Assign imported 3D prefabs, select the Veyrapuram City Generator in the Hierarchy, " +
            "then replace matching greybox objects. The tool does not change player, vehicle, mission, or UI scripts.",
            MessageType.Info);

        cityRoot = (Transform)EditorGUILayout.ObjectField(
            "City Generator Root", cityRoot, typeof(Transform), true);

        if (GUILayout.Button("Use Selected Hierarchy Object"))
        {
            if (Selection.activeTransform) cityRoot = Selection.activeTransform;
        }

        EditorGUILayout.Space(8);
        for (int i = 0; i < replacements.Length; i++)
        {
            Replacement item = replacements[i];
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.LabelField(item.label, EditorStyles.boldLabel);
            item.prefab = (GameObject)EditorGUILayout.ObjectField(
                "Prefab", item.prefab, typeof(GameObject), false);
            item.scale = EditorGUILayout.Vector3Field("Scale Multiplier", item.scale);
            EditorGUILayout.LabelField("Matches: " + string.Join(", ", item.nameHints), EditorStyles.wordWrappedMiniLabel);
            EditorGUILayout.EndVertical();
        }

        EditorGUILayout.Space(8);
        using (new EditorGUI.DisabledScope(!cityRoot || !HasAnyPrefab()))
        {
            if (GUILayout.Button("Replace Matching Greybox Objects", GUILayout.Height(34)))
                ReplaceObjects();
        }

        EditorGUILayout.HelpBox(
            "Tip: start with one category (for example Houses), test the scene, then continue. " +
            "Undo (Ctrl+Z) can revert the last replacement operation.",
            MessageType.Warning);
    }

    bool HasAnyPrefab()
    {
        foreach (Replacement item in replacements)
            if (item.prefab) return true;
        return false;
    }

    void ReplaceObjects()
    {
        if (!cityRoot) return;

        int replaced = 0;
        var targets = new List<Transform>();
        CollectChildren(cityRoot, targets);

        Undo.IncrementCurrentGroup();
        int undoGroup = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Upgrade Veyrapuram City Assets");

        foreach (Transform target in targets)
        {
            if (!target || !target.gameObject) continue;
            Replacement rule = FindRule(target.name);
            if (rule == null || !rule.prefab) continue;

            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(rule.prefab, target.parent);
            if (!instance) continue;

            Undo.RegisterCreatedObjectUndo(instance, "Create upgraded city prefab");
            instance.name = target.name + " [Upgraded]";
            instance.transform.localPosition = target.localPosition;
            instance.transform.localRotation = target.localRotation;
            instance.transform.localScale = Vector3.Scale(target.localScale, rule.scale);

            Undo.DestroyObjectImmediate(target.gameObject);
            replaced++;
        }

        Undo.CollapseUndoOperations(undoGroup);
        EditorSceneManager.MarkSceneDirty(cityRoot.gameObject.scene);
        Debug.Log("GTA KERALA City Upgrade: replaced " + replaced +
                  " greybox object(s). Check the scene before saving.");
    }

    Replacement FindRule(string objectName)
    {
        string upper = objectName.ToUpperInvariant();
        foreach (Replacement item in replacements)
        {
            if (!item.prefab) continue;
            foreach (string hint in item.nameHints)
                if (upper.Contains(hint)) return item;
        }
        return null;
    }

    static void CollectChildren(Transform root, List<Transform> output)
    {
        for (int i = 0; i < root.childCount; i++)
        {
            Transform child = root.GetChild(i);
            output.Add(child);
            CollectChildren(child, output);
        }
    }
}
#endif
