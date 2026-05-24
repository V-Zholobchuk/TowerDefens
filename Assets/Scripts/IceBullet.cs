using UnityEngine;
public class Iceball : MonoBehaviour
{
    [Header("Налаштування")]
    public float speed = 7f;
    public float explosionRadius = 1.5f;
    [Header("Заморозка та Шкода")]
    [Range(0f, 100f)]
    public float slowPercentage = 40f;
    public float freezeTime = 3f;
    public int damage = 5;
    [Header("Ефекти")]
    public GameObject explosionEffectPrefab;
    [HideInInspector]
    public Transform target;
    public bool isPooled = false;
    private Vector2 targetLastPos;
    void OnEnable()
    {
        target = null;
    }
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
        if (Vector2.Distance(transform.position, targetLastPos) < 0.1f)
        {
            Explode();
        }
    }
    void Explode()
    {
        if (explosionEffectPrefab != null)
        {
            GameObject effect = Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);
            Destroy(effect, 0.5f);
        }
        GameObject[] allEnemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemyObj in allEnemies)
        {
            float distanceToEnemy = Vector2.Distance(transform.position, enemyObj.transform.position);
            if (distanceToEnemy <= explosionRadius)
            {
                Enemy enemyComponent = enemyObj.GetComponent<Enemy>();
                if (enemyComponent != null)
                {
                    enemyComponent.TakeDamage(damage);
                    float calculatedSlow = 1f - (slowPercentage / 100f);
                    enemyComponent.Freeze(calculatedSlow, freezeTime);
                }
            }
        }
        ReturnToPool();
    }
    void ReturnToPool()
    {
        if (isPooled)
        {
            ObjectPooler.instance.ReturnToPool(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}