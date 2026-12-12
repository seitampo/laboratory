using UnityEngine;

namespace Lab
{
    public class ChamberIntro : MonoBehaviour
    {
        public Transform head, lens, player;
        public AIVoice voice;
        public BreakableSlab slab;

        void Start()
        {
            voice.Say("start","");
            Invoke(nameof(Hint),60);
        }

        void Hint()
        {
            if (slab.gameObject.activeSelf)
                voice.Say("hint","");
        }

    }
}
