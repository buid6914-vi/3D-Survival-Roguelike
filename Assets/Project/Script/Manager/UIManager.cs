using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.PlayerLoop;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public TextMeshProUGUI gametimeT;
    // public TextMeshProUGUI damageP;
    // public TextMeshProUGUI speedP;
    [SerializeField] private Slider hpSlider;
    [SerializeField] private Slider expSlider;
    
    private int lastDisplayedSecond = -1;
    // [SerializeField] private Image HPfill;

    // [SerializeField] private Color fullHealthColor = Color.green;
    // [SerializeField] private Color lowHealthColor = Color.red;   

    private void Awake()
    {
        
        Instance = this;
            
    }
    void Update()
    {
        UpdateParameter();
    }
    void UpdateParameter()
    {
        int totalSeconds = Mathf.FloorToInt(GameManager.Instance.gameTime);

        // Chỉ cập nhật text khi giây thay đổi (đỡ tạo string mỗi frame)
        if (totalSeconds == lastDisplayedSecond) return;
        lastDisplayedSecond = totalSeconds;

        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;
        gametimeT.text = $"{minutes:00}:{seconds:00}";
    }

    public void UpdateHealthBar(float current, float max)
    {
        // float hpPercent = current / max;
        hpSlider.value = current / max;
        // if (hpPercent <= 0.5f)
        //     HPfill.color = lowHealthColor;
        // else
        //     HPfill.color = fullHealthColor;
    }
    public void UpdateEXPBar(float current, float max)
    {
        expSlider.value = current / max;
    }
    
}