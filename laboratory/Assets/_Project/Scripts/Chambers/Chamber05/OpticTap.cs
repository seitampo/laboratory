using UnityEngine;
namespace Lab
{
    public class OpticTap : Interactable
    {
        public LaserBeam beam;
        public bool drain,rail;
        public override string Hint=>rail?"Сдвинуть резервуар":drain?"Удерживать для слива":"Удерживать для наполнения";
        public override void Use(bool pressed){
            if(rail){if(pressed)beam.Shift();return;}
            float old=beam.level;
            beam.level=Mathf.MoveTowards(old,drain?.04f:1.15f,Time.deltaTime*.46f);
            beam.wheel.Rotate(0,(beam.level-old)*345,0,Space.Self);
        }
    }
}
