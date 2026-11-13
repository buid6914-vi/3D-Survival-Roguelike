using UnityEngine;

public class PlayerMagnet : MonoBehaviour
{
    public Transform player;
    public float radius = 5f;
    public LayerMask gemMask;          // chọn layer Gem trong Inspector
    [SerializeField] float checkInterval = 0.1f;

    readonly Collider[] hits = new Collider[64];
    float timer;

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer > 0f) return;
        timer = checkInterval;

        int n = Physics.OverlapSphereNonAlloc(
            player.position, radius, hits, gemMask,
            QueryTriggerInteraction.Collide);   // bắt buộc, vì Gem là trigger

        for (int i = 0; i < n; i++)
        {
            var gem = hits[i].GetComponent<EXPGem>();
            if (gem != null) gem.StartFollowing(player);
        }
    }
}   