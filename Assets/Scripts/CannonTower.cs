using UnityEngine;
public class CannonTower : MonoBehaviour
{
    [Header("Налаштування Вежі")]
    public TowerData towerData;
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
            fireCountdown = 1f / towerData.fireRate;
        }
        fireCountdown -= Time.deltaTime;
    }
        void UpdateTarget()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag(enemyTag);
        GameObject bestTarget = null;
        int highestWaypoint = -1;
        foreach (GameObject enemy in enemies)
        {
            float distanceToTower = Vector2.Distance(transform.position, enemy.transform.position);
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
        if (bestTarget != null)
        {
            target = bestTarget.transform;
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
                GameObject bulletGO = ObjectPooler.instance.SpawnFromPool(bulletPrefab, spawnPos, Quaternion.identity);
        Bullet bullet = bulletGO.GetComponent<Bullet>();
        if (bullet != null)
        {
            bullet.target = target;
        }
        if (towerData != null && towerData.shootSound != null)
        {
            AudioSource.PlayClipAtPoint(towerData.shootSound, transform.position);
        }
    }
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        if (towerData != null) Gizmos.DrawWireSphere(transform.position, towerData.range);
        if (firePoint != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(firePoint.position, 0.10f);
        }
    }
}
