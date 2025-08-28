using UnityEditor;
using UnityEngine;

[CreateAssetMenu(fileName = "PowerUpSO", menuName = "Scriptable Objects/PowerUpSO")]
public class PowerUpSO : ScriptableObject {
    public string powerUpName;

    public PowerUpType powerUpType;

    [Header("For Types: ClickMultiplier, PassiveMultiplier, InstantCoins")]
    public float multiplier;
    public float duration;

    [Header("For Type: PremiumCoin")]
    public float quantity;
}

[System.Serializable]
public enum PowerUpType {
    None,
    ClickMultiplier,
    PassiveMultiplier,
    InstantCoins,
    PremiumCoin
}

#if UNITY_EDITOR

[CustomEditor(typeof(PowerUpSO))]
public class PowerUpSOEditor : Editor {
    public override void OnInspectorGUI() {
        serializedObject.Update();

        PowerUpSO powerUpSO = (PowerUpSO)target;

        powerUpSO.powerUpName = EditorGUILayout.TextField("Power Up Name", powerUpSO.powerUpName);
        powerUpSO.powerUpType = (PowerUpType)EditorGUILayout.EnumPopup("Power Up Type", powerUpSO.powerUpType);

        EditorGUILayout.Space();

        switch (powerUpSO.powerUpType) {
            case PowerUpType.ClickMultiplier:
                powerUpSO.multiplier = EditorGUILayout.FloatField("Multiplier", powerUpSO.multiplier);
                powerUpSO.duration = EditorGUILayout.FloatField("Duration", powerUpSO.duration);
                break;
            case PowerUpType.PassiveMultiplier:
                powerUpSO.multiplier = EditorGUILayout.FloatField("Multiplier", powerUpSO.multiplier);
                powerUpSO.duration = EditorGUILayout.FloatField("Duration", powerUpSO.duration);
                break;
            case PowerUpType.InstantCoins:
                powerUpSO.multiplier = EditorGUILayout.FloatField("Multiplier", powerUpSO.multiplier);
                break;
            case PowerUpType.PremiumCoin:
                powerUpSO.quantity = EditorGUILayout.FloatField("Quantity", powerUpSO.quantity);
                break;
            default:
            case PowerUpType.None:
                break;
        }

        serializedObject.ApplyModifiedProperties();

        if (GUI.changed) {
            EditorUtility.SetDirty(target);
        }
    }
}

#endif