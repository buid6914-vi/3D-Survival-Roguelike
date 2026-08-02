using UnityEngine;
using DG.Tweening; 

public class EnemyFeedback : MonoBehaviour
{
    
    public MeshRenderer enemyMesh; 
    public Color flashColor = Color.white; 
    public float flashDuration = 0.15f;
    private Color originalColor;

    
    public float knockbackDistance = 0.5f; 
    public float knockbackDuration = 0.1f; 
    private Rigidbody rb;
    public bool isKnockedBack = false;

    void Start()
    
    {
        rb = GetComponent<Rigidbody>();
        if (enemyMesh == null) enemyMesh = GetComponentInChildren<MeshRenderer>();
        

        if (enemyMesh != null)
        {
            originalColor = enemyMesh.material.color;
        }
    }

    
    public void PlayHitFeedback(Transform damageSource)
    {
        
        enemyMesh.material.DOColor(flashColor, flashDuration / 2f)
            .SetLoops(2, LoopType.Yoyo)
            .OnKill(() => enemyMesh.material.color = originalColor);

        
        Vector3 pushDirection = (transform.position - damageSource.position).normalized;
        pushDirection.y = 0; 

        
        Vector3 targetPosition = transform.position + pushDirection * knockbackDistance;

        isKnockedBack = true;
        rb.DOMove(targetPosition, knockbackDuration)
          .SetEase(Ease.OutQuad)
          .OnComplete(() => isKnockedBack = false);
    }
}