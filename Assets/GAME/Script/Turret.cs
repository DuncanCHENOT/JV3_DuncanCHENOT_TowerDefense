using System;
using UnityEngine;

public class Turret : MonoBehaviour
{
    [Header("Rotation")]
    [SerializeField] private Transform head;
    [SerializeField] private float turnSpeed = 8f;
    [SerializeField] private float angleOffset = 0f;
    
    private TurretData data;
    private Enemy target;
    private float fireCountdown = 0f;

    public void Init(TurretData newData)
    {
        data = newData;
    }

    public int GetCost()
    {
        return data.GetCost();
    }
    private void Update()
    {
        if (data == null)  return;
        
        FindTarget();

        if (target == null) return;

        Aim();
        
        fireCountdown -= Time.deltaTime;
        if (fireCountdown <= 0f)
        {
            Shoot();
            fireCountdown = 1f / data.GetFireRate();
        }
    }

    private void FindTarget()
    {
        target = null;
        
        Collider[] colliders = Physics.OverlapSphere(transform.position, data.GetRange());

        foreach (var col in colliders)
        {
            Enemy enemy = col.GetComponent<Enemy>();
            if (enemy != null)
            {
                // on verifie qu'on a déjà enregistré un ennemi et que l'ennemi qu'on vient de récupérer est plus avancé que celui enregistré
                if (target == null)
                {
                    target = enemy;
                }
                else if (enemy.GetWalkedDistance() > target.GetWalkedDistance())
                {
                    target = enemy;
                }
            }
        }
    }

    private void Aim()
    {
        if (head == null) return;
        Vector3 direction = target.transform.position - head.position;
        
        Quaternion targetRotation = Quaternion.LookRotation(direction) *  Quaternion.Euler(0f, angleOffset, 0f);
        head.rotation = Quaternion.Slerp(head.rotation, targetRotation, Time.deltaTime * turnSpeed);
    }

    private void Shoot()
    {
        if (data.GetProjectilePrefab() == null)
        {
            target.TakeDamage(data.GetDamage());
            return;
        }
        
        Vector3 start = transform.position + Vector3.up;
        if (head != null)
        {
            start = head.position;
        }
        
        GameObject bullet = Instantiate(data.GetProjectilePrefab(), start, Quaternion.identity);
        Projectile projectile = bullet.GetComponent<Projectile>();
        projectile.Init(target, data.GetDamage());
    }

    private void OnDrawGizmosSelected()
    {
        
        if (data == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, data.GetRange());
    }
}