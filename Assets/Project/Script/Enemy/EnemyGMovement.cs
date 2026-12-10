// --- EnemyGMovement.cs ---
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyGMovement : MonoBehaviour
{
    public CharacterStatsData characterStatsData;
    public float MoveSpeed => characterStatsData.BaseMoveSpeed;

    private Rigidbody rb;
    private EnemyFeedback feedback;
    private Transform playerTransform;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        feedback = GetComponent<EnemyFeedback>();
    }

    private void Start()
    {
        if (GameManager.Instance != null)
            playerTransform = GameManager.Instance.PlayerTransform;
    }

    private void FixedUpdate()
    {
        if (playerTransform == null) return;
        if (feedback != null && feedback.IsKnockedBack) return;

        Vector3 direction = playerTransform.position - rb.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.001f) return;

        Vector3 dirNormalized = direction.normalized;
        rb.MovePosition(rb.position + dirNormalized * (MoveSpeed * Time.fixedDeltaTime));
        rb.MoveRotation(Quaternion.LookRotation(dirNormalized));
    }
}