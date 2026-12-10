// --- InfiniteMap.cs ---
using UnityEngine;

public class InfiniteMap : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float tileSize = 30f;

    private int lastGridX = int.MaxValue;
    private int lastGridZ = int.MaxValue;

    private void Start()
    {
        if (player == null && GameManager.Instance != null)
        {
            player = GameManager.Instance.PlayerTransform;
        }
    }

    private void LateUpdate()
    {
        if (player == null) return;

        int gridX = Mathf.RoundToInt(player.position.x / tileSize);
        int gridZ = Mathf.RoundToInt(player.position.z / tileSize);

        if (gridX != lastGridX || gridZ != lastGridZ)
        {
            lastGridX = gridX;
            lastGridZ = gridZ;
            transform.position = new Vector3(gridX * tileSize, 0f, gridZ * tileSize);
        }
    }
}