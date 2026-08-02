using UnityEngine;
using System.Collections.Generic;

public class ObjectPool : MonoBehaviour
{
    private Queue<GameObject> gameObjects = new Queue<GameObject>();
    [SerializeField] private int amount = 30; 

    public void InitPool(GameObject prefab)
    {
        for (int i = 0; i < amount; i++)
        {
            GameObject obj = Instantiate(prefab, transform);
            
            obj.SetActive(false);
            
            Bullet bulletScript = obj.GetComponent<Bullet>();
            if (bulletScript != null)
            {
                bulletScript.objectPool = this; 
            }
            DamageTextController textScript = obj.GetComponent<DamageTextController>();
            if (textScript != null)
            {
                textScript.objectPool = this;
            }

            gameObjects.Enqueue(obj);
        }
    }

    public GameObject Get()
    {
        if (gameObjects.Count == 0) return null; 

        GameObject obj = gameObjects.Dequeue();
        
        obj.SetActive(true);
        return obj;
    }
    

    public void ReturnToPool(GameObject obj)
    {
        
        obj.SetActive(false);
        gameObjects.Enqueue(obj);
    }
}