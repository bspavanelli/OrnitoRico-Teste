using System.Collections.Generic;
using Unity.VisualScripting;

[System.Serializable]
public class GameData {
    public double currentCoins;

    public string saveTime;
    public int maxOfflineHours;
    public float offlineIncomeMultiplier;

    public ClickerData clickerData = new();

    public GameStatistics gameStatistics = new();

    public List<PassiveIncome> passiveIncome = new();
}
[System.Serializable]
public class GameStatistics {
    public double totalCoins;

    public double coinsMadeWithClicker;
    public double coinsMadeWithManualClicker;
    public double coinsMadeWithAutoClicker;

    public double totalClicks;
    public double manualClicks;
    public double autoClicks;

    public List<PassiveIncomeStatistics> passiveIncomeStatistics = new();

}
[System.Serializable]
public class ClickerData {
    public int level;
    public double coinsPerClick;
}
[System.Serializable]
public class PassiveIncome {
    public int id;
    public int level;

    public PassiveIncome(int id) {
        this.id = id;
    }
}

[System.Serializable]
public class PassiveIncomeStatistics {
    public int id;
    public double coinsMadeWithPassiveGenerator;

    public PassiveIncomeStatistics(int id) {
        this.id = id;
    }
}