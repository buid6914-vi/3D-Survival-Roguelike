using UnityEngine;
using System.Collections.Generic; 
using System.Threading.Tasks;

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance;

    
    public GameObject levelUpPanel;
    
    
    public List<UpgradeCardSO> allCardsDatabase; 
    public CardButtonUI[] uiCardButtons;        

    
    public AuraWeaponController auraWeapon; 

    void Awake()
    {
        Instance = this;
    }

   
    public void ShowLevelUpChoices()
    {
        levelUpPanel.SetActive(true);
        Time.timeScale = 0f; 

        GenerateRandomCards(); 
    }

    private void GenerateRandomCards()
    {
       
        List<UpgradeCardSO> tempDeck = new List<UpgradeCardSO>(allCardsDatabase);

        for (int i = 0; i < uiCardButtons.Length; i++)
        {
            if (tempDeck.Count == 0) break;

            int randomIndex = Random.Range(0, tempDeck.Count);
            UpgradeCardSO pickedCard = tempDeck[randomIndex];

            
            uiCardButtons[i].SetupCard(pickedCard);

            
            tempDeck.RemoveAt(randomIndex); 
        }
    }

    public void ApplyUpgrade(UpgradeCardSO cardData)
    {
        if (cardData == null) return;

        switch (cardData.upgradeType)
        {
            case UpgradeType.PlayerDamage:
                PlayerStatsManager.Instance.UpgradeDamage(cardData.upgradeValue);
                break;

            case UpgradeType.PlayerSpeed:
                PlayerStatsManager.Instance.UpgradeSpeed(cardData.upgradeValue);
                break;

            case UpgradeType.PlayerHeal:
                PlayerStatsManager.Instance.RestoreHealth(cardData.upgradeValue);
                break;

            case UpgradeType.AuraDamage:
                if (auraWeapon != null) auraWeapon.UpgradeDamage(cardData.upgradeValue);
                break;

            case UpgradeType.AuraRadius:
                if (auraWeapon != null) auraWeapon.UpgradeRadius(cardData.upgradeValue);
                break;
        }

        Debug.Log("Đã áp dụng thẻ: " + cardData.cardName);
        StartCoroutine(CloseLevelUpPanelRoutine());
    }

    private System.Collections.IEnumerator CloseLevelUpPanelRoutine()
    {
        CanvasGroup canvasGroup = levelUpPanel.GetComponent<CanvasGroup>();
        if (canvasGroup != null) canvasGroup.interactable = false;
        yield return new WaitForSecondsRealtime(1f); 
        levelUpPanel.SetActive(false);
        Time.timeScale = 1f;
        if (canvasGroup != null) canvasGroup.interactable = true;
    }
}