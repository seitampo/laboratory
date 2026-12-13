using UnityEngine;
namespace Lab
{
    public sealed class ImpulseSensor : MonoBehaviour
    {
        public Launcher controller;
        void OnTriggerEnter(Collider c){
            if(c.attachedRigidbody==controller.cube && controller.flying && controller.cube.linearVelocity.y<0)
                controller.Success();
        }
    }
}
