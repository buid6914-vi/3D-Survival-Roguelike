// --- Bullet.cs ---
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Bullet : MonoBehaviour
{
    public float Damage { get; private set; }

    [SerializeField] private float moveSpeed = 16f;
    [SerializeField] private float lifeTime = 2f;

    private Rigidbody rb;
    private PooledObject pooledObject;
    private float timer;
    private bool returned;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        pooledObject = GetComponent<PooledObject>();
    }

    private void OnEnable()
    {
        returned = false;
        timer = 0f;
    }

    private void OnDisable()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= lifeTime)
        {
            ReturnBullet();
        }
    }

    public void SetDamage(float amount) => Damage = amount;

    public void Launch(Vector3 direction)
    {
        rb.linearVelocity = direction.normalized * moveSpeed;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (returned || !other.CompareTag("Enemy")) return;

        if (other.TryGetComponent(out IDamageable target))
        {
            returned = true;
            target.TakeDamage(Damage, transform);
            ReturnBullet();
        }
    }

    private void ReturnBullet()
    {
        if (pooledObject != null) pooledObject.ReturnToPool();
        else Destroy(gameObject);
    }
}