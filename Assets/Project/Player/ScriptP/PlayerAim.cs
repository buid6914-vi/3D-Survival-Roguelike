using UnityEngine;

public class PlayerAim : MonoBehaviour
{
    [Header("Aim Settings")]
    [SerializeField] private float rotationSpeed = 18f;
    [SerializeField] private float autoAimRadius = 12f;
    [SerializeField] private LayerMask enemyMask;
    [SerializeField] private float scanInterval = 0.15f;

    private PlayerInputHandler inputHandler;
    private Transform currentTarget;
    private float scanTimer;
    private readonly Collider[] enemyHits = new Collider[32];

    private void Awake()
    {
        inputHandler = GetComponent<PlayerInputHandler>();
    }

    private void Update()
    {
        Vector3 aimDirection = Vector3.zero;

        // 1. Ưu tiên hướng kéo từ Right Joystick (ngắm thủ công)
        if (inputHandler.IsManualAiming)
        {
            aimDirection = new Vector3(inputHandler.AimInput.x, 0f, inputHandler.AimInput.y);
        }
        else
        {
            // 2. Tự động tìm quái gần nhất (Auto-Aim)
            UpdateNearestEnemy();
            if (currentTarget != null)
            {
                aimDirection = currentTarget.position - transform.position;
                aimDirection.y = 0f;
            }
            // 3. Nếu không có quái trong tầm, xoay theo hướng di chuyển
            else if (inputHandler.IsMoving)
            {
                aimDirection = inputHandler.MoveInput;
            }
        }

        if (aimDirection.sqrMagnitude > 0.001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(aimDirection.normalized);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
        }
    }

    private void UpdateNearestEnemy()
    {
        scanTimer -= Time.deltaTime;
        if (scanTimer > 0f && currentTarget != null && currentTarget.gameObject.activeInHierarchy)
            return;

        scanTimer = scanInterval;
        int count = Physics.OverlapSphereNonAlloc(transform.position, autoAimRadius, enemyHits, enemyMask);

        float closestDistSqr = Mathf.Infinity;
        Transform bestTarget = null;

        for (int i = 0; i < count; i++)
        {
            if (!enemyHits[i].gameObject.activeInHierarchy) continue;

            float distSqr = (enemyHits[i].transform.position - transform.position).sqrMagnitude;
            if (distSqr < closestDistSqr)
            {
                closestDistSqr = distSqr;
                bestTarget = enemyHits[i].transform;
            }
        }

        currentTarget = bestTarget;
    }
}