using UnityEngine;

// Add it to a flying enemy (next to FlyingEnemy) to make it shoot at the ship while it chases it.
// It needs an EnemyBulletPool in the level. It only shoots when the ship is in range and, if
// Require Line Of Sight is on, when no rock or wall is in the way.
public class EnemyShooter : MonoBehaviour
{
    [Header("Shooting")]
    [SerializeField] private float shootRange = 10f;
    [SerializeField] private float fireInterval = 2f;
    [Tooltip("Seconds after appearing before the first shot, so the player has time to react.")]
    [SerializeField] private float firstShotDelay = 0.8f;
    [SerializeField] private bool requireLineOfSight = true;

    [Header("Bullet")]
    [Tooltip("The ship's maximum speed is 6.5. A bit faster than that can still be dodged.")]
    [SerializeField] private float bulletSpeed = 9f;
    [SerializeField] private int bulletDamage = 1;
    [Tooltip("Optional. An empty child at the front of the model where the bullets come out. If empty, they come out of the center.")]
    [SerializeField] private Transform muzzle;
    [SerializeField] private AudioClip shootClip;

    Transform player;
    float nextShotTime;
    readonly RaycastHit[] hits = new RaycastHit[8];

    // Enemies are reused (SetActive), so the timer restarts every time they come back.
    void OnEnable()
    {
        nextShotTime = Time.time + firstShotDelay;
    }

    void Update()
    {
        if (player == null)
        {
            PlayerHealth ship = FindAnyObjectByType<PlayerHealth>();
            if (ship != null)
            {
                player = ship.transform;
            }

            return;
        }

        if (Time.time < nextShotTime) return;

        Vector3 origin = muzzle != null ? muzzle.position : transform.position;
        Vector3 toPlayer = player.position - origin;
        toPlayer.z = 0f;
        float distance = toPlayer.magnitude;

        if (distance > shootRange || distance < 0.01f) return;
        if (requireLineOfSight && !HasLineOfSight(origin, toPlayer / distance, distance)) return;

        Fire(origin, toPlayer / distance);
        nextShotTime = Time.time + fireInterval;
    }

    void Fire(Vector3 origin, Vector3 direction)
    {
        // No pool in this level: nothing to fire with.
        if (EnemyBulletPool.Instance == null) return;

        EnemyBulletPool.Instance.Fire(origin, direction, bulletSpeed, bulletDamage);
        VolumeManager.PlaySfxAtPoint(shootClip, origin);
    }

    // True if the first thing in the way (ignoring itself and other enemies) is the ship.
    bool HasLineOfSight(Vector3 origin, Vector3 direction, float distance)
    {
        int count = Physics.RaycastNonAlloc(origin, direction, hits, distance, ~0, QueryTriggerInteraction.Ignore);

        float nearest = float.MaxValue;
        Collider nearestCollider = null;

        for (int i = 0; i < count; i++)
        {
            Collider other = hits[i].collider;

            if (other.transform.IsChildOf(transform)) continue;
            if (other.GetComponentInParent<FlyingEnemy>() != null) continue;

            if (hits[i].distance < nearest)
            {
                nearest = hits[i].distance;
                nearestCollider = other;
            }
        }

        return nearestCollider == null || nearestCollider.GetComponentInParent<PlayerHealth>() != null;
    }

    // Select the enemy in the Scene view to see its shooting range.
    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.3f, 0.6f);
        Gizmos.DrawWireSphere(transform.position, shootRange);
    }
}