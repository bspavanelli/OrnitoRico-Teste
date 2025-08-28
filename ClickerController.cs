using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using static AutoClickManager;

public class ClickerController : MonoBehaviour {
    public static ClickerController Instance { get; private set; }

    #region EVENTS

    public static event EventHandler<OnBuyClickerUpgradeEventArgs> OnBuyClickerUpgrade;
    public class OnBuyClickerUpgradeEventArgs : EventArgs {
        public int level;
    }

    public static event EventHandler<OnClicksPerSecondUpdateEventArgs> OnClicksPerSecondUpdate;
    public class OnClicksPerSecondUpdateEventArgs : EventArgs {
        public int clicksPerSecond;
    }

    public static event EventHandler OnClick;

    #endregion

    [SerializeField] private ClickerUpgradeSO clickerUpgradeSO;
    [SerializeField] private Button clickerUpgradeButton;

    private int clicksPerSecond;
    private float timerClicksPerSecond;

    private void Awake() {
        if (Instance != null) {
            Debug.LogError("There is more than one ClickerController Instance");
        }
        Instance = this;
    }

    private void Start() {
        GameManager.Instance.OnGameStart += GameManager_OnGameStart;
        clicksPerSecond = 0;
        timerClicksPerSecond = 0;

        clickerUpgradeButton.onClick.AddListener(LevelUpClickerUpgrade);
    }

    private void OnDestroy() {
        GameManager.Instance.OnGameStart -= GameManager_OnGameStart;
    }

    private void Update() {
        if (GameManager.Instance.State != GameManager.GameState.WaitingToStart) {
            timerClicksPerSecond += Time.deltaTime;

            if (timerClicksPerSecond >= 1f) {
                OnClicksPerSecondUpdate?.Invoke(this, new OnClicksPerSecondUpdateEventArgs { clicksPerSecond = clicksPerSecond });
                clicksPerSecond = 0;
                timerClicksPerSecond = 0;
            }

        }
    }

    private void GameManager_OnGameStart(object sender, EventArgs e) {
        if (GameManager.Instance.gameData.clickerData.level == 0) {
            BuyLevelAndSpendCoins(0);
            SetNewLevelGain();
        }
        OnBuyClickerUpgrade?.Invoke(this, new OnBuyClickerUpgradeEventArgs { level = GameManager.Instance.gameData.clickerData.level });
    }

    public void Click() {
        clicksPerSecond++;
        GameManager.Instance.gameData.gameStatistics.totalClicks++;
        GameManager.Instance.gameData.gameStatistics.manualClicks++;

        GameManager.Instance.gameData.gameStatistics.coinsMadeWithManualClicker += GameManager.Instance.gameData.clickerData.coinsPerClick;
        GameManager.Instance.gameData.gameStatistics.coinsMadeWithClicker += GameManager.Instance.gameData.clickerData.coinsPerClick;

        CoinManager.Instance.AddCoins(GameManager.Instance.gameData.clickerData.coinsPerClick, true);

        OnClick?.Invoke(this, EventArgs.Empty);
    }

    private void LevelUpClickerUpgrade() {
        int nextLevel = GameManager.Instance.gameData.clickerData.level + 1;
        double nextLevelCost = clickerUpgradeSO.levelData.FirstOrDefault(x => x.level == nextLevel).cost;

        if (GameManager.Instance.gameData.currentCoins >= nextLevelCost) {
            BuyLevelAndSpendCoins(nextLevelCost);
            SetNewLevelGain();
            SaveManager.Instance.SaveGame();

            OnBuyClickerUpgrade?.Invoke(this, new OnBuyClickerUpgradeEventArgs { level = GameManager.Instance.gameData.clickerData.level });
        }
    }

    private void BuyLevelAndSpendCoins(double cost) {
        CoinManager.Instance.SpendCoins(cost);
        GameManager.Instance.gameData.clickerData.level++;
    }

    private void SetNewLevelGain() {
        double newGain = clickerUpgradeSO.levelData.FirstOrDefault(x => x.level == GameManager.Instance.gameData.clickerData.level).gain;
        SetCoinsPerClick(newGain);
    }

    public void SetCoinsPerClick(double value) {
        GameManager.Instance.gameData.clickerData.coinsPerClick = value;
    }

    public void AddOneClickPerSecond() {
        clicksPerSecond += 1;
        OnClick?.Invoke(this, EventArgs.Empty);
    }
}
