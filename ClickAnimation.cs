using System;
using System.Collections;
using TMPro;
using UnityEngine;
using static ClickAnimationPool;

public class ClickAnimation : MonoBehaviour {
    [SerializeField] private ClickAnimationPool clickAnimationPool;
    [SerializeField] private CoinsGainPerClickAnimationPool coinGainAnimationPool;

    [SerializeField] private Transform coinAnimationFinalPosition;

    #region Inicializadores

    private void Start() {
        ClickerController.OnClick += ClickerController_OnClick;
    }

    private void OnDestroy() {
        ClickerController.OnClick -= ClickerController_OnClick;
    }

    #endregion

    private void ClickerController_OnClick(object sender, EventArgs e) {
        Vector3 worldPos = GetAnimationInitialPosition();

        PlayClickAnimation(worldPos, new Vector3(0, 1, 0));
        ShowClickGain(worldPos);
    }

    private Vector3 GetAnimationInitialPosition() {
        float minPosX = -2.66f;
        float maxPosX = 2.15f;

        float minPosY;
        float maxPosY;

        float posX = UnityEngine.Random.Range(minPosX, maxPosX);
        float posY;

        if (posX >= 1.65f && posX <= 2.15f) {
            minPosY = -3.75f;
            maxPosY = -3.30f;
        } else {
            if (posX >= 0.52f) {
                minPosY = -3.90f;
                maxPosY = -2.96f;
            } else {
                if (posX >= -1.0f) {
                    minPosY = -3.95f;
                    maxPosY = -2.60f;
                } else {
                    minPosY = -3.95f;
                    maxPosY = -2.15f;
                }
            }
        }

        posY = UnityEngine.Random.Range(minPosY, maxPosY);

        return new Vector3(posX, posY, 0);
    }

    public void PlayClickAnimation(Vector3 worldPos, Vector3 surfaceNormal) {
        var clickAnimation = clickAnimationPool.GetFromPool();

        // 2D: posiciona e orienta no plano XY
        clickAnimation.transform.position = worldPos + surfaceNormal.normalized * 0.01f;
        float angle = Mathf.Atan2(surfaceNormal.y, surfaceNormal.x) * Mathf.Rad2Deg - 90f;
        clickAnimation.transform.rotation = Quaternion.Euler(0, 0, angle);

        clickAnimation.root.SetActive(true);

        // Garante estado limpo e toca TODOS os PS filhos
        foreach (ParticleSystem ps in clickAnimation.systems) {
            if (ps == null) continue;
            ps.Clear(true);
            ps.Play(true);
        }

        StartCoroutine(ReturnWhenDone(clickAnimation));
    }
    private void ShowClickGain(Vector3 worldPos) {
        GameObject go = coinGainAnimationPool.GetFromPool();

        go.transform.position = worldPos;
        go.transform.rotation = Quaternion.Euler(0, 0, 0);

        go.GetComponentInChildren<TextMeshProUGUI>().text = NumberFormatUtil.FormatNumber(GameManager.Instance.gameData.clickerData.coinsPerClick);

        go.SetActive(true);

        StartCoroutine(AnimateClickGain(go));
    }

    #region IEnumerators

    private IEnumerator AnimateClickGain(GameObject go) {
        Animator anim = go.GetComponentInChildren<Animator>();

        anim.SetTrigger("Animate");

        yield return new WaitForSeconds(1);

        go.SetActive(false);
        coinGainAnimationPool.ReturnToPool(go);
    }

    private IEnumerator ReturnWhenDone(PooledClickAnimation clickAnimation) {
        // Espera até TODOS os PS filhos terminarem
        bool anyAlive = true;
        while (anyAlive) {
            anyAlive = false;
            foreach (ParticleSystem ps in clickAnimation.systems) {
                if (ps != null && ps.IsAlive(true)) {
                    anyAlive = true;
                    break;
                }
            }
            yield return null;
        }

        clickAnimation.root.SetActive(false);
        clickAnimationPool.ReturnToPool(clickAnimation);
    }

    #endregion
}
