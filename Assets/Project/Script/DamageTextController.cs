using UnityEngine;
using TMPro;
public class DamageTextController : MonoBehaviour
{
    public ObjectPool objectPool;
    public TextMeshPro damageText;
    private GameObject damageTextPrefab; 
    float moveSpeed=2f;
    float fadeSpeed=2f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.up * moveSpeed * Time.deltaTime;
        damageText.alpha -= fadeSpeed * Time.deltaTime;
        if(damageText.alpha<=0)
        {
            objectPool.ReturnToPool(gameObject);
        }
    }
    public void Setup(float damageAmount)
    {
        damageText.text = damageAmount.ToString();
        damageText.alpha = 1f;
    }
}
