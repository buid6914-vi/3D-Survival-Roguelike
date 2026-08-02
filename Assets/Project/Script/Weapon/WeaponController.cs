using UnityEngine;
using UnityEngine.InputSystem;
public class WeaponController : MonoBehaviour
{
    [SerializeField] private ObjectPool objectPool;
    [SerializeField] private GameObject bulletPrefab; 
    [SerializeField] private Transform firePoint;   
    [SerializeField] private float fireRate = 0.25f; 

    
    
    private float fireTimer;

    private void Start()
    {
       
        objectPool.InitPool(bulletPrefab);
    }

    private void Update()
    {
       
        fireTimer += Time.deltaTime;
        if (fireTimer >= fireRate)
        {
            Fire();
            fireTimer = 0;
        }
    }

    public void Fire()
    {
        GameObject bullet = objectPool.Get();
        
        if (bullet == null) return;
        Bullet bulletScript = bullet.GetComponent<Bullet>();
        if (bulletScript != null && PlayerStatsManager.Instance != null)
        {
            
            bulletScript.SetDamage(PlayerStatsManager.Instance.currentdamage); 
        }
        bullet.transform.position = firePoint.position;
        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
        Plane groundPlane = new Plane(Vector3.up, Vector3.zero); 
    
        if (groundPlane.Raycast(ray, out float enter))
        {
            Vector3 hitPoint = ray.GetPoint(enter);
            hitPoint.y = bullet.transform.position.y;

            bullet.transform.LookAt(hitPoint);

            bulletScript.Launch(bullet.transform.forward);
        }
        else
        {
            bullet.transform.rotation = firePoint.rotation;
            bulletScript.Launch(bullet.transform.forward);
        }
        
    }
}