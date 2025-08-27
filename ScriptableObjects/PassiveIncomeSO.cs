using System;
using System.Runtime.CompilerServices;
using UnityEditor;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

[CreateAssetMenu(fileName = "PassiveIncome", menuName = "Scriptable Objects/Passive Income")]
public class PassiveIncomeSO : ScriptableObject {
    public int id;

    [Header("Name, Description and Sprite")]
    public new string name;
    public string description;
    public Sprite sprite;

    [Header("Initial Cost and Gain")]
    public double baseCost;
    public double baseGain;

    [Header("Cost multiplier, lowest cost multiplier and decayment rate")]
    public float baseCostRate = 1.29f;
    public float lowestCostRate = 1.08f;
    public float decayRate = 0.0108f;

    public double GetCostForLevel(int level) {
        if (level == 1) return baseCost;
        
        double cost = baseCost;

        for (int i = 2; i <= level; i++) {
            cost = Math.Ceiling(cost * GetCostRateForLevel(i));
        }
        return cost;
    }
    public double GetGainForLevel(int level) {
        return baseGain * level;
    }

    private float GetCostRateForLevel(int level) {
        if (baseCostRate - ((level - 2) * decayRate) < lowestCostRate) {
            return lowestCostRate;
        } else {
            return baseCostRate - ((level - 2) * decayRate);
        }
    }
}