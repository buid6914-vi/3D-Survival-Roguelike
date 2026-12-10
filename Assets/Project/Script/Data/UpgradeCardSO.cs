// --- UpgradeCardSO.cs ---
using UnityEngine;

public enum UpgradeType
{
    PlayerDamage,
    PlayerSpeed,
    PlayerHeal,
    AuraDamage,
    AuraRadius,
    MagnetRadius,
    FireRate
}

public enum CardRarity { Common, Rare, Epic, Legendary }

[CreateAssetMenu(fileName = "NewUpgradeCard", menuName = "ScriptableObjects/UpgradeCard")]
public class UpgradeCardSO : ScriptableObject
{
    public string cardName;
    [TextArea] public string description;
    public Sprite cardIcon;
    public CardRarity rarity = CardRarity.Common;

    public UpgradeType upgradeType;
    public float upgradeValue;
}