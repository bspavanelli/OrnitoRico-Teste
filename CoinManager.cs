using System;
using UnityEngine;

public class CoinManager : MonoBehaviour {
    public static CoinManager Instance { get; private set; }

    public static event EventHandler OnCoinChange;

    public static event EventHandler<OnTotalCoinsPerSecondUpdateEventArgs> OnTotalCoinsPerSecondUpdate;
    public class OnTotalCoinsPerSecondUpdateEventArgs : EventArgs {
        public double totalCoinsPerSecond;
    }

    private double totalCoinsPerSecond;
    private double timerTotalCoinsPerSecond;

    private void Awake() {
        if (Instance != null) {
            Debug.LogError("There is more than one CoinManager Instance");
        }
        Instance = this;

        totalCoinsPerSecond = 0;
        timerTotalCoinsPerSecond = 0;
    }

    private void Update() {
        if (GameManager.Instance.State != GameManager.GameState.WaitingToStart) {
            timerTotalCoinsPerSecond += Time.deltaTime;

            if (timerTotalCoinsPerSecond >= 1) {
                double totalThisSecond = GameManager.Instance.GetCoinsPerSecondFromPassiveIncome() + totalCoinsPerSecond;

                OnTotalCoinsPerSecondUpdate?.Invoke(this, new OnTotalCoinsPerSecondUpdateEventArgs { totalCoinsPerSecond = totalThisSecond });

                totalCoinsPerSecond = 0;
                timerTotalCoinsPerSecond = 0;
            }
        }
    }

    public void AddCoins(double coins, bool isClicker = false) {
        GameManager.Instance.gameData.currentCoins += coins;
        GameManager.Instance.gameData.gameStatistics.totalCoins += coins;
        if (isClicker) {
            totalCoinsPerSecond += coins;
        }
        OnCoinChange?.Invoke(this, EventArgs.Empty);
    }

    public void SpendCoins(double coins) {
        GameManager.Instance.gameData.currentCoins -= coins;

        OnCoinChange?.Invoke(this, EventArgs.Empty);
    }
}
