using UnityEngine;

// Put it on an object with a Collider. It works in both ways:
//  - Is Trigger ON: the ship activates it by passing through.
//  - Is Trigger OFF (solid): the ship activates it by touching it.
// When activated, it becomes the respawn point for this level.
// The ship reappears ABOVE the top of the checkpoint (measured from its collider, so it does not
// depend on where the model's pivot is), or at Respawn Point if you set one.
[RequireComponent(typeof(Collider))]
public class Checkpoint : MonoBehaviour
{
    [Tooltip("Optional. Exact place where the ship reappears (for example an empty child above the checkpoint). If empty, it is calculated above the top of the checkpoint.")]
    [SerializeField] private Transform respawnPoint;

    [Tooltip("Used when Respawn Point is empty: height above the TOP of the checkpoint where the ship reappears.")]
    [SerializeField] private float respawnHeightAboveTop = 1.5f;

    [Header("Feedback (optional)")]
    [SerializeField] private AudioClip activateClip;
    [SerializeField] private ParticleSystem activateParticles;

    bool activated;

    void OnTriggerEnter(Collider other)
    {
        Activate(other);
    }

    void OnCollisionEnter(Collision collision)
    {
        Activate(collision.collider);
    }

    void Activate(Collider other)
    {
        if (activated) return;

        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();

        if (player == null) return;

        Vector3 position = GetRespawnPosition(other, player.transform);

        if (CheckpointManager.IsCurrent(position))
        {
            activated = true;
            return;
        }

        activated = true;

        CheckpointManager.SetCheckpoint(position);

        if (activateParticles != null)
        {
            activateParticles.Play();
        }

        if (activateClip != null)
        {
            VolumeManager.PlaySfxAtPoint(activateClip, transform.position);
        }

        Debug.Log("Checkpoint reached");
    }

    Vector3 GetRespawnPosition(Collider playerCollider, Transform player)
    {
        if (respawnPoint != null)
        {
            return respawnPoint.position;
        }

        Collider own = GetComponent<Collider>();

        Bounds checkpointBounds = own.bounds;

        Collider[] playerColliders = player.GetComponentsInChildren<Collider>();

        float lowestPoint = float.MaxValue;
        float centerX = 0f;
        int count = 0;

        foreach (Collider col in playerColliders)
        {
            if (!col.enabled || col.isTrigger) continue;

            Bounds playerBounds = col.bounds;

            lowestPoint = Mathf.Min(lowestPoint, playerBounds.min.y);
            centerX += playerBounds.center.x;
            count++;
        }

        if (count == 0)
        {
            lowestPoint = playerCollider.bounds.min.y;
            centerX = playerCollider.bounds.center.x;
            count = 1;
        }

        float offsetY = lowestPoint - player.position.y;
        float offsetX = (centerX / count) - player.position.x;

        float targetY = checkpointBounds.max.y + respawnHeightAboveTop - offsetY;
        float targetX = checkpointBounds.center.x - offsetX;

        return new Vector3(targetX, targetY, player.position.z);
    }
}