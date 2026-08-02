using UnityEngine;

public class InfiniteMap : MonoBehaviour
{
    public Transform player;
    float Size = 30f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float snappedX = Mathf.RoundToInt(player.position.x / Size) * Size;
        float snappedZ = Mathf.RoundToInt(player.position.z / Size) * Size;
        transform.position = new Vector3(snappedX, 0, snappedZ);
    }
}
