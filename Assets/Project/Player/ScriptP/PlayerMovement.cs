// --- PlayerMovement.cs ---
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Dash Settings")]
    [SerializeField] private float dashSpeed = 18f;
    [SerializeField] private float dashDuration = 0.18f;
    [SerializeField] private float dashCooldown = 1.5f;

    private Rigidbody rb;
    private float dashTimer;
    private float cooldownTimer;
    private Vector3 dashDirection;

    public bool IsDashing => dashTimer > 0f;
    public bool CanDash => cooldownTimer <= 0f && !IsDashing;
    public float CooldownNormalized => Mathf.Clamp01(cooldownTimer / dashCooldown);

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (cooldownTimer > 0f) cooldownTimer -= Time.deltaTime;
        if (dashTimer > 0f) dashTimer -= Time.deltaTime;
    }

    public void Move(Vector3 direction, float moveSpeed)
    {
        Vector3 velocity = IsDashing ? dashDirection * dashSpeed : direction * moveSpeed;
        Vector3 targetPosition = rb.position + velocity * Time.fixedDeltaTime;
        rb.MovePosition(targetPosition);
    }

    public bool TryStartDash(Vector3 inputDir)
    {
        if (!CanDash) return false;

        dashDirection = inputDir.sqrMagnitude > 0.01f ? inputDir.normalized : transform.forward;
        dashTimer = dashDuration;
        cooldownTimer = dashCooldown;
        return true;
    }
}