using UnityEngine;
public class Bullet : MonoBehaviour
{
    public Transform target;
    public float speed = 10f;
    public int damage = 10;
    public bool isPooled = false;
    void Update()
    {
        if (target == null)
        {
            RemoveBullet();
            return;
        }
        Vector3 direction = target.position - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
        if (Vector3.Distance(transform.position, target.position) < 0.1f)
        {
            HitTarget();
        }
    }
    void HitTarget()
    {
        Enemy enemyComponent = target.GetComponent<Enemy>();
        if (enemyComponent != null)
        {
            enemyComponent.TakeDamage(damage);
        }
        RemoveBullet();
    }
    void RemoveBullet()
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
}