using TMPro;
using UnityEngine;

public class DamageTextController : MonoBehaviour
{
    public TextMeshPro damageText;

    [SerializeField] private float moveSpeed = 2.2f;
    [SerializeField] private float fadeSpeed = 2.2f;
    [SerializeField] private float popScaleMultiplier = 1.25f;

    private PooledObject pooledObject;
    private Camera mainCamera;
    private Vector3 baseScale;
    private float timer;

    private void Awake()
    {
        pooledObject = GetComponent<PooledObject>();
        if (damageText == null) damageText = GetComponentInChildren<TextMeshPro>();
        mainCamera = Camera.main;
        baseScale = transform.localScale;
    }

    private void OnEnable()
    {
        timer = 0f;
        if (damageText != null) damageText.alpha = 1f;
        transform.localScale = baseScale * popScaleMultiplier;
    }

    private void Update()
    {
        timer += Time.deltaTime;

        // Bay lên & thu nhỏ nhẹ về kích thước chuẩn tạo cảm giác nảy (Pop)
        transform.position += Vector3.up * (moveSpeed * Time.deltaTime);
        transform.localScale = Vector3.Lerp(transform.localScale, baseScale, 12f * Time.deltaTime);

        // Luôn hướng mặt chữ về phía Camera
        if (mainCamera != null)
        {
            transform.rotation = mainCamera.transform.rotation;
        }

        if (damageText != null)
        {
            damageText.alpha -= fadeSpeed * Time.deltaTime;
            if (damageText.alpha <= 0f)
            {
                ReturnToPool();
            }
        }
    }

    public void Setup(float damageAmount, bool isCritical = false)
    {
        if (damageText == null) return;

        damageText.text = Mathf.RoundToInt(damageAmount).ToString();
        damageText.alpha = 1f;
        damageText.color = isCritical ? new Color(1f, 0.8f, 0.1f) : Color.white;
    }

    private void ReturnToPool()
    {
        if (pooledObject != null) pooledObject.ReturnToPool();
        else Destroy(gameObject);
    }
}