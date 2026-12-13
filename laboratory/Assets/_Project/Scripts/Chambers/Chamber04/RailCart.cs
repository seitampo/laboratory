using UnityEngine;
namespace Lab
{
    public sealed class RailCart : Interactable
    {
        public Launcher system;
        public bool swap;
        public override string Hint=>system.ready||system.running?"":swap?"Поменять тележки местами":"Разогнать первую тележку";
        public override void Use(bool pressed){if(pressed)system.TestRail(swap);}
    }
}
