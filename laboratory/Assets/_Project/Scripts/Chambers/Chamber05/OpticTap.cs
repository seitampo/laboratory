using UnityEngine;
using UnityEngine.InputSystem;
namespace Lab
{
    public class OpticTap : Interactable
    {
        public LaserBeam beam;
        public bool drain;
        public override string Hint=>drain?"Удерживать — слив":"Удерживать — наполнить";
        public override void Use(bool pressed){
            beam.level=Mathf.MoveTowards(beam.level,drain?.04f:1.15f,Time.deltaTime*.46f);
            beam.wheel.Rotate(0,Time.deltaTime*(drain?-160:160),0);
            if(pressed)Sfx.Play("water");
        }
    }
}
