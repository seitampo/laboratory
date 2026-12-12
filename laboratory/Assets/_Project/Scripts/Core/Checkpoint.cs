using UnityEngine;

namespace Lab
{
    public class Checkpoint : MonoBehaviour
    {
        void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent<PlayerController>(out var player)) player.SavePose(transform);
        }
    }
}
