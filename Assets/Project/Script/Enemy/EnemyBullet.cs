// --- EnemyBullet.cs ---
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyBullet : MonoBehaviour
{
    public float Damage { get; private set; }

    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float lifeTime = 2.5f;

    private Rigidbody rb;
    private PooledObject pooledObject;
    private float timer;
    private bool hasHit;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        pooledObject = GetComponent<PooledObject>();
    }

    private void OnEnable()
    {
        hasHit = false;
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
        if (hasHit || !other.CompareTag("Player")) return;

        if (other.TryGetComponent(out IDamageable target))
        {
            hasHit = true;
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