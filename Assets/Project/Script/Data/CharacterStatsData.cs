// --- CharacterStatsData.cs ---
using UnityEngine;

[CreateAssetMenu(fileName = "NewCharacterStats", menuName = "Data/Character Stats")]
public class CharacterStatsData : ScriptableObject
{
    [Header("Core Stats")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float baseMoveSpeed = 3f;
    [SerializeField] private float baseDamage = 5f;
    [SerializeField] private float attackCooldown = 1f;

    [Header("Rewards")]
    [SerializeField] private int expDropCount = 1;
    [SerializeField] private bool isBoss = false;

    public float MaxHealth => maxHealth;
    public float BaseMoveSpeed => baseMoveSpeed;
    public float BaseDamage => baseDamage;
    public float AttackCooldown => attackCooldown;
    public int ExpDropCount => expDropCount;
    public bool IsBoss => isBoss;
}