using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OfflineProgressUI : MonoBehaviour {
    [SerializeField] private TextMeshProUGUI timeOfflineText;
    [SerializeField] private TextMeshProUGUI incomeMultiplierText;
    [SerializeField] private TextMeshProUGUI incomePerSecondText;
    [SerializeField] private TextMeshProUGUI totalIncomeText;

    [SerializeField] private Button okButton;

    void Start() {
        gameObject.SetActive(false);

        PassiveIncomeController.OnOfflineProgressApplied += PassiveIncomeController_OnOfflineProgressApplied;

        okButton.onClick.AddListener(OkButtonClick);
    }

    private void PassiveIncomeController_OnOfflineProgressApplied(object sender, System.EventArgs e) {
        Show();

        UpdateUI();
    }

    public void Show() {
        gameObject.SetActive(true);
        GameManager.Instance.SetGameState(GameManager.GameState.InMenu);
    }

    public void Hide() {
        gameObject.SetActive(false);
        GameManager.Instance.SetGameState(GameManager.GameState.GamePlaying);
    }

    public void OkButtonClick() {
        GameManager.Instance.offlineDuration = 0f;
        GameManager.Instance.offlineIncomePerSecond = 0f;
        GameManager.Instance.offlineIncome = 0f;

        gameObject.SetActive(false);
        GameManager.Instance.SetGameState(GameManager.GameState.GamePlaying);
    }

    public void UpdateUI() {
        timeOfflineText.text = $"{NumberFormatUtil.FormatTime(GameManager.Instance.offlineDuration)}";
        incomeMultiplierText.text = $"{(GameManager.Instance.gameData.offlineIncomeMultiplier * 100)}%";
        incomePerSecondText.text = NumberFormatUtil.FormatNumber(GameManager.Instance.offlineIncomePerSecond);
        totalIncomeText.text = NumberFormatUtil.FormatNumber(GameManager.Instance.offlineIncome);
    }
}
