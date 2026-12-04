using System;
using UnityEngine;

public class Turret : MonoBehaviour
{
    [Header("Shop")]
    [SerializeField] private string turretName = "Turret";
    [SerializeField] private int cost = 50;

    [Header("Shot")] 
    [SerializeField] private float range = 5f;
    [SerializeField] private float fireRate = 2f;
    [SerializeField] private int damage = 2;
    [SerializeField] private GameObject projectilePrefab;
    
    [Header("Rotation")]
    [SerializeField] private Transform head;
    [SerializeField] private float turnSpeed = 8f;
    [SerializeField] private float angleOffset = 0f;
    
    private Enemy target;
    private float fireCountdown = 0f;
    
    public string GetName()
    {
        return turretName;
    }
    
    public int GetCost()
    {
        return cost;
    }

    private void Update()
    {
        FindTarget();

        if (target == null) return;

        Aim();
        
        fireCountdown -= Time.deltaTime;
        if (fireCountdown <= 0f)
        {
            Shoot();
            fireCountdown = 1f / fireRate;
        }
    }

    private void FindTarget()
    {
        target = null;
        
        Collider[] colliders = Physics.OverlapSphere(transform.position, range);

        foreach (var col in colliders)
        {
            Enemy enemy = col.GetComponent<Enemy>();
            if (enemy != null)
            {
                target = enemy;
                return;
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
        if (projectilePrefab == null)
        {
            target.TakeDamage(damage);
            return;
        }
        
        Vector3 start = transform.position + Vector3.up;
        if (head != null)
        {
            start = head.position;
        }
        
        GameObject bullet = Instantiate(projectilePrefab, start, Quaternion.identity);
        Projectile projectile = bullet.GetComponent<Projectile>();
        projectile.Init(target, damage);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}