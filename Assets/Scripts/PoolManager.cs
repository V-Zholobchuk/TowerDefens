using System.Collections.Generic; // Потрібно для роботи зі списками/чергами
using UnityEngine;

public class PoolManager : MonoBehaviour
{
    // Це "Сінґлтон". Він дозволяє іншим скриптам легко звертатися до цього менеджера без складних пошуків
    public static PoolManager instance;

    public GameObject archerBulletPrefab; // Шаблон нашого снаряда

    // Це наш "кошик" (черга), де будуть зберігатися вимкнені снаряди
    private Queue<GameObject> archerBulletsPool = new Queue<GameObject>();

    void Awake()
    {
        instance = this; // Налаштовуємо швидкий доступ при старті
    }

    // Цю функцію ми будемо викликати ЗАМІСТЬ Instantiate
    public GameObject GetArcherBullet(Vector3 position)
    {
        // Якщо в кошику є хоча б один снаряд
        if (archerBulletsPool.Count > 0)
        {
            GameObject bullet = archerBulletsPool.Dequeue(); // Дістаємо його
            bullet.SetActive(true); // Вмикаємо (робимо видимим)
            bullet.transform.position = position; // Ставимо на місце пострілу
            return bullet;
        }
        else
        {
            // Якщо кошик порожній (усі снаряди зараз летять), комп'ютеру доведеться створити новий
            return Instantiate(archerBulletPrefab, position, Quaternion.identity);
        }
    }

    // Цю функцію ми будемо викликати ЗАМІСТЬ Destroy
    public void ReturnArcherBullet(GameObject bullet)
    {
        bullet.SetActive(false); // Просто ховаємо снаряд
        archerBulletsPool.Enqueue(bullet); // І кладемо назад у кошик
    }
}