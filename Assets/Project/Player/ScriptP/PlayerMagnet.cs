using UnityEngine;

public class PlayerMagnet : MonoBehaviour
{
    public Transform player;
    void OnTriggerEnter(Collider other)
    {
        EXPGem gem = other.GetComponent<EXPGem>();
        if(gem != null)
        {
            gem.StartFollowing(player);
        }
        
    }
}
