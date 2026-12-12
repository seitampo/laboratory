using UnityEngine;
namespace Lab
{
    public class Chamber01 : MonoBehaviour
    {
        public PlayerController player;
        public BreakableSlab slab;
        void FixedUpdate()
        {
            if (slab && slab.gameObject.activeSelf && player.transform.position.y < -1)
                player.Respawn();
        }
    }
}
