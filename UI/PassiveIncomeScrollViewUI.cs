using UnityEngine;

public class PassiveIncomeScrollViewUI : MonoBehaviour {
    [SerializeField] private GameObject passiveIncomeList;

    public void ScrollToTop() {
        passiveIncomeList.transform.position = new Vector3(0, 0, 0);
    }
}
