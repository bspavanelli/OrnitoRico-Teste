using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AutoClickManager : MonoBehaviour {
    public static event EventHandler<OnAutoClickChangeEventArgs> OnAutoClickChange;
    public class OnAutoClickChangeEventArgs : EventArgs {
        public bool isAutoClickOn;
    }

    [SerializeField] private Button checkboxAutoClicker;
    [SerializeField] private TMP_InputField inputAutoClicker;

    private float timerAutoClick;
    private int autoClickSpeed = 30;
    private float autoClicksMade = 0;
    private bool isAutoClickOn;

    private void Start() {
        inputAutoClicker.text = autoClickSpeed.ToString();
        isAutoClickOn = false;

        inputAutoClicker.onValueChanged.AddListener(HandleInputAutoClickerValueChange);
        checkboxAutoClicker.onClick.AddListener(HandleCheckboxClick);

        OnAutoClickChange?.Invoke(this, new OnAutoClickChangeEventArgs { isAutoClickOn = isAutoClickOn });
    }

    private void Update() {
        if (GameManager.Instance.State != GameManager.GameState.WaitingToStart) {
            HandleAutoClick();
        }
    }

    private void HandleAutoClick() {
        if (isAutoClickOn) {
            double coinsPerSecond = GameManager.Instance.gameData.clickerData.coinsPerClick * autoClickSpeed;
            double coinsThisTick = coinsPerSecond * Time.deltaTime;

            timerAutoClick += Time.deltaTime;
            autoClicksMade += autoClickSpeed * Time.deltaTime;

            CoinManager.Instance.AddCoins(coinsThisTick, true);
            GameManager.Instance.gameData.gameStatistics.coinsMadeWithAutoClicker += coinsThisTick;
            GameManager.Instance.gameData.gameStatistics.coinsMadeWithClicker += coinsThisTick;

            if (autoClicksMade >= 1) {
                ClickerController.Instance.AddOneClickPerSecond();
                GameManager.Instance.gameData.gameStatistics.autoClicks++;
                GameManager.Instance.gameData.gameStatistics.totalClicks++;
                // Ao invés de zerar, diminui 1, por conta da sobra ao adicionar Time.deltaTime
                // estava calculando o número de clicks errado ao zerar.
                autoClicksMade--;
            }

            if (timerAutoClick >= 1) {
                // Ao invés de zerar, diminui 1 segundo, por conta da sobra ao adicionar Time.deltaTime
                // estava calculando o número de clicks errado ao zerar.
                timerAutoClick--;
            }
        }
    }

    private void HandleInputAutoClickerValueChange(string value) {
        string onlyNumbers = "";

        foreach (char c in value) {
            if (char.IsDigit(c)) {
                onlyNumbers += c;
            }
        }

        if (string.IsNullOrEmpty(onlyNumbers)) {
            inputAutoClicker.text = "";
            autoClickSpeed = 0;
            checkboxAutoClicker.interactable = false;
            return;
        }

        if (int.TryParse(onlyNumbers, out int number)) {
            if (number > 99) {
                inputAutoClicker.text = "99";
            } else {
                inputAutoClicker.text = number.ToString();
            }
            autoClickSpeed = number;

            if (number == 0) {
                checkboxAutoClicker.interactable = false;
            } else {
                checkboxAutoClicker.interactable = true;
            }
        }
    }

    private void HandleCheckboxClick() {
        if (!isAutoClickOn && (inputAutoClicker.text == "0" || inputAutoClicker.text == "")) {
            return;
        }

        isAutoClickOn = !isAutoClickOn;
        OnAutoClickChange?.Invoke(this, new OnAutoClickChangeEventArgs { isAutoClickOn = isAutoClickOn });

        if (isAutoClickOn) {
            timerAutoClick = 0;
            inputAutoClicker.interactable = false;
        } else {
            inputAutoClicker.interactable = true;
        }
    }
}
