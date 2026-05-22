using UnityEngine;

public class MageTower : MonoBehaviour
{
    [Header("Налаштування Мага")]
    public float range = 3.5f;
    public float fireRate = 1.5f;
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

        // --- НОВИЙ КОД: Якщо ціль раптом втратила тег (вмерла) - скидаємо приціл ---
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
                fireCountdown = 1f / fireRate;
            }
            fireCountdown -= Time.deltaTime;
        }
    }

    void UpdateTarget()
    {
        // --- НОВИЙ КОД: Додано target.CompareTag(enemyTag) ---
        // Тепер маг тримає ціль ТІЛЬКИ якщо вона досі має тег Enemy
        if (target != null && target.gameObject.activeInHierarchy && target.CompareTag(enemyTag) && Vector2.Distance(transform.position, target.position) <= range)
        {
            return;
        }

        GameObject[] enemies = GameObject.FindGameObjectsWithTag(enemyTag);
        float shortestDistance = Mathf.Infinity;
        GameObject nearestEnemy = null;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector2.Distance(transform.position, enemy.transform.position);
            if (distance < shortestDistance)
            {
                shortestDistance = distance;
                nearestEnemy = enemy;
            }
        }

        if (nearestEnemy != null && shortestDistance <= range) target = nearestEnemy.transform;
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
        GameObject bulletGO = Instantiate(fireballPrefab, firePoint.position, Quaternion.identity);

        Bullet bullet = bulletGO.GetComponent<Bullet>();
        if (bullet != null) bullet.target = target;

        Fireball fireball = bulletGO.GetComponent<Fireball>();
        if (fireball != null) fireball.target = target;

        Iceball iceball = bulletGO.GetComponent<Iceball>();
        if (iceball != null) iceball.target = target;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, range);

        if (firePoint != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(firePoint.position, 0.15f);
        }
    }
}