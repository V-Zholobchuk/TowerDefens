using UnityEngine;

public class Tower : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float range = 3f;
    public float fireRate = 1f;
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

            // --- ÍÎÂÈÉ ÊÎÄ: Ïåðåâ³ðÿºìî, ÷è ö³ëü ä³éñíî ùå ìàº òåã Enemy ---
            if (target != null && target.CompareTag("Enemy"))
            {
                Shoot(target);
                fireCountdown = 1f / fireRate;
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
            if (distanceToTower <= range)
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
            bulletGO = PoolManager.instance.GetArcherBullet(spawnPos);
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
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}