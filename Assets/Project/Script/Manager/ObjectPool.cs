// --- ObjectPool.cs ---
using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    [SerializeField] private GameObject defaultPrefab;
    [SerializeField] private int initialAmount = 30;
    [SerializeField] private bool autoExpand = true;

    private readonly Queue<GameObject> poolQueue = new Queue<GameObject>();
    private GameObject cachedPrefab;
    private bool isInitialized;

    private void Awake()
    {
        if (defaultPrefab != null && !isInitialized)
        {
            InitPool(defaultPrefab);
        }
    }

    public void InitPool(GameObject prefab)
    {
        // Chống khởi tạo trùng lặp khi nhiều quái cùng gọi
        if (isInitialized || prefab == null) return;

        cachedPrefab = prefab;
        isInitialized = true;

        for (int i = 0; i < initialAmount; i++)
        {
            CreateNewInstance();
        }
    }

    private GameObject CreateNewInstance()
    {
        GameObject obj = Instantiate(cachedPrefab, transform);
        if (!obj.TryGetComponent(out PooledObject pooled))
        {
            pooled = obj.AddComponent<PooledObject>();
        }
        pooled.OwnerPool = this;
        pooled.IsInPool = true;

        obj.SetActive(false);
        poolQueue.Enqueue(obj);
        return obj;
    }

    public GameObject Get()
    {
        if (poolQueue.Count == 0)
        {
            if (!autoExpand || cachedPrefab == null) return null;
            CreateNewInstance();
        }

        GameObject obj = poolQueue.Dequeue();
        if (obj.TryGetComponent(out PooledObject pooled))
        {
            pooled.IsInPool = false;
        }

        obj.SetActive(true);
        return obj;
    }

    public void ReturnToPool(GameObject obj)
    {
        if (obj == null) return;

        // Chặn lỗi trả 1 object vào Queue 2 lần
        if (obj.TryGetComponent(out PooledObject pooled))
        {
            if (pooled.IsInPool) return;
            pooled.IsInPool = true;
        }

        obj.SetActive(false);
        poolQueue.Enqueue(obj);
    }
}