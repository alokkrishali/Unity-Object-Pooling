
using System.Collections.Generic;
using UnityEngine;

public class ObjectPoolingManager : MonoBehaviour
{
    public static ObjectPoolingManager Instance;

    [Header("Bullet Pool Settings")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private int poolSize = 20;
    [SerializeField] private Transform poolParent;

    private Queue<GameObject> bulletPool = new Queue<GameObject>();

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        CreatePool();
    }

    private void CreatePool()
    {
        for (int i = 0; i < poolSize; i++)
        {
            GameObject bullet = Instantiate(bulletPrefab, poolParent);
            bullet.SetActive(false);

            bulletPool.Enqueue(bullet);
        }
    }

    // Get bullet from pool
    public GameObject GetBullet()
    {
        if (bulletPool.Count > 0)
        {
            GameObject bullet = bulletPool.Dequeue();
            bullet.SetActive(true);

            return bullet;
        }

        // Create a new bullet if pool is empty
        GameObject newBullet = Instantiate(bulletPrefab, poolParent);
        newBullet.SetActive(true);

        return newBullet;
    }

    // Return bullet back to pool
    public void ReturnBullet(GameObject bullet)
    {
        bullet.SetActive(false);
        bullet.transform.SetParent(poolParent);

        bulletPool.Enqueue(bullet);
    }
}
