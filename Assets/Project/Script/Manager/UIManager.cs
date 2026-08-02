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
        float minuteTime = GameManager.Instance.gameTime / 60;
        float secondTime = GameManager.Instance.gameTime % 60;
        // damageP=
        gametimeT.text = $"{minuteTime:00}:{secondTime:00}";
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