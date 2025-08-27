using TMPro;
using UnityEngine;

public class TopBarClickUI : MonoBehaviour
{
    [SerializeField] private GameObject clicksPerSecondUI;
    [SerializeField] private TextMeshProUGUI clicksPerSecondText;

    private void Start() {
        clicksPerSecondUI.SetActive(false);

        ClickerController.OnClicksPerSecondUpdate += ClickerController_OnClicksPerSecondUpdate;
    }

    private void OnDestroy() {
        ClickerController.OnClicksPerSecondUpdate -= ClickerController_OnClicksPerSecondUpdate;
    }

    private void ClickerController_OnClicksPerSecondUpdate(object sender, ClickerController.OnClicksPerSecondUpdateEventArgs e) {
        if (e.clicksPerSecond > 0) {
            clicksPerSecondUI.SetActive(true);
            clicksPerSecondText.text = NumberFormatUtil.FormatNumber(e.clicksPerSecond);
        } else {
            clicksPerSecondUI.SetActive(false);
        }
    }
}
