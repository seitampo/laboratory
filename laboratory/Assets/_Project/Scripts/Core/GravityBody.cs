using UnityEngine;
using UnityEngine.InputSystem;
namespace Lab
{
    [RequireComponent(typeof(Rigidbody))]
    public class GravityBody : MonoBehaviour
    {
        public GravityManager manager;
        Rigidbody body;
        void Awake(){body=GetComponent<Rigidbody>();body.useGravity=false;}
        void FixedUpdate(){if(!body.isKinematic)body.AddForce(manager.gravityDir*9.81f,ForceMode.Acceleration);}
    }
}
