using UnityEngine;
namespace Lab
{
    public sealed class TrackControl : Interactable
    {
        public SurfaceDetector rig;
        public int direction;
        public override string Hint=>!rig.Ready || rig.slot+direction<0 || rig.slot+direction>4?"":
            direction==0?"Пробный груз":direction<0?"Подвинуть дальше":"Подвинуть ближе";
        public override void Use(bool pressed)
        {
            if(!pressed)return;
            if(direction==0)rig.Test();else rig.Adjust(direction);
        }
    }
}
