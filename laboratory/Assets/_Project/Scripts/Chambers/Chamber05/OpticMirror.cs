using UnityEngine;
using UnityEngine.InputSystem;
namespace Lab
{
    public class OpticMirror : MonoBehaviour
    {
        public Manipulator hand;
        public Transform pivot;
        public Vector3 mark;
        Rigidbody body;
        bool held;
        void Awake(){body=GetComponent<Rigidbody>();}
        public void Rotate(int steps){pivot.Rotate(0,steps*15,0,Space.World);}
        void Update(){
            if(hand.Held==body){
                held=true;
                float scroll=Mouse.current?.scroll.ReadValue().y??0;
                if(scroll!=0)Rotate(scroll>0?1:-1);
            }else if(held){
                held=false;
                body.linearVelocity=Vector3.zero;
                if(Vector3.ProjectOnPlane(body.position-mark,Vector3.up).magnitude<1.25f)body.position=mark;
            }
        }
    }
}
