using UnityEngine;
using DG.Tweening;
using System;
using System.Collections.Generic;

public class FlyingEnemy : MonoBehaviour
{

    [Header("Detection Settings")]
    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private float loseRange = 7f;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float floatingHeight = 1f;
    [SerializeField] private float floatingDuration = 1f;

    [Header("After hitting the ship")]
    [Tooltip("Seconds it backs off after touching the ship, so it does not stay glued to it. 0 = no retreat.")]
    [SerializeField] private float retreatTime = 0.8f;
    [SerializeField] private float retreatDistance = 3f;

    [Header("Avoid overlapping other enemies")]
    [Tooltip("Enemies closer than this push each other apart.")]
    [SerializeField] private float separationRadius = 1.5f;
    [Tooltip("How far each enemy's target point is pushed away from its neighbours.")]
    [SerializeField] private float separationStrength = 3f;

    [Header("Rocks and walls")]
    [Tooltip("Stops the enemy from flying through rocks and walls (it slides along them instead).")]
    [SerializeField] private bool collideWithEnvironment = true;
    [Tooltip("Which layers count as obstacles. The ship, bullets and other enemies are always ignored.")]
    [SerializeField] private LayerMask obstacleLayers = ~0;
    [Tooltip("Small gap kept between the enemy and the surface it touches.")]
    [SerializeField] private float wallSkin = 0.05f;

    // Every enemy that is currently active (pooled enemies register themselves when they are enabled).
    private static readonly List<FlyingEnemy> ActiveEnemies = new List<FlyingEnemy>();

    // Direction this enemy uses to move away when it is exactly on top of another one.
    private float separationAngle;

    private Collider ownCollider;
    private Vector3 lastPosition;
    private readonly RaycastHit[] hitBuffer = new RaycastHit[16];

    private Transform playerTransform;

    private Vector3 startPosition;
    private Tween floatingTween;

    private enum EnemyState
    {
        Idle,
        Chasing,
        Attacking
    }

    private EnemyState currentState = EnemyState.Idle;
    private bool snapFacing;
    private float facingAngle;
    private float retreatUntil;

    private void Awake()
    {
        ownCollider = GetComponentInChildren<Collider>();

        // Moved by DOTween, so a kinematic body is required for the ship to receive the hit.
        Rigidbody body = GetComponent<Rigidbody>();
        if (body == null)
        {
            body = gameObject.AddComponent<Rigidbody>();
        }

        body.isKinematic = true;
        body.useGravity = false;
    }

    private void OnEnable()
    {
        if (!ActiveEnemies.Contains(this))
        {
            ActiveEnemies.Add(this);
        }

        // UnityEngine.Random because this file also has 'using System;'.
        separationAngle = UnityEngine.Random.value * Mathf.PI * 2f;

        if (playerTransform == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerTransform = player.transform;
            }
        }

        // The pool reuses the object. Start does not run again, so the origin is stored here.
        startPosition = transform.position;
        lastPosition = transform.position;
        snapFacing = true;
        retreatUntil = 0f;
        StartFloating();
    }

    private void OnDisable()
    {
        ActiveEnemies.Remove(this);

        // If the tween is still alive, reactivating the enemy continues the previous movement.
        if (floatingTween != null && floatingTween.IsActive())
        {
            floatingTween.Kill();
        }
    }

    void Update()
    {
        if (playerTransform == null)
        {
            return;
        }

        // Backing off after touching the ship.
        if (Time.time < retreatUntil)
        {
            Retreat();
            FacePlayer();
            return;
        }

        float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);

        if (distanceToPlayer <= detectionRange)
        {            
            StartChasing(distanceToPlayer);
        }
        else if (currentState == EnemyState.Chasing && distanceToPlayer > loseRange)
        {
            ReturnToStartPosition();
        }

        // Also while chasing: DOMove does not rotate the transform.
        FacePlayer();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (retreatTime <= 0f || playerTransform == null)
        {
            return;
        }

        if (collision.collider.GetComponentInParent<PlayerHealth>() == null)
        {
            return;
        }

        // Back off for a moment so the enemy does not stay glued to the ship (see Retreat).
        retreatUntil = Time.time + retreatTime;
    }

    // The model's head (local +Z) looks at the player on the XY plane.
    // Up stays toward world up so they do not flip upside down when they turn around.
    private void FacePlayer()
    {
        Vector3 toPlayer = playerTransform.position - transform.position;
        toPlayer.z = 0f;
        if (toPlayer.sqrMagnitude < 0.0001f)
        {
            return;
        }

        float targetAngle = Mathf.Atan2(toPlayer.y, toPlayer.x) * Mathf.Rad2Deg;

        if (snapFacing)
        {
            facingAngle = targetAngle;
            snapFacing = false;
        }
        else
        {
            facingAngle = Mathf.LerpAngle(facingAngle, targetAngle, 12f * Time.deltaTime);
        }

        Vector3 head = new Vector3(Mathf.Cos(facingAngle * Mathf.Deg2Rad), Mathf.Sin(facingAngle * Mathf.Deg2Rad), 0f);
        Vector3 upHint = Mathf.Abs(head.y) > 0.95f ? Vector3.right : Vector3.up;
        transform.rotation = Quaternion.LookRotation(head, upHint);
    }

    private void OnDrawGizmosSelected()
    {
        // Draw detection range
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        // Draw lose range
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, loseRange);
    }

    private void ReturnToStartPosition()
    {
        
        if (floatingTween != null && floatingTween.IsActive())
        {
            floatingTween.Kill();
        }

        // Move back to the starting position
        float distanceToStart = Vector3.Distance(transform.position, startPosition);
        
        float duration = distanceToStart / moveSpeed;

        floatingTween = transform
                    .DOMove(startPosition, duration)
                    .SetEase(Ease.Linear)
                    .OnComplete(() => StartFloating());


    }

    private void StartChasing(float distanceToPlayer)
    {
        currentState = EnemyState.Chasing;
        if (floatingTween != null && floatingTween.IsActive())
        {
            floatingTween.Kill();
        }

        // Move towards the player, with the target pushed away from other enemies
        // so they do not all pile up in the same spot.
        Vector3 destination = playerTransform.position + GetSeparation();
        float duration = Mathf.Max(0.1f, Vector3.Distance(transform.position, destination) / moveSpeed);

        floatingTween = transform
                    .DOMove(destination, duration)
                    .SetEase(Ease.Linear);

    }

    // Recreated every frame (like the chase), so the wall check below can correct the position each time.
    private void Retreat()
    {
        Vector3 away = transform.position - playerTransform.position;
        away.z = 0f;
        if (away.sqrMagnitude < 0.0001f)
        {
            away = Vector3.up;
        }

        if (floatingTween != null && floatingTween.IsActive())
        {
            floatingTween.Kill();
        }

        floatingTween = transform
                    .DOMove(transform.position + away.normalized * retreatDistance, Mathf.Max(0.1f, retreatTime))
                    .SetEase(Ease.Linear);
    }

    private void LateUpdate()
    {
        if (collideWithEnvironment && ownCollider != null)
        {
            KeepOutOfObstacles();
        }

        lastPosition = transform.position;
    }

    // The enemy is moved by DOTween, which ignores colliders. After every move, check the path it just
    // travelled: if a rock or a wall was in the way, stop in front of it and slide along its surface.
    private void KeepOutOfObstacles()
    {
        Vector3 current = transform.position;
        Vector3 delta = current - lastPosition;
        float distance = delta.magnitude;

        if (distance < 0.0001f || distance > 10f)
        {
            return;
        }

        Vector3 direction = delta / distance;
        Bounds bounds = ownCollider.bounds;
        float radius = Mathf.Max(0.05f, Mathf.Min(bounds.extents.x, bounds.extents.y));
        Vector3 origin = lastPosition + (bounds.center - current);

        int count = Physics.SphereCastNonAlloc(origin, radius, direction, hitBuffer, distance + wallSkin,
            obstacleLayers, QueryTriggerInteraction.Ignore);

        bool found = false;
        float nearestDistance = float.MaxValue;
        Vector3 nearestNormal = Vector3.zero;

        for (int i = 0; i < count; i++)
        {
            RaycastHit hit = hitBuffer[i];
            Collider other = hit.collider;

            // Already overlapping something when the move started: nothing to correct from.
            if (hit.distance <= 0f) continue;

            if (other.transform.IsChildOf(transform)) continue;
            if (other.GetComponentInParent<PlayerHealth>() != null) continue;
            if (other.GetComponentInParent<FlyingEnemy>() != null) continue;
            if (other.GetComponentInParent<BulletController>() != null) continue;

            if (hit.distance < nearestDistance)
            {
                found = true;
                nearestDistance = hit.distance;
                nearestNormal = hit.normal;
            }
        }

        if (!found)
        {
            return;
        }

        // Stop just before the surface and keep the rest of the move along it.
        float safeDistance = Mathf.Max(0f, nearestDistance - wallSkin);
        Vector3 stopPosition = lastPosition + direction * safeDistance;
        Vector3 slide = Vector3.ProjectOnPlane(direction * (distance - safeDistance), nearestNormal);
        slide.z = 0f;

        transform.position = stopPosition + slide;
    }

    // Pushes away from every active enemy that is too close. The closer, the stronger.
    private Vector3 GetSeparation()
    {
        Vector3 push = Vector3.zero;

        for (int i = 0; i < ActiveEnemies.Count; i++)
        {
            FlyingEnemy other = ActiveEnemies[i];
            if (other == this)
            {
                continue;
            }

            Vector3 away = transform.position - other.transform.position;
            away.z = 0f;
            float distance = away.magnitude;

            if (distance >= separationRadius)
            {
                continue;
            }

            if (distance < 0.001f)
            {
                // Exactly on top of each other: each enemy picks its own direction.
                away = new Vector3(Mathf.Cos(separationAngle), Mathf.Sin(separationAngle), 0f);
            }
            else
            {
                away /= distance;
            }

            push += away * (1f - Mathf.Clamp01(distance / separationRadius));
        }

        return push * separationStrength;
    }

    private void StartFloating()
    {
        currentState = EnemyState.Idle;
        // Create a floating motion using DOTween
        floatingTween = transform.DOMoveY(startPosition.y + floatingHeight, floatingDuration)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine);
    }
}