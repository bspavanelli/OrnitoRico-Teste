using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CreateAssetMenu(fileName = "ClickerUpgrade", menuName = "Scriptable Objects/Clicker Upgrade")]
public class ClickerUpgradeSO : ScriptableObject {
    [Header("Name and Description")]
    public string clickerName;
    public string description;

    [Header("Clicker Level Data")]
    public List<ClickerLevelData> levelData = new List<ClickerLevelData>();
}

[Serializable]
public class ClickerLevelData {

    public int level;
    public double cost;
    public double gain;
}

#if UNITY_EDITOR

[CustomEditor(typeof(ClickerUpgradeSO))]
public class BuilderEditor : Editor {
    public override void OnInspectorGUI() {
        DrawDefaultInspector();

        ClickerUpgradeSO clickerUpgrade = (ClickerUpgradeSO)target;

        ClickerLevelData levelData = new ClickerLevelData();

        if (GUILayout.Button("Add Level")) {
            int nextLevel = clickerUpgrade.levelData.Count + 1;

            levelData.level = nextLevel;

            clickerUpgrade.levelData.Add(levelData);
        }
    }
}

#endif