using System.Collections.Generic;
using UnityEngine;
public class PoolManager : MonoBehaviour
{
    public static PoolManager instance;
    public GameObject archerBulletPrefab;
    public GameObject fireballPrefab;
    public GameObject iceballPrefab;
    private Queue<GameObject> archerBulletsPool = new Queue<GameObject>();
    private Queue<GameObject> fireballsPool = new Queue<GameObject>();
    private Queue<GameObject> iceballsPool = new Queue<GameObject>();
    void Awake()
    {
        instance = this;
    }
    public GameObject GetArcherBullet(Vector3 position)
    {
        if (archerBulletsPool.Count > 0)
        {
            GameObject bullet = archerBulletsPool.Dequeue();
            bullet.SetActive(true);
            bullet.transform.position = position;
            return bullet;
        }
        else
        {
            return Instantiate(archerBulletPrefab, position, Quaternion.identity);
        }
    }
    public void ReturnArcherBullet(GameObject bullet)
    {
        bullet.SetActive(false);
        archerBulletsPool.Enqueue(bullet);
    }
    public GameObject GetFireball(Vector3 position)
    {
        if (fireballsPool.Count > 0)
        {
            GameObject fireball = fireballsPool.Dequeue();
            fireball.SetActive(true);
            fireball.transform.position = position;
            return fireball;
        }
        else
        {
            return Instantiate(fireballPrefab, position, Quaternion.identity);
        }
    }
    public void ReturnFireball(GameObject fireball)
    {
        fireball.SetActive(false);
        fireballsPool.Enqueue(fireball);
    }
    public GameObject GetIceball(Vector3 position)
    {
        if (iceballsPool.Count > 0)
        {
            GameObject iceball = iceballsPool.Dequeue();
            iceball.SetActive(true);
            iceball.transform.position = position;
            return iceball;
        }
        else
        {
            return Instantiate(iceballPrefab, position, Quaternion.identity);
        }
    }
    public void ReturnIceball(GameObject iceball)
    {
        iceball.SetActive(false);
        iceballsPool.Enqueue(iceball);
    }
}