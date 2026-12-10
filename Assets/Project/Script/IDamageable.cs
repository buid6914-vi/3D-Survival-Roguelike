// --- IDamageable.cs ---
using UnityEngine;

public interface IDamageable
{
    void TakeDamage(float amount, Transform damageSource = null);
}