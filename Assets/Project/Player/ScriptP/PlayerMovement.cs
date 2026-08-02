using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 7f;
    private Rigidbody rb;
    private float checkradius=0.2f;
    public LayerMask layerGround;
    public Transform groundCheck;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    public void Move(Vector3 direction,float moveSpeed)
    {
        Vector3 targetPosition = rb.position + direction * (moveSpeed * Time.fixedDeltaTime);
        rb.MovePosition(targetPosition);
    }
    public void Jump()
    {
       rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }
    public bool IsGround()
    {
        return Physics.CheckSphere(groundCheck.position,checkradius,layerGround);
    }
}