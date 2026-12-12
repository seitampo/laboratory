using UnityEngine;
using UnityEngine.InputSystem;
namespace Lab
{
    public class ImpulseSensor : MonoBehaviour
    {
        public Launcher controller;
        public Rigidbody expected;
        public bool goal;
        void OnTriggerEnter(Collider c){
            if(c.attachedRigidbody!=expected)return;
            expected.isKinematic=true;
            if(!goal)controller.Unlock();
            else controller.Success();
        }
    }
}
