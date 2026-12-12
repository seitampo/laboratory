using UnityEngine;

namespace Lab
{
    public class KillZone : MonoBehaviour
    {
        void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent<PlayerController>(out var player))
                player.fader.Transition(player.Respawn);
        }
    }
}
