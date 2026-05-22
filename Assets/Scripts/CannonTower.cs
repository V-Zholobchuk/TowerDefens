using UnityEngine;

public class CannonTower : MonoBehaviour
{
    [Header("Налаштування Вежі")]
    public float range = 5f;
    public float fireRate = 1f;
    public string enemyTag = "Enemy";

    [Header("Стрільба")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float barrelLength = 1.0f;

    [Header("Графіка та Поворот")]
    public SpriteRenderer cannonSpriteRenderer;
    public Sprite[] directionSprites;

    public float turnSpeed = 5f;
    private float currentAngle = 0f;
    private Transform target;
    private float fireCountdown = 0f;

    [Header("Ефекти")]
    public GameObject muzzleFlashPrefab;

    void Update()
    {
        UpdateTarget();

        // --- НОВИЙ КОД: Відпускаємо ціль, якщо вона вмерла ---
        if (target != null && !target.CompareTag(enemyTag))
        {
            target = null;
        }

        if (target == null)
        {
            if (directionSprites.Length == 8) cannonSpriteRenderer.sprite = directionSprites[6];
            return;
        }

        RotateCannon();

        if (fireCountdown <= 0f)
        {
            Shoot();
            fireCountdown = 1f / fireRate;
        }
        fireCountdown -= Time.deltaTime;
    }

    void UpdateTarget()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag(enemyTag);
        float shortestDistance = Mathf.Infinity;
        GameObject nearestEnemy = null;

        foreach (GameObject enemy in enemies)
        {
            float distanceToEnemy = Vector2.Distance(transform.position, enemy.transform.position);
            if (distanceToEnemy < shortestDistance)
            {
                shortestDistance = distanceToEnemy;
                nearestEnemy = enemy;
            }
        }

        if (nearestEnemy != null && shortestDistance <= range)
        {
            target = nearestEnemy.transform;
        }
        else
        {
            target = null;
        }
    }

    void RotateCannon()
    {
        if (directionSprites.Length != 8) return;

        Vector2 dir = target.position - transform.position;
        float targetAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        currentAngle = Mathf.LerpAngle(currentAngle, targetAngle, Time.deltaTime * turnSpeed);

        float displayAngle = Mathf.Repeat(currentAngle, 360f);
        int index = Mathf.FloorToInt((displayAngle + 22.5f) / 45f);

        index = index % 8;
        if (index < 0) index += 8;

        cannonSpriteRenderer.sprite = directionSprites[index];

        if (firePoint != null && cannonSpriteRenderer != null)
        {
            float rad = currentAngle * Mathf.Deg2Rad;
            float x = Mathf.Cos(rad) * barrelLength;
            float y = Mathf.Sin(rad) * barrelLength;

            firePoint.position = cannonSpriteRenderer.transform.position + new Vector3(x, y, 0);
            firePoint.rotation = Quaternion.Euler(0, 0, currentAngle);
        }
    }

    void Shoot()
    {
        if (muzzleFlashPrefab != null && firePoint != null)
        {
            GameObject flash = Instantiate(muzzleFlashPrefab, firePoint.position, firePoint.rotation, firePoint);
            Destroy(flash, 0.5f);
        }

        Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position;
        GameObject bulletGO = Instantiate(bulletPrefab, spawnPos, Quaternion.identity);

        Bullet bullet = bulletGO.GetComponent<Bullet>();
        if (bullet != null)
        {
            bullet.target = target;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);
        if (firePoint != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(firePoint.position, 0.10f);
        }
    }
}