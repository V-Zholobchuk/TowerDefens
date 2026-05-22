using System.Collections.Generic;
using UnityEngine;

public class ObjectPooler : MonoBehaviour
{
    public static ObjectPooler instance;

    // Словник, де ключ - це ім'я префабу, а значення - черга готових об'єктів
    private Dictionary<string, Queue<GameObject>> poolDictionary;

    void Awake()
    {
        instance = this;
        poolDictionary = new Dictionary<string, Queue<GameObject>>();
    }

    // Функція для створення запасу ворогів на старті
    public void CreatePool(GameObject prefab, int poolSize)
    {
        string poolKey = prefab.name;

        if (!poolDictionary.ContainsKey(poolKey))
        {
            poolDictionary.Add(poolKey, new Queue<GameObject>());

            for (int i = 0; i < poolSize; i++)
            {
                GameObject obj = Instantiate(prefab);
                obj.name = prefab.name; // Залишаємо чисте ім'я без "(Clone)"
                obj.SetActive(false);   // Ховаємо об'єкт
                poolDictionary[poolKey].Enqueue(obj);
            }
        }
    }

    // Функція замість Instantiate
    public GameObject SpawnFromPool(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        string poolKey = prefab.name;

        // Якщо пулу немає або він порожній - створюємо нового (підстраховка)
        if (!poolDictionary.ContainsKey(poolKey) || poolDictionary[poolKey].Count == 0)
        {
            GameObject newObj = Instantiate(prefab, position, rotation);
            newObj.name = prefab.name;
            return newObj;
        }

        // Дістаємо об'єкт з гаража
        GameObject objectToSpawn = poolDictionary[poolKey].Dequeue();

        objectToSpawn.transform.position = position;
        objectToSpawn.transform.rotation = rotation;
        objectToSpawn.SetActive(true); // Вмикаємо його на карті

        return objectToSpawn;
    }

    // Функція замість Destroy
    public void ReturnToPool(GameObject obj)
    {
        obj.SetActive(false); // Вимикаємо

        if (poolDictionary.ContainsKey(obj.name))
        {
            poolDictionary[obj.name].Enqueue(obj); // Повертаємо в чергу
        }
        else
        {
            Destroy(obj); // Якщо щось пішло не так
        }
    }
}