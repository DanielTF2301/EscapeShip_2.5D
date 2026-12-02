using System.Collections.Generic;
using UnityEngine;

// One per level that has shooter enemies. Keeps a pool of EnemyBullet objects and lets any shooter
// fire through EnemyBulletPool.Instance (a prefab cannot reference scene objects, so they find it here).
public class EnemyBulletPool : MonoBehaviour
{
    public static EnemyBulletPool Instance { get; private set; }

    [SerializeField] private EnemyBullet bulletPrefab;
    [SerializeField] private int poolSize = 20;

    readonly List<EnemyBullet> bullets = new List<EnemyBullet>();

    void Awake()
    {
        Instance = this;

        for (int i = 0; i < poolSize; i++)
        {
            bullets.Add(CreateBullet());
        }
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    EnemyBullet CreateBullet()
    {
        EnemyBullet bullet = Instantiate(bulletPrefab, transform);
        bullet.gameObject.SetActive(false);
        return bullet;
    }

    /// <summary>
    /// Fires a bullet from the position along the direction. The pool grows if every bullet is in use.
    /// </summary>
    public void Fire(Vector3 position, Vector3 direction, float speed, int damage)
    {
        EnemyBullet bullet = null;

        for (int i = 0; i < bullets.Count; i++)
        {
            if (!bullets[i].gameObject.activeSelf)
            {
                bullet = bullets[i];
                break;
            }
        }

        if (bullet == null)
        {
            bullet = CreateBullet();
            bullets.Add(bullet);
        }

        bullet.transform.position = position;
        bullet.gameObject.SetActive(true);
        bullet.Launch(direction, speed, damage);
    }
}