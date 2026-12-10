// --- PlayerMagnet.cs ---
using UnityEngine;

public class PlayerMagnet : MonoBehaviour
{
    public Transform player;
    public float baseRadius = 5f;
    public LayerMask gemMask;
    [SerializeField] private float checkInterval = 0.1f;

    private readonly Collider[] hits = new Collider[64];
    private float timer;

    private void Awake()
    {
        if (player == null) player = transform;
    }

    private void Update()
    {
        timer -= Time.deltaTime;
        if (timer > 0f) return;
        timer = checkInterval;

        int n = Physics.OverlapSphereNonAlloc(
            player.position, baseRadius, hits, gemMask,
            QueryTriggerInteraction.Collide);

        for (int i = 0; i < n; i++)
        {
            if (hits[i].TryGetComponent(out EXPGem gem))
            {
                gem.StartFollowing(player);
            }
        }
    }
}