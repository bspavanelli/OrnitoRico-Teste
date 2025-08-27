using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class PassiveIncomeController : MonoBehaviour {
    public static event EventHandler OnOfflineProgressApplied;

    [SerializeField] private PassiveIncomeSO passiveIncomeSO;
    [SerializeField] private Button passiveIncomeUpgradeButton;

    private PassiveIncomeUI passiveIncomeUI;
    private PassiveIncome passiveIncome;
    private PassiveIncomeStatistics passiveIncomeStatistics;

    private void Start() {
        GameManager.Instance.OnGameStart += GameManager_OnGameStart;
        GameManager.OnOfflineProgressApply += GameManager_OnOfflineProgressApply;

        passiveIncomeUI = GetComponent<PassiveIncomeUI>();

        passiveIncomeUpgradeButton.onClick.AddListener(BuyUpgrade);
    }

    private void OnDestroy() {
        GameManager.Instance.OnGameStart -= GameManager_OnGameStart;
    }

    private void Update() {
        if (GameManager.Instance.State != GameManager.GameState.WaitingToStart) {
            if (passiveIncome.level > 0) {
                GenerateIncome();
            }
        }
    }

    private void GameManager_OnOfflineProgressApply(object sender, GameManager.OnOfflineProgressApplyEventArgs e) {
        double coins = (passiveIncomeSO.GetGainForLevel(passiveIncome.level) * e.offlineDuration);
        coins *= GameManager.Instance.gameData.offlineIncomeMultiplier;

        GameManager.Instance.offlineIncomePerSecond += passiveIncomeSO.GetGainForLevel(passiveIncome.level) * GameManager.Instance.gameData.offlineIncomeMultiplier;
        GameManager.Instance.offlineIncome += coins;
        CoinManager.Instance.AddCoins(coins);

        passiveIncomeStatistics.coinsMadeWithPassiveGenerator += coins;

        if (coins > 0)
            OnOfflineProgressApplied?.Invoke(this, EventArgs.Empty);

        if (coins > 0)
            Debug.Log($"Gerador {passiveIncomeSO.id} gerou um total de {coins} moedas por um tempo offline de {e.offlineDuration} segundos.");
    }

    private void GameManager_OnGameStart(object sender, System.EventArgs e) {
        passiveIncome = GameManager.Instance.gameData.passiveIncome.FirstOrDefault(x => x.id == passiveIncomeSO.id);
        passiveIncomeStatistics = GameManager.Instance.gameData.gameStatistics.passiveIncomeStatistics.FirstOrDefault(x => x.id == passiveIncomeSO.id);
    }

    private void BuyUpgrade() {
        if (GameManager.Instance.gameData.currentCoins >= passiveIncomeSO.GetCostForLevel(passiveIncome.level)) {
            BuyLevelAndSpendCoins(passiveIncomeSO.GetCostForLevel(passiveIncome.level));
            passiveIncomeUI.UpdateUI(passiveIncome.level);
            SaveManager.Instance.SaveGame();
        }
    }

    private void BuyLevelAndSpendCoins(double cost) {
        CoinManager.Instance.SpendCoins(cost);
        passiveIncome.level++;
    }

    private void GenerateIncome() {
        double coins = passiveIncomeSO.GetGainForLevel(passiveIncome.level) * Time.deltaTime;

        CoinManager.Instance.AddCoins(coins);

        passiveIncomeStatistics.coinsMadeWithPassiveGenerator += coins;
    }
}
