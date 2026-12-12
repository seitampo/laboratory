using UnityEngine;

namespace Lab
{
    public class Ladder : MonoBehaviour
    {
        void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent<PlayerController>(out var player)) {
                if (GetComponent<LadderStep>() && player.transform.position.y > -.25f) return;
                player.climbing = true;
                player.ladderTop = GetComponent<Collider>().bounds.max.y - .08f;
            }
        }

        void OnTriggerExit(Collider other)
        {
            if (other.TryGetComponent<PlayerController>(out var player)) player.climbing = false;
        }
    }
}
