using UnityEngine;
public interface IDamageable
{
   public void TakeDamage(float amount,Transform damageSource = null); 
}
