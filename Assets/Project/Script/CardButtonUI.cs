using UnityEngine;
using TMPro; 
using UnityEngine.UI;

public class CardButtonUI : MonoBehaviour
{
    
    public UpgradeCardSO cardData; 

    
    public TextMeshProUGUI nameText;        
    public TextMeshProUGUI descriptionText; 
    public Image iconImage;                

    
    public void SetupCard(UpgradeCardSO newData)
    {
        cardData = newData;

       
        if (nameText != null) nameText.text = cardData.cardName;
        if (descriptionText != null) descriptionText.text = cardData.description;
        if (iconImage != null && cardData.cardIcon != null) iconImage.sprite = cardData.cardIcon;
    }

    
    public void OnClickCard()
    {
        if (cardData != null)
        {
            UpgradeManager.Instance.ApplyUpgrade(cardData);
        }
    }
}