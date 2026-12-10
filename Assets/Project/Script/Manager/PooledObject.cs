// --- PooledObject.cs (Tạo file mới gắn tự động lên mọi Prefab trong Pool) ---
using UnityEngine;

public class PooledObject : MonoBehaviour
{
    public ObjectPool OwnerPool { get; set; }
    public bool IsInPool { get; set; }

    public void ReturnToPool()
    {
        if (OwnerPool != null)
        {
            OwnerPool.ReturnToPool(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}