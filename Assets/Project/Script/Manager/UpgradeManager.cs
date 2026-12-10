using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance { get; private set; }

    [Header("UI References")]
    public GameObject levelUpPanel;
    public CardButtonUI[] uiCardButtons;
    [SerializeField] private float closeDelayRealtime = 0.25f;

    [Header("Card Database")]
    public List<UpgradeCardSO> allCardsDatabase = new List<UpgradeCardSO>();

    [Header("Weapon & Player References")]
    public AuraWeaponController auraWeapon;
    public WeaponController mainWeapon;
    public PlayerMagnet playerMagnet;

    private CanvasGroup panelCanvasGroup;
    private bool isClosing;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (levelUpPanel != null)
        {
            panelCanvasGroup = levelUpPanel.GetComponent<CanvasGroup>();
        }
    }

    public void ShowLevelUpChoices()
    {
        if (levelUpPanel == null || allCardsDatabase.Count == 0) return;

        isClosing = false;
        levelUpPanel.SetActive(true);
        if (panelCanvasGroup != null) panelCanvasGroup.interactable = true;

        Time.timeScale = 0f;
        GenerateRandomCards();
    }

    // Có thể gắn trực tiếp hàm này vào nút "Reroll / Đổi thẻ" trên UI
    public void RerollCards()
    {
        if (isClosing) return;
        GenerateRandomCards();
    }

    private void GenerateRandomCards()
    {
        List<UpgradeCardSO> tempDeck = new List<UpgradeCardSO>(allCardsDatabase);

        for (int i = 0; i < uiCardButtons.Length; i++)
        {
            if (tempDeck.Count == 0)
            {
                uiCardButtons[i].gameObject.SetActive(false);
                continue;
            }

            uiCardButtons[i].gameObject.SetActive(true);
            int randomIndex = Random.Range(0, tempDeck.Count);
            uiCardButtons[i].SetupCard(tempDeck[randomIndex]);
            tempDeck.RemoveAt(randomIndex);
        }
    }

    public void ApplyUpgrade(UpgradeCardSO cardData)
    {
        if (cardData == null || isClosing) return;

        switch (cardData.upgradeType)
        {
            case UpgradeType.PlayerDamage:
                PlayerStatsManager.Instance?.UpgradeDamage(cardData.upgradeValue);
                break;

            case UpgradeType.PlayerSpeed:
                PlayerStatsManager.Instance?.UpgradeSpeed(cardData.upgradeValue);
                break;

            case UpgradeType.PlayerHeal:
                PlayerStatsManager.Instance?.RestoreHealth(cardData.upgradeValue);
                break;

            case UpgradeType.AuraDamage:
                if (auraWeapon != null) auraWeapon.UpgradeDamage(cardData.upgradeValue);
                break;

            case UpgradeType.AuraRadius:
                if (auraWeapon != null) auraWeapon.UpgradeRadius(cardData.upgradeValue);
                break;

            case UpgradeType.MagnetRadius:
                if (playerMagnet != null) playerMagnet.baseRadius += cardData.upgradeValue;
                break;

            case UpgradeType.FireRate:
                if (mainWeapon != null) mainWeapon.UpgradeFireRate(cardData.upgradeValue);
                break;
        }

        StartCoroutine(CloseLevelUpPanelRoutine());
    }

    private IEnumerator CloseLevelUpPanelRoutine()
    {
        isClosing = true;
        if (panelCanvasGroup != null) panelCanvasGroup.interactable = false;

        yield return new WaitForSecondsRealtime(closeDelayRealtime);

        levelUpPanel.SetActive(false);
        Time.timeScale = 1f;
        isClosing = false;
    }
}