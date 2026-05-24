using System.Collections.Generic;
using UnityEngine;
public class ObjectPooler : MonoBehaviour
{
    public static ObjectPooler instance;
    private Dictionary<string, Queue<GameObject>> poolDictionary;
    void Awake()
    {
        instance = this;
        poolDictionary = new Dictionary<string, Queue<GameObject>>();
    }
    public void CreatePool(GameObject prefab, int poolSize)
    {
        string poolKey = prefab.name;
        if (!poolDictionary.ContainsKey(poolKey))
        {
            poolDictionary.Add(poolKey, new Queue<GameObject>());
            for (int i = 0; i < poolSize; i++)
            {
                GameObject obj = Instantiate(prefab);
                obj.name = prefab.name;
                obj.SetActive(false);
                poolDictionary[poolKey].Enqueue(obj);
            }
        }
    }
    public GameObject SpawnFromPool(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        string poolKey = prefab.name;
        if (!poolDictionary.ContainsKey(poolKey) || poolDictionary[poolKey].Count == 0)
        {
            GameObject newObj = Instantiate(prefab, position, rotation);
            newObj.name = prefab.name;
            return newObj;
        }
        GameObject objectToSpawn = poolDictionary[poolKey].Dequeue();
        objectToSpawn.transform.position = position;
        objectToSpawn.transform.rotation = rotation;
        objectToSpawn.SetActive(true);
        return objectToSpawn;
    }
    public void ReturnToPool(GameObject obj)
    {
        obj.SetActive(false);
        if (poolDictionary.ContainsKey(obj.name))
        {
            poolDictionary[obj.name].Enqueue(obj);
        }
        else
        {
            Destroy(obj);
        }
    }
}