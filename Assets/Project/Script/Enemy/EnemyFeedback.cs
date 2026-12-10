using UnityEngine;
using DG.Tweening;

public class EnemyFeedback : MonoBehaviour
{
    [Header("Hit Flash (GPU Instancing Safe)")]
    [SerializeField] private Renderer enemyRenderer;
    [SerializeField] private Color flashColor = Color.white;
    [SerializeField] private float flashDuration = 0.12f;

    [Header("Knockback")]
    [SerializeField] private float knockbackDistance = 0.45f;
    [SerializeField] private float knockbackDuration = 0.1f;

    private Rigidbody rb;
    private MaterialPropertyBlock propBlock;
    private Color originalColor;
    private Tween flashTween;
    private Tween knockbackTween;

    private static readonly int BaseColorID = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorID = Shader.PropertyToID("_Color");
    private int activeColorPropertyID;

    public bool IsKnockedBack { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (enemyRenderer == null) enemyRenderer = GetComponentInChildren<Renderer>();
        propBlock = new MaterialPropertyBlock();

        if (enemyRenderer != null && enemyRenderer.sharedMaterial != null)
        {
            Material sharedMat = enemyRenderer.sharedMaterial;
            if (sharedMat.HasProperty(BaseColorID))
            {
                activeColorPropertyID = BaseColorID;
                originalColor = sharedMat.GetColor(BaseColorID);
            }
            else
            {
                activeColorPropertyID = ColorID;
                originalColor = sharedMat.color;
            }
        }
    }

    private void OnDisable()
    {
        flashTween?.Kill();
        knockbackTween?.Kill();
        IsKnockedBack = false;
        SetColorBlock(originalColor);
    }

    public void PlayHitFeedback(Transform damageSource)
    {
        if (enemyRenderer != null)
        {
            flashTween?.Kill();
            Color current = flashColor;
            SetColorBlock(flashColor);

            flashTween = DOTween.To(() => current, x =>
            {
                current = x;
                SetColorBlock(current);
            }, originalColor, flashDuration).SetEase(Ease.OutQuad);
        }

        if (rb != null && damageSource != null)
        {
            knockbackTween?.Kill();
            Vector3 pushDir = (transform.position - damageSource.position);
            pushDir.y = 0f;
            if (pushDir.sqrMagnitude < 0.001f) pushDir = -transform.forward;
            pushDir.Normalize();

            Vector3 targetPos = rb.position + pushDir * knockbackDistance;
            IsKnockedBack = true;

            knockbackTween = rb.DOMove(targetPos, knockbackDuration)
                .SetEase(Ease.OutQuad)
                .OnComplete(() => IsKnockedBack = false);
        }
    }

    private void SetColorBlock(Color color)
    {
        if (enemyRenderer == null) return;
        enemyRenderer.GetPropertyBlock(propBlock);
        propBlock.SetColor(activeColorPropertyID, color);
        enemyRenderer.SetPropertyBlock(propBlock);
    }
}