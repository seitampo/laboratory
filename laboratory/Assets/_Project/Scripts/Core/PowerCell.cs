using UnityEngine;
namespace Lab
{
    [RequireComponent(typeof(Rigidbody),typeof(Grabbable))]
    public sealed class PowerCell : Interactable
    {
        public GravityManager manager;
        public GravityNode dock;
        public Transform home;
        public override string Hint=>"Взять батарею";
        public Rigidbody Body=>GetComponent<Rigidbody>();
        public Rigidbody Release()
        {
            if(dock){dock.cell=null;dock=null;manager.Refresh();}
            GetComponent<Collider>().enabled=true;
            Body.isKinematic=false;
            return Body;
        }
        public void Park(Transform cradle,bool installed)
        {
            if(!Body.isKinematic){Body.linearVelocity=Vector3.zero;Body.angularVelocity=Vector3.zero;}
            Body.isKinematic=true;
            Body.position=cradle.position;Body.rotation=cradle.rotation;
            GetComponent<Collider>().enabled=!installed;
        }
        public override void Use(bool pressed){if(pressed)manager.player.hand.Carry(this);}
        public bool Target(Transform eye,out GravityNode node)
        {
            node=null;
            float closest=3.2f;
            foreach(var hit in Physics.RaycastAll(eye.position,eye.forward,closest,~0,QueryTriggerInteraction.Ignore)){
                if(hit.rigidbody==Body||hit.distance>closest)continue;
                closest=hit.distance;node=hit.collider.GetComponentInParent<GravityNode>();
            }
            return node && node.CanUseHeld;
        }
    }
}
