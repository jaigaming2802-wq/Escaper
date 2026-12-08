
using UnityEngine;

public class FloorDeathZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        CheckpointManager.Instance.PlayerFell();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
            return;

        CheckpointManager.Instance.PlayerFell();
    }
}
