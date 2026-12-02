using UnityEngine;

[RequireComponent(typeof(Collider))]
public class EnemyBullet : MonoBehaviour
{
    [SerializeField] private float lifeTime = 4f;

    Vector3 velocity;
    int damage;
    float dieAt;
    bool consumed;
    Rigidbody body;
    TrailRenderer trail;

    void Awake()
    {
        GetComponent<Collider>().isTrigger = true;

        body = GetComponent<Rigidbody>();
        if (body == null)
        {
            body = gameObject.AddComponent<Rigidbody>();
        }

        body.isKinematic = true;
        body.useGravity = false;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;

        trail = GetComponentInChildren<TrailRenderer>();
    }

    public void Launch(Vector3 direction, float speed, int damageAmount)
    {
        velocity = direction.normalized * speed;
        damage = damageAmount;
        consumed = false;
        dieAt = Time.time + lifeTime;

        if (velocity.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.LookRotation(Vector3.forward, velocity);
        }

        if (trail != null)
        {
            trail.Clear();
        }
    }

    void FixedUpdate()
    {
        if (Time.time >= dieAt)
        {
            gameObject.SetActive(false);
            return;
        }

        body.MovePosition(body.position + velocity * Time.fixedDeltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        if (consumed || other.isTrigger) return;

        if (other.GetComponentInParent<FlyingEnemy>() != null) return;
        if (other.GetComponentInParent<EnemyBullet>() != null) return;
        if (other.GetComponentInParent<BulletController>() != null) return;

        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();

        if (player != null)
        {
            player.TakeDamage(damage);
        }

        consumed = true;
        gameObject.SetActive(false);
    }
}