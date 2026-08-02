using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class AuraWeaponController : MonoBehaviour
{
    float damage = 5f;
    float damageTickRate = 1f;
    float time;
    List<EnemyHealth> enemiesInAura = new List<EnemyHealth>();
    
    void Update()
    {
        time+=Time.deltaTime;
        if (time > damageTickRate)
        {
            AuraFire();
            time=0;
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyHealth enemy = other.GetComponent<EnemyHealth>();
            if (enemy != null && !enemiesInAura.Contains(enemy)) 
            {
                enemiesInAura.Add(enemy);
            }
            
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyHealth enemy = other.GetComponent<EnemyHealth>();
            if (enemy != null)
            {
                enemiesInAura.Remove(enemy);
            }
        }
    }
    void AuraFire()
    {
        enemiesInAura.RemoveAll(item => item == null);
        if (enemiesInAura != null)
        {
            foreach (var enemy  in enemiesInAura)
            {
                enemy.TakeDamage(damage, transform);
            }
        }
        
    } 
    public void UpgradeDamage(float percentIncrease)
    {
        
        damage += damage * (percentIncrease / 100f);
    }

    public void UpgradeRadius(float percentIncrease)
    {
        float scaleMultiplier = 1f + (percentIncrease / 100f);

        transform.localScale *= scaleMultiplier;
        
    }
}
