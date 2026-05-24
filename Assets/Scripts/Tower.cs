using UnityEngine;
public class Tower : MonoBehaviour
{
    public GameObject bulletPrefab;
    public TowerData towerData;
    public bool usePool = false;
    private float fireCountdown = 0f;
    public Animator archerAnim;
    public Transform firePoint;
    void Update()
    {
        fireCountdown -= Time.deltaTime;
        if (fireCountdown <= 0f)
        {
            GameObject target = FindTarget();
            if (target != null && target.CompareTag("Enemy"))
            {
                Shoot(target);
                fireCountdown = 1f / towerData.fireRate;
            }
        }
    }
    GameObject FindTarget()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject bestTarget = null;
        int highestWaypoint = -1;
        foreach (GameObject enemy in enemies)
        {
            float distanceToTower = Vector3.Distance(transform.position, enemy.transform.position);
            if (distanceToTower <= towerData.range)
            {
                EnemyMovement moveScript = enemy.GetComponent<EnemyMovement>();
                if (moveScript != null)
                {
                    if (moveScript.currentPointIndex > highestWaypoint)
                    {
                        highestWaypoint = moveScript.currentPointIndex;
                        bestTarget = enemy;
                    }
                }
            }
        }
        return bestTarget;
    }
    void Shoot(GameObject target)
    {
        Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position;
        GameObject bulletGO;
        if (usePool)
        {
            bulletGO = ObjectPooler.instance.SpawnFromPool(bulletPrefab, spawnPos, Quaternion.identity);
        }
        else
        {
            bulletGO = Instantiate(bulletPrefab, spawnPos, Quaternion.identity);
        }
        Bullet bullet = bulletGO.GetComponent<Bullet>();
        if (bullet != null)
        {
            bullet.target = target.transform;
        }
        if (archerAnim != null)
        {
            archerAnim.SetTrigger("Shoot");
        }
        
        if (towerData != null && towerData.shootSound != null)
        {
            AudioSource.PlayClipAtPoint(towerData.shootSound, transform.position);
        }
    }
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        if (towerData != null) Gizmos.DrawWireSphere(transform.position, towerData.range);
    }
}