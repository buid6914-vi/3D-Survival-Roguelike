using Unity.VisualScripting;
using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public ObjectPool objectPool;
    
    public float Damage { get; private set; } 

    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float lifeTime = 2f;
    private bool returned;

    private float timer;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        returned = false;
        timer = 0;
        
    }
    void Start()
    {
        GameObject poolObj = GameObject.Find("BulletEPool");
        if (poolObj != null)
        {
            objectPool = poolObj.GetComponent<ObjectPool>();
        }
    }
    private void Update()
    {
        
        timer += Time.deltaTime;

        if (timer > lifeTime)
        {
            objectPool.ReturnToPool(gameObject);
            timer = 0;
        }
    }
    public void SetDamage(float amount)
    {
        Damage = amount;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (returned)
            return;

        if (!other.CompareTag("Player"))
            return;
        
        

        IDamageable target = other.GetComponent<IDamageable>();
        if (target != null)
        {
            
            target.TakeDamage(Damage, transform);

        returned = true;
        objectPool.ReturnToPool(gameObject);
        }
    }
    public void Launch(Vector3 direction)
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.linearVelocity = direction.normalized * moveSpeed;
    }
}
