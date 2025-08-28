using System.Collections.Generic;
using UnityEngine;

public class CoinsGainPerClickAnimationPool : MonoBehaviour {
    [SerializeField] private GameObject prefab;
    [SerializeField] private Transform poolParent;

    [SerializeField] private int initialPoolSize = 30;

    private readonly Queue<GameObject> pool = new Queue<GameObject>();

    void Awake() {
        for (int i = 0; i < initialPoolSize; i++) {
            var go = Instantiate(prefab, poolParent);
            go.SetActive(false);

            var psChildren = go.GetComponentsInChildren<ParticleSystem>(true);
            pool.Enqueue(go);
        }
    }

    public GameObject GetFromPool() {
        if (pool.Count > 0) return pool.Dequeue();

        // Crescimento dinâmico
        var go = Instantiate(prefab, poolParent);
        go.SetActive(false);

        return go;
    }

    public void ReturnToPool(GameObject gameObject) {
        pool.Enqueue(gameObject);
    }
}
