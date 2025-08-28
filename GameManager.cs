
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour {
    public static GameManager Instance { get; private set; }
    public enum GameState {
        WaitingToStart,
        GamePlaying,
        InMenu
    }

    public event EventHandler OnGameStart;

    public static event EventHandler<OnOfflineProgressApplyEventArgs> OnOfflineProgressApply;
    public class OnOfflineProgressApplyEventArgs : EventArgs {
        public double offlineDuration;
    }

    public GameState State { get; private set; }

    public List<PassiveIncomeSO> passiveIncomeSO;
    public double offlineIncome;
    public double offlineDuration;
    public double offlineIncomePerSecond;
    
    [Header("GameData")]
    public GameData gameData;

    private void Awake() {
        if (Instance != null) {
            Debug.LogError("There is more than one GameManager Instance");
        }

        Instance = this;

        State = GameState.WaitingToStart;

        if (gameData == null) {
            gameData = new GameData();
        }
    }

    private void Start() {
        StartCoroutine(StartGameAfterEndOfFrame());
    }

    private IEnumerator StartGameAfterEndOfFrame() {
        yield return new WaitForEndOfFrame();

        SaveManager.Instance.LoadGame();
        StartGame();

        yield return new WaitForEndOfFrame();

        ApplyOfflineProgress();
    }

    public void StartGame() {
        State = GameState.GamePlaying;
        OnGameStart?.Invoke(this, EventArgs.Empty);
    }

    public void SetGameState(GameState state) {
        State = state;
    }

    public double GetCoinsPerSecondFromPassiveIncome() {
        double totalPassiveIncome = 0;

        foreach (PassiveIncome passiveIncome in gameData.passiveIncome) {
            foreach (PassiveIncomeSO item in passiveIncomeSO) {
                if (item.id == passiveIncome.id) {
                    totalPassiveIncome += item.GetGainForLevel(passiveIncome.level);
                    break;
                }
            }
        }

        return totalPassiveIncome;
    }

    public void ApplyOfflineProgress() {
        if (GameManager.Instance.gameData.saveTime == "")
            return;

        offlineIncome = 0f;

        DateTime lastTime = DateUtil.StringToDateTime(GameManager.Instance.gameData.saveTime);
        DateTime now = DateTime.UtcNow;

        double totalSecondsOffline = (now - lastTime).TotalSeconds;

        if (totalSecondsOffline <= 0)
            return;

        double maxSeconds = GameManager.Instance.gameData.maxOfflineHours * 3600;
        offlineDuration = Mathf.Min((float)totalSecondsOffline, (float)maxSeconds);

        OnOfflineProgressApply?.Invoke(this, new OnOfflineProgressApplyEventArgs { offlineDuration = offlineDuration });
    }
}
