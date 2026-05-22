using UnityEngine;

public class Iceball : MonoBehaviour
{
    [Header("Налаштування")]
    public float speed = 7f;
    public float explosionRadius = 1.5f;

    [Header("Заморозка та Шкода")]
    [Range(0f, 100f)] // Додає зручний повзунок в Інспекторі
    public float slowPercentage = 40f; // Відсоток уповільнення (наприклад, 40%)

    public float freezeTime = 3f; // Скільки секунд триває ефект
    public int damage = 5; // Невелика шкода від уламків льоду

    [Header("Ефекти")]
    public GameObject explosionEffectPrefab; // Сюди можна кинути ефект розбитого льоду

    [HideInInspector]
    public Transform target;
    private Vector2 targetLastPos;

    void Start()
    {
        if (target != null) targetLastPos = target.position;
    }

    void Update()
    {
        if (target != null)
        {
            targetLastPos = target.position;
        }

        Vector3 direction = (Vector3)targetLastPos - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);

        transform.position = Vector2.MoveTowards(transform.position, targetLastPos, speed * Time.deltaTime);

        // Якщо долетіли
        if (Vector2.Distance(transform.position, targetLastPos) < 0.1f)
        {
            Explode();
        }
    }

    void Explode()
    {
        // 1. Ефект вибуху
        if (explosionEffectPrefab != null)
        {
            GameObject effect = Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);
            Destroy(effect, 0.5f);
        }

        // 2. СПЛЕШ-ЗАМОРОЗКА (Шукаємо всіх ворогів)
        GameObject[] allEnemies = GameObject.FindGameObjectsWithTag("Enemy");

        foreach (GameObject enemyObj in allEnemies)
        {
            float distanceToEnemy = Vector2.Distance(transform.position, enemyObj.transform.position);

            // Якщо ворог у радіусі вибуху
            if (distanceToEnemy <= explosionRadius)
            {
                Enemy enemyComponent = enemyObj.GetComponent<Enemy>();
                if (enemyComponent != null)
                {
                    // Наносимо шкоду
                    enemyComponent.TakeDamage(damage);

                    // МАТЕМАТИКА ВІДСОТКІВ: 
                    // Перетворюємо відсоток (наприклад, 40%) у множник швидкості (0.6)
                    float calculatedSlow = 1f - (slowPercentage / 100f);

                    // ЗАМОРОЖУЄМО!
                    enemyComponent.Freeze(calculatedSlow, freezeTime);
                }
            }
        }

        // 3. Знищуємо кулю
        Destroy(gameObject);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}