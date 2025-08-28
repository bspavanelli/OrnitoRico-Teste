using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ClickerUpgradeMenuUI : MonoBehaviour {
    [SerializeField] private ClickerUpgradeSO clickerUpgradeSO;

    [SerializeField] private TextMeshProUGUI clickerName;
    [SerializeField] private TextMeshProUGUI clickerCurrentLevelGain;
    [SerializeField] private TextMeshProUGUI clickerNextLevelGain;

    [SerializeField] private TextMeshProUGUI clickerCostText;
    [SerializeField] private Button clickerUpgradeButton;

    [SerializeField] private GameObject autoClickerCheckImage;

    private int currentLevel;
    private int nextLevel;

    private void Start() {
        ClickerController.OnBuyClickerUpgrade += ClickerController_OnBuyClickerUpgrade;
        AutoClickManager.OnAutoClickChange += AutoClickManager_OnAutoClickChange;
        CoinManager.OnCoinChange += GameManager_OnCoinChange;
    }

    private void OnDestroy() {
        ClickerController.OnBuyClickerUpgrade -= ClickerController_OnBuyClickerUpgrade;
        AutoClickManager.OnAutoClickChange -= AutoClickManager_OnAutoClickChange;
        CoinManager.OnCoinChange -= GameManager_OnCoinChange;
    }

    private void AutoClickManager_OnAutoClickChange(object sender, AutoClickManager.OnAutoClickChangeEventArgs e) {
        autoClickerCheckImage.SetActive(e.isAutoClickOn);
    }

    private void ClickerController_OnBuyClickerUpgrade(object sender, ClickerController.OnBuyClickerUpgradeEventArgs e) {
        currentLevel = e.level;
        nextLevel = e.level + 1;

        clickerName.text = $"{clickerUpgradeSO.clickerName} lvl. {currentLevel}";

        // Atualiza os valores do level atual
        if (TryGetLevelValues(currentLevel, out double cost, out double gain)) {
            clickerCurrentLevelGain.text = $"{NumberFormatUtil.FormatNumber(gain)}/toque";
        }
        // Atualiza os valores do próximo level
        if (TryGetLevelValues(nextLevel, out cost, out gain)) {
            clickerNextLevelGain.text = $"{NumberFormatUtil.FormatNumber(gain)}/toque";
            clickerCostText.text = $"{NumberFormatUtil.FormatNumber(cost)}";
        } else {
            clickerNextLevelGain.text = "-";
            clickerCostText.text = "-";
        }
        UpdateButtonUI();
    }

    private void GameManager_OnCoinChange(object sender, System.EventArgs e) {
        UpdateButtonUI();
    }

    private void UpdateButtonUI() {
        if (TryGetLevelValues(nextLevel, out double cost, out double gain)) {
            if (GameManager.Instance.gameData.currentCoins >= cost) {
                clickerUpgradeButton.interactable = true;
                return;
            }
        }        
        clickerUpgradeButton.interactable = false;
    }

    private bool TryGetLevelValues(int level, out double cost, out double gain) {
        ClickerLevelData data = clickerUpgradeSO.levelData.FirstOrDefault(x => x.level == level);

        if (data != null) {
            cost = data.cost;
            gain = data.gain;
            return true;
        }

        cost = 0;
        gain = 0;
        return false;
    }
}
