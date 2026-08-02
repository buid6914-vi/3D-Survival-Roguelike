using UnityEngine;

[CreateAssetMenu(fileName = "NewCharacterStats", menuName = "Data/Character Stats")]
public class CharacterStatsData : ScriptableObject
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float baseMoveSpeed = 3f;
    [SerializeField] private float baseDamage = 5;

    public float MaxHealth => maxHealth;
    public float BaseMoveSpeed => baseMoveSpeed;
    public float BaseDamage => baseDamage;
}