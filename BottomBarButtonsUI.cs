using UnityEngine;
using UnityEngine.UI;

public class BottomBarButtonsUI : MonoBehaviour {
    private const string PASSIVE_INCOME_ANIMATION_BOOL = "isShowing";
    private const string CLICKER_UPGRADE_ANIMATION_BOOL = "isShowing";
    private const string PREMIUM_STORE_ANIMATION_BOOL = "isShowing";
    private const string SETTINGS_ANIMATION_BOOL = "isShowing";

    [SerializeField] private Button passiveIncomeButton;
    [SerializeField] private Button clickerUpgradeButton;
    [SerializeField] private Button premiumStoreButton;
    [SerializeField] private Button settingsButton;

    [SerializeField] private Animator passiveIncomeAnimator;
    [SerializeField] private Animator clickerUpgradeAnimator;
    [SerializeField] private Animator premiumStoreAnimator;
    [SerializeField] private Animator settingsAnimator;

    [SerializeField] private PassiveIncomeScrollViewUI passiveIncomeScrollViewUI;

    private bool isPassiveIncomeOpen;
    private bool isClickerUpgradeOpen;
    private bool isPremiumStoreOpen;
    private bool isSettingsOpen;

    private enum MenuType {
        PassiveIncome,
        ClickerUpgrade,
        PremiumStore,
        Settings
    }

    void Start() {
        isPassiveIncomeOpen = false;
        isClickerUpgradeOpen = false;
        isPremiumStoreOpen = false;
        isSettingsOpen = false;

        passiveIncomeButton.onClick.AddListener(() => {
            isPassiveIncomeOpen = !isPassiveIncomeOpen;
            ToggleOpenCloseUI(MenuType.PassiveIncome);
        });

        clickerUpgradeButton.onClick.AddListener(() => {
            isClickerUpgradeOpen = !isClickerUpgradeOpen;
            ToggleOpenCloseUI(MenuType.ClickerUpgrade);
        });

        premiumStoreButton.onClick.AddListener(() => {
            isPremiumStoreOpen = !isPremiumStoreOpen;
            ToggleOpenCloseUI(MenuType.PremiumStore);
        });

        settingsButton.onClick.AddListener(() => {
            isSettingsOpen = !isSettingsOpen;
            ToggleOpenCloseUI(MenuType.Settings);
        });
    }

    private void ToggleOpenCloseUI(MenuType type) {
        Animator animator;
        bool status;
        string animationBool;

        switch (type) {
            default:
            case MenuType.PassiveIncome:
                animator = passiveIncomeAnimator;
                status = isPassiveIncomeOpen;
                animationBool = PASSIVE_INCOME_ANIMATION_BOOL;
                break;
            case MenuType.ClickerUpgrade:
                animator = clickerUpgradeAnimator;
                status = isClickerUpgradeOpen;
                animationBool=CLICKER_UPGRADE_ANIMATION_BOOL;
                break;
            case MenuType.PremiumStore:
                animator = premiumStoreAnimator;
                status = isPremiumStoreOpen;
                animationBool = PREMIUM_STORE_ANIMATION_BOOL;
                break;
            case MenuType.Settings:
                animator = settingsAnimator;
                status = isSettingsOpen;
                animationBool = SETTINGS_ANIMATION_BOOL;
                break;
        }

        if (status) {
            CloseOtherMenuIfOpen(type);
        }

        animator.SetBool(animationBool, status);

        if (type == MenuType.PassiveIncome) {
            passiveIncomeScrollViewUI.ScrollToTop();
        }

        SetGameState(status);
    }

    private void SetGameState(bool menuState) {
        if (menuState) {
            GameManager.Instance.SetGameState(GameManager.GameState.InMenu);
        } else {
            GameManager.Instance.SetGameState(GameManager.GameState.GamePlaying);
        }
    }

    private void CloseOtherMenuIfOpen(MenuType type) {
        if (isPassiveIncomeOpen && type != MenuType.PassiveIncome) {
            passiveIncomeAnimator.SetBool(PASSIVE_INCOME_ANIMATION_BOOL, false);
            isPassiveIncomeOpen = false;
        }

        if (isClickerUpgradeOpen && type != MenuType.ClickerUpgrade) {
            clickerUpgradeAnimator.SetBool(CLICKER_UPGRADE_ANIMATION_BOOL, false);
            isClickerUpgradeOpen = false;
        }

        if (isPremiumStoreOpen && type != MenuType.PremiumStore) {
            premiumStoreAnimator.SetBool(PREMIUM_STORE_ANIMATION_BOOL, false);
            isPremiumStoreOpen = false;
        }

        if (isSettingsOpen && type != MenuType.Settings) {
            settingsAnimator.SetBool(SETTINGS_ANIMATION_BOOL, false);
            isSettingsOpen = false;
        }
    }
}
