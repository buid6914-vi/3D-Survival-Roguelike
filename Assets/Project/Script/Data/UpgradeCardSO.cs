using UnityEngine;


public enum UpgradeType
{
    PlayerDamage,
    PlayerSpeed,
    PlayerHeal,
    AuraDamage, 
    AuraRadius   
}

[CreateAssetMenu(fileName = "NewUpgradeCard", menuName = "ScriptableObjects/UpgradeCard")]
public class UpgradeCardSO : ScriptableObject
{
    public string cardName;        
    [TextArea] 
    public string description;      
    public Sprite cardIcon;        
    
    public UpgradeType upgradeType; 
    public float upgradeValue;      
}