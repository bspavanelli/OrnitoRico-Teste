using System.Collections.Generic;
using UnityEngine;

public class ClickAnimationPool : MonoBehaviour {
    [SerializeField] private GameObject prefab;
    [SerializeField] private Transform poolParent;
    [SerializeField] private int initialPoolSize = 20;

    // Em vez de guardar um único ParticleSystem, guardamos o GO raiz + todos os PS filhos
    public struct PooledClickAnimation {
        public GameObject root;
        public Transform transform;
        public ParticleSystem[] systems;
    }

    private readonly Queue<PooledClickAnimation> pool = new Queue<PooledClickAnimation>();

    void Awake() {
        for (int i = 0; i < initialPoolSize; i++) {
            var go = Instantiate(prefab, poolParent);
            go.SetActive(false);

            var psChildren = go.GetComponentsInChildren<ParticleSystem>(true);
            pool.Enqueue(new PooledClickAnimation {
                root = go,
                transform = go.transform,
                systems = psChildren
            });
        }
    }

    public PooledClickAnimation GetFromPool() {
        if (pool.Count > 0) return pool.Dequeue();

        // Crescimento dinâmico
        var go = Instantiate(prefab, poolParent);
        go.SetActive(false);

        return new PooledClickAnimation {
            root = go,
            transform = go.transform,
            systems = go.GetComponentsInChildren<ParticleSystem>(true)
        };
    }

    public void ReturnToPool(PooledClickAnimation pooled) {
        pool.Enqueue(pooled);
    }
}
