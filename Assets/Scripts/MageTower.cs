using UnityEngine;
public class MageTower : MonoBehaviour
{
    [Header("Налаштування Мага")]
    public TowerData towerData;
    public string enemyTag = "Enemy";
    [Header("Стрільба")]
    public GameObject fireballPrefab;
    public Transform firePoint;
    public float staffLength = 0.5f;
    [Header("Графіка та Поворот")]
    public SpriteRenderer mageSpriteRenderer;
    public Sprite[] directionSprites;
    public float turnSpeed = 10f;
    private float currentAngle = 0f;
    private Transform target;
    private float fireCountdown = 0f;
    void Update()
    {
        UpdateTarget();
        if (target != null && !target.CompareTag(enemyTag))
        {
            target = null;
        }
        if (target != null)
        {
            RotateMage();
            if (fireCountdown <= 0f)
            {
                Shoot();
                fireCountdown = 1f / towerData.fireRate;
            }
            fireCountdown -= Time.deltaTime;
        }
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
        if (bestTarget != null) target = bestTarget.transform;
        else target = null;
    }
    void RotateMage()
    {
        if (directionSprites.Length != 8 || mageSpriteRenderer == null) return;
        Vector2 dir = target.position - transform.position;
        float targetAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        currentAngle = Mathf.LerpAngle(currentAngle, targetAngle, Time.deltaTime * turnSpeed);
        float displayAngle = Mathf.Repeat(currentAngle, 360f);
        int index = Mathf.FloorToInt((displayAngle + 22.5f) / 45f);
        index = index % 8;
        if (index < 0) index += 8;
        mageSpriteRenderer.sprite = directionSprites[index];
        if (firePoint != null)
        {
            float rad = currentAngle * Mathf.Deg2Rad;
            float x = Mathf.Cos(rad) * staffLength;
            float y = Mathf.Sin(rad) * staffLength;
            firePoint.position = mageSpriteRenderer.transform.position + new Vector3(x, y, 0);
            firePoint.rotation = Quaternion.Euler(0, 0, currentAngle);
        }
    }
    void Shoot()
    {
                GameObject bulletGO = ObjectPooler.instance.SpawnFromPool(fireballPrefab, firePoint.position, Quaternion.identity);
        Bullet bullet = bulletGO.GetComponent<Bullet>();
        if (bullet != null) bullet.target = target;
        Fireball fireball = bulletGO.GetComponent<Fireball>();
        if (fireball != null) fireball.target = target;
        Iceball iceball = bulletGO.GetComponent<Iceball>();
        if (iceball != null) iceball.target = target;
        if (towerData != null && towerData.shootSound != null)
        {
            AudioSource.PlayClipAtPoint(towerData.shootSound, transform.position);
        }
    }
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        if (towerData != null) Gizmos.DrawWireSphere(transform.position, towerData.range);
        if (firePoint != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(firePoint.position, 0.15f);
        }
    }
}
