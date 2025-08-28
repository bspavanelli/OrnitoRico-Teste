using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PassiveIncomeUI : MonoBehaviour {
    private readonly int[] levelThresholds = { 1, 5, 10, 25, 50, 100 };

    [SerializeField] private PassiveIncomeSO passiveIncomeSO;

    [SerializeField] private Image incomeImage;
    [SerializeField] private TextMeshProUGUI incomeName;
    [SerializeField] private TextMeshProUGUI incomeDescription;
    [SerializeField] private TextMeshProUGUI currentPassiveIncome;
    [SerializeField] private TextMeshProUGUI passiveIncomePerLevel;
    [SerializeField] private TextMeshProUGUI upgradeCost;
    [SerializeField] private TextMeshProUGUI sliderText;

    [SerializeField] private Button passiveIncomeUpgradeButton;

    [SerializeField] private Slider slider;

    private PassiveIncome passiveIncome;

    private void Start() {
        CoinManager.OnCoinChange += CoinManager_OnCoinChange;
        GameManager.Instance.OnGameStart += GameManager_OnGameStart;
    }
    private void OnDestroy() {
        CoinManager.OnCoinChange -= CoinManager_OnCoinChange;
        GameManager.Instance.OnGameStart -= GameManager_OnGameStart;
    }

    private void GameManager_OnGameStart(object sender, System.EventArgs e) {
        GameManager.Instance.gameData = GameManager.Instance.gameData;
        passiveIncome = GameManager.Instance.gameData.passiveIncome.FirstOrDefault(x => x.id == passiveIncomeSO.id);

        incomeImage.sprite = passiveIncomeSO.sprite;
        incomeName.text = passiveIncomeSO.name;
        incomeDescription.text = passiveIncomeSO.description;

        UpdateUI(passiveIncome.level);
    }

    private void CoinManager_OnCoinChange(object sender, System.EventArgs e) {
        if (passiveIncome == null) return;

        UpdateButton(passiveIncome.level + 1);
    }

    public void UpdateUI(int level) {
        if (level == 0) {
            currentPassiveIncome.text = "";
        } else {
            currentPassiveIncome.text = $"{NumberFormatUtil.FormatNumber(passiveIncomeSO.GetGainForLevel(level))}/sec";
        }

        passiveIncomePerLevel.text = $"+{NumberFormatUtil.FormatNumber(passiveIncomeSO.baseGain)}/sec";
        upgradeCost.text = $"{NumberFormatUtil.FormatNumber(passiveIncomeSO.GetCostForLevel(level + 1))}";

        HandleSliderUI(level);

        UpdateButton(level);
    }

    private void UpdateButton(int level) {

        if (GameManager.Instance.gameData.currentCoins >= passiveIncomeSO.GetCostForLevel(level)) {
            passiveIncomeUpgradeButton.interactable = true;
            return;
        }

        passiveIncomeUpgradeButton.interactable = false;
    }

    private void HandleSliderUI(int level) {
        if (level == 0) {
            UpdateSlider(0f, 1, level);
            return;
        }

        int nextThreshold = levelThresholds.FirstOrDefault(t => level < t);

        if (nextThreshold == 0) {
            UpdateSlider(1f, 0, level);
        } else {
            float progress = (float)level / nextThreshold;
            UpdateSlider(progress, nextThreshold, level);
        }
    }

    private void UpdateSlider(float value, int next, int current) {
        slider.value = value;
        sliderText.text = next == 0
            ? $"{current}"
            : $"{current} / {next}";
    }
}
