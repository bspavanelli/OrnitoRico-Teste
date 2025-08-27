using TMPro;
using UnityEngine;

public class TopBarCoinsUI : MonoBehaviour {
    [SerializeField] private TextMeshProUGUI totalCoinsText;
    [SerializeField] private TextMeshProUGUI coinsPerSecondText;

    void Start() {
        CoinManager.OnCoinChange += CoinManager_OnCoinChange;
        CoinManager.OnTotalCoinsPerSecondUpdate += CoinManager_OnTotalCoinsPerSecondUpdate;

        totalCoinsText.text = "0";
        coinsPerSecondText.text = "0/second";
    }

    private void OnDestroy() {
        CoinManager.OnCoinChange -= CoinManager_OnCoinChange;
        CoinManager.OnTotalCoinsPerSecondUpdate -= CoinManager_OnTotalCoinsPerSecondUpdate;
    }

    private void CoinManager_OnTotalCoinsPerSecondUpdate(object sender, CoinManager.OnTotalCoinsPerSecondUpdateEventArgs e) {
        coinsPerSecondText.text = $"{NumberFormatUtil.FormatNumber(e.totalCoinsPerSecond)}/second";
    }

    private void CoinManager_OnCoinChange(object sender, System.EventArgs e) {
        totalCoinsText.text = NumberFormatUtil.FormatNumber(GameManager.Instance.gameData.currentCoins);
    }
}
