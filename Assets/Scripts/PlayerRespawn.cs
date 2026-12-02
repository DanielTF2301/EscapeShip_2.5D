using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    private void Start()
    {
        if (!CheckpointManager.TryGetCheckpoint(out Vector3 checkpoint))
        {
            return;
        }

        Rigidbody rb = GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            rb.position = checkpoint;
        }

        transform.position = checkpoint;

        Physics.SyncTransforms();

        Debug.Log("Player respawned at checkpoint: " + checkpoint);
    }
}