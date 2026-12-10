// --- EXPGem.cs ---
using UnityEngine;

public class EXPGem : MonoBehaviour
{
    [SerializeField] private float expAmount = 10f;
    [SerializeField] private float baseMoveSpeed = 10f;
    [SerializeField] private float acceleration = 28f;

    private float currentSpeed;
    private bool isFollowing;
    private bool isCollected;
    private Transform target;

    private void OnEnable()
    {
        // Reset toàn bộ trạng thái khi lấy ra từ Object Pool
        isFollowing = false;
        isCollected = false;
        target = null;
        currentSpeed = baseMoveSpeed;
    }

    private void Update()
    {
        if (!isFollowing || target == null || isCollected) return;

        currentSpeed += acceleration * Time.deltaTime;
        transform.position = Vector3.MoveTowards(
            transform.position, target.position, currentSpeed * Time.deltaTime);
    }

    public void StartFollowing(Transform player)
    {
        if (isFollowing || isCollected) return;
        isFollowing = true;
        target = player;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isCollected || !other.CompareTag("Player")) return;

        isCollected = true;
        PlayerStatsManager.Instance.AddEXP(expAmount);

        // Nếu dùng PoolManager thì gọi gameObject.SetActive(false), tạm thời dùng Destroy
        Destroy(gameObject);
    }
}