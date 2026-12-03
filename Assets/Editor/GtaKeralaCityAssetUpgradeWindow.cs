#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System;
using System.Collections.Generic;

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
        new Replacement { label = "Individual shop buildings", nameHints = new[] { "OLD TOWN SHOP UNIT" } },
        new Replacement { label = "Downtown buildings", nameHints = new[] { "DOWNTOWN BUILDING" } },
        new Replacement { label = "Community clinic", nameHints = new[] { "VEY RAPURAM COMMUNITY CLINIC", "VEY RAPURAM COMMUNITY CLINIC" } },
        new Replacement { label = "Auto workshop building", nameHints = new[] { "VEY RAPURAM AUTO WORKSHOP" } }
    };

    [MenuItem("GTA KERALA/City Upgrade/Prefab Replacement Tool")]
    static void Open() => GetWindow<GtaKeralaCityAssetUpgradeWindow>("City Asset Upgrade");

    void OnGUI()
    {
        EditorGUILayout.HelpBox(
            "Assign imported 3D prefabs, select Veyrapuram City Generator, then replace matching building objects. " +
            "This tool does not edit player, vehicle, mission, NPC or UI scripts.",
            MessageType.Info);

        cityRoot = (Transform)EditorGUILayout.ObjectField("City Generator Root", cityRoot, typeof(Transform), true);
        if (GUILayout.Button("Use Selected Hierarchy Object") && Selection.activeTransform)
            cityRoot = Selection.activeTransform;

        EditorGUILayout.Space(8);
        foreach (Replacement item in replacements)
        {
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.LabelField(item.label, EditorStyles.boldLabel);
            item.prefab = (GameObject)EditorGUILayout.ObjectField("Prefab", item.prefab, typeof(GameObject), false);
            item.scale = EditorGUILayout.Vector3Field("Scale Multiplier", item.scale);
            EditorGUILayout.LabelField("Name match: " + string.Join(", ", item.nameHints), EditorStyles.wordWrappedMiniLabel);
            EditorGUILayout.EndVertical();
        }

        EditorGUILayout.Space(8);
        using (new EditorGUI.DisabledScope(!cityRoot || !HasAnyPrefab()))
        {
            if (GUILayout.Button("Replace Matching Building Objects", GUILayout.Height(34)))
                ReplaceObjects();
        }

        EditorGUILayout.HelpBox(
            "Only whole building objects are included. Road markings, kerbs, traffic systems, tree parts and gameplay objects are deliberately excluded. " +
            "Test one category first. Use Ctrl+Z to undo.",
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
        var targets = new List<Transform>();
        CollectChildren(cityRoot, targets);
        int replaced = 0;

        Undo.IncrementCurrentGroup();
        int group = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Upgrade Veyrapuram Buildings");

        foreach (Transform target in targets)
        {
            if (!target) continue;
            Replacement rule = FindRule(target.name);
            if (rule == null || !rule.prefab) continue;

            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(rule.prefab, target.parent);
            if (!instance) continue;

            Undo.RegisterCreatedObjectUndo(instance, "Create upgraded building");
            instance.name = target.name + " [Upgraded]";
            instance.transform.localPosition = target.localPosition;
            instance.transform.localRotation = target.localRotation;
            instance.transform.localScale = Vector3.Scale(target.localScale, rule.scale);

            Undo.DestroyObjectImmediate(target.gameObject);
            replaced++;
        }

        Undo.CollapseUndoOperations(group);
        EditorSceneManager.MarkSceneDirty(cityRoot.gameObject.scene);
        Debug.Log("GTA KERALA: replaced " + replaced + " building object(s). Inspect the scene before saving.");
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
