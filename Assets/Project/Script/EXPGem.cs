using UnityEngine;

public class EXPGem : MonoBehaviour
{
    private float expAmount =10;
    private float moveSpeed = 10f;
    private float acceleration = 25f;
    private bool isFollowing;
    private Transform target;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    

    // Update is called once per frame
    void Update()
    {
        if (!isFollowing || target == null) return;

        // tăng tốc dần để gem luôn đuổi kịp player đang chạy
        moveSpeed += acceleration * Time.deltaTime;
        transform.position = Vector3.MoveTowards(
            transform.position, target.position, moveSpeed * Time.deltaTime);
    }
    public void StartFollowing(Transform player)
    {
        if (isFollowing) return;
        isFollowing = true;
        target = player;
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log($"Nhận {expAmount} EXP");
            PlayerStatsManager.Instance.AddEXP(expAmount);
            Destroy(gameObject);
        }
    }
}
