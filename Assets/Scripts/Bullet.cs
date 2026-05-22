using UnityEngine;

public class Bullet : MonoBehaviour
{
    public Transform target; // За ким летимо
    public float speed = 10f; // Швидкість снаряда
    public int damage = 10; // Шкода від снаряда
    public bool isPooled = false; // Чи потрібно повертати цей снаряд у кошик?
    void Update()
    {
        // Якщо ціль зникла (наприклад, її вбила інша вежа) - знищуємо снаряд
        if (target == null)
        {
            RemoveBullet();
            return;
        }
        Vector3 direction = target.position - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        // Летимо до цілі
        transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);

        // Якщо долетіли (відстань дуже мала)
        if (Vector3.Distance(transform.position, target.position) < 0.1f)
        {
            HitTarget();
        }
    }

    void HitTarget()
    {
        // Намагаємося взяти скрипт Enemy у того, в кого ми влучили
        Enemy enemyComponent = target.GetComponent<Enemy>();

        // Якщо такий скрипт є, наносимо 10 одиниць шкоди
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
            PoolManager.instance.ReturnArcherBullet(gameObject); // Повертаємо
        }
        else
        {
            // Знищуємо об'єкт кулі назавжди!
            Destroy(gameObject);
        }
    }
}