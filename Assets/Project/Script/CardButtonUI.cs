// --- CardButtonUI.cs ---
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class CardButtonUI : MonoBehaviour
{
    public UpgradeCardSO cardData;

    [Header("UI References")]
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI descriptionText;
    public TextMeshProUGUI rarityText;
    public Image iconImage;
    public Image borderFrameImage;

    [Header("Rarity Colors")]
    [SerializeField] private Color commonColor = new Color(0.65f, 0.65f, 0.65f);
    [SerializeField] private Color rareColor = new Color(0.2f, 0.6f, 1f);
    [SerializeField] private Color epicColor = new Color(0.7f, 0.3f, 0.95f);
    [SerializeField] private Color legendaryColor = new Color(1f, 0.72f, 0.1f);

    public void SetupCard(UpgradeCardSO newData)
    {
        cardData = newData;
        if (cardData == null) return;

        if (nameText != null) nameText.text = cardData.cardName;
        if (descriptionText != null) descriptionText.text = cardData.description;
        if (iconImage != null && cardData.cardIcon != null) iconImage.sprite = cardData.cardIcon;

        Color rarityColor = GetRarityColor(cardData.rarity);
        if (borderFrameImage != null) borderFrameImage.color = rarityColor;
        if (rarityText != null)
        {
            rarityText.text = cardData.rarity.ToString().ToUpper();
            rarityText.color = rarityColor;
        }
    }

    private Color GetRarityColor(CardRarity rarity)
    {
        return rarity switch
        {
            CardRarity.Rare => rareColor,
            CardRarity.Epic => epicColor,
            CardRarity.Legendary => legendaryColor,
            _ => commonColor
        };
    }

    public void OnClickCard()
    {
        if (cardData != null)
        {
            UpgradeManager.Instance.ApplyUpgrade(cardData);
        }
    }
}