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
            voice.Say("start","Доброе утро. Начнём урок.");
            Invoke(nameof(Hint),60);
        }

        void Hint()
        {
            if (slab.gameObject.activeSelf)
                voice.Say("hint","Масса зависит от объёма воды. Энергия — от массы и высоты.");
        }

        void Update()
        {
            var turn = Quaternion.FromToRotation(lens.position - head.position, player.position - head.position);
            head.rotation = Quaternion.Slerp(head.rotation, turn * head.rotation, Time.deltaTime * 2);
        }
    }
}
