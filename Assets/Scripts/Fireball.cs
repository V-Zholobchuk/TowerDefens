using UnityEngine;

public class Fireball : MonoBehaviour
{
    [Header("Налаштування Магії")]
    public float speed = 7f; 
    public float explosionRadius = 1.5f; // Радіус вибуху (сплеш)
    public int damage = 20; // Шкода

    [Header("Ефекти")]
    public GameObject explosionEffectPrefab;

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

        // Куля летить до цілі (з обертанням, як у твоєї стріли)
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
        // 1. Створюємо ефект вибуху
        if (explosionEffectPrefab != null)
        {
            GameObject effect = Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);
            Destroy(effect, 0.5f);
        }

        // 2. 100% НАДІЙНИЙ СПЛЕШ-УРОН (Без фізики колайдерів)
        // Знаходимо всіх об'єктів з тегом Enemy на сцені
        GameObject[] allEnemies = GameObject.FindGameObjectsWithTag("Enemy");

        foreach (GameObject enemyObj in allEnemies)
        {
            // Вимірюємо відстань від центру вибуху до кожного ворога
            float distanceToEnemy = Vector2.Distance(transform.position, enemyObj.transform.position);

            // Якщо ворог знаходиться в межах нашого радіусу вибуху (1.5)
            if (distanceToEnemy <= explosionRadius)
            {
                // Беремо його скрипт і наносимо шкоду
                Enemy enemyComponent = enemyObj.GetComponent<Enemy>();
                if (enemyComponent != null)
                {
                    enemyComponent.TakeDamage(damage);
                    Debug.Log("Ворог спалений! Відстань до нього була: " + distanceToEnemy);
                }
            }       
        }

        // 3. Знищуємо кулю
        Destroy(gameObject);
    }
    // Це малює червоне коло в редакторі, щоб ти бачив розмір вибуху
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}