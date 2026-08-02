using UnityEngine;
using System.Collections;

public class RangedEnemyAI : MonoBehaviour
{
    public CharacterStatsData characterStatsData;
    public float MoveSpeed => characterStatsData.BaseMoveSpeed;
    
    private Rigidbody rigidenemy;
    private Transform playerTransform;
    private float stopDistance = 6f;
    public float damage;
    
    public EnemyFeedback enemyFeedback;
    public ObjectPool objectPool;
    [SerializeField] private Transform firePoint;   
    [SerializeField] private float fireRate = 2f; 
    [SerializeField] private GameObject bulletPrefab;

    private float fireTimer;

    void Awake()
    {
        PlayerMain playerMain = FindFirstObjectByType<PlayerMain>();
        if (playerMain != null)
        {
            playerTransform = playerMain.transform;
        }
    }

    void Start()
    {
        rigidenemy = GetComponent<Rigidbody>();
        damage = characterStatsData.BaseDamage;
        GameObject poolObj = GameObject.Find("BulletEPool");
        if (poolObj != null)
        {
            objectPool = poolObj.GetComponent<ObjectPool>();
        }
        if (objectPool != null)
        {
            objectPool.InitPool(bulletPrefab);
        }
        
    }

    void FixedUpdate()
    {
        if (playerTransform == null) return;

        MoveAndShoot();
    }

    void MoveAndShoot()
    {
        if (enemyFeedback.isKnockedBack) return; 

        float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);
        
        Vector3 direction = (playerTransform.position - transform.position).normalized;
        direction.y = 0;
        
        Vector3 nextPosition = transform.position + direction * MoveSpeed * Time.fixedDeltaTime;

        if (distanceToPlayer < stopDistance)
        {
            nextPosition = transform.position; 

            fireTimer += Time.fixedDeltaTime;
            if (fireTimer >= fireRate)
            {
                Fire();
                fireTimer = 0;
            }
        }
        else
        {
            fireTimer = 0; 
        }

        rigidenemy.MovePosition(nextPosition);
        transform.LookAt(new Vector3(playerTransform.position.x, transform.position.y, playerTransform.position.z));
    }
    
    public void Fire()
    {
        GameObject ebullet = objectPool.Get();
        if (ebullet == null) return;

        EnemyBullet ebulletScript = ebullet.GetComponent<EnemyBullet>();
        if (ebulletScript != null)
        {
            ebulletScript.SetDamage(damage); 
            ebulletScript.objectPool = this.objectPool;
        }

        ebullet.transform.position = firePoint.position;
        Vector3 shootDirection = (playerTransform.position - firePoint.position).normalized;
        shootDirection.y = 0; 
        ebullet.transform.forward = shootDirection;
        ebulletScript.Launch(shootDirection);
    }
}