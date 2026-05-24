using UnityEngine;
public class Fireball : MonoBehaviour
{
    [Header("Налаштування Магії")]
    public float speed = 7f; 
    public float explosionRadius = 1.5f;
    public int damage = 20;
    [Header("Ефекти")]
    public GameObject explosionEffectPrefab;
    [HideInInspector]
    public Transform target;
    public bool isPooled = false;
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
        if (Vector2.Distance(transform.position, targetLastPos) < 0.1f)
        {
            Explode();
        }
    }
    void OnEnable()
    {
        target = null;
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
                    Debug.Log("Ворог спалений! Відстань до нього була: " + distanceToEnemy);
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
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}