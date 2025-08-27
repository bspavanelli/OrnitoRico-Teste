using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputController : MonoBehaviour {
    [SerializeField] private GameObject background;

    void Update() {
        CheckClick();
    }

    private void CheckClick() {
        if (GameManager.Instance.State != GameManager.GameState.GamePlaying)
            return;

        Vector2 worldPos = Vector2.zero;
        bool isClicked = false;

        // Handles mouse click
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) {
            Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
            worldPos = Camera.main.ScreenToWorldPoint(mouseScreenPos);
            isClicked = true;
        }

        // Handles touch (Mobile)
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame) {
            Vector2 touchScreenPos = Touchscreen.current.position.ReadValue();
            worldPos = Camera.main.ScreenToWorldPoint(touchScreenPos);
            isClicked = true;
        }

        if (isClicked) {
            RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero);

            if (hit.collider != null && hit.collider.gameObject == background) {
                ClickerController.Instance.Click();
            }
        }
    }
}
