using UnityEngine;

public class EnemyGMovement : MonoBehaviour
{
    public CharacterStatsData characterStatsData;
    public float MoveSpeed => characterStatsData.BaseMoveSpeed;
    Rigidbody rigidenemy;
    private Transform playerTransform;
    void Awake()
    {
        PlayerMain player = FindFirstObjectByType<PlayerMain>();

        if (player != null)
        {
            playerTransform = player.transform;
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidenemy=GetComponent<Rigidbody>();
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (!playerTransform) return;
        if (playerTransform!= null)
        {
            Move();
        }
    }
    void Move()
    {
        Vector3 direction = (playerTransform.position - transform.position).normalized;
        direction.y = 0;
        Vector3 nextPosition = transform.position + direction * MoveSpeed * Time.fixedDeltaTime;
        
        rigidenemy.MovePosition(nextPosition);
        transform.LookAt(new Vector3(playerTransform.position.x, transform.position.y, playerTransform.position.z));
    }
}
