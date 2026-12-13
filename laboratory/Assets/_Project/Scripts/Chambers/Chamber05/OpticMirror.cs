using UnityEngine;
using UnityEngine.InputSystem;
namespace Lab
{
    public class OpticMirror : MonoBehaviour
    {
        public Manipulator hand;
        public Transform pivot;
        Rigidbody body;
        Vector3 initial;
        Quaternion start;
        bool held;
        void Awake(){body=GetComponent<Rigidbody>();initial=body.position;if(pivot)start=pivot.localRotation;}
        public void Rotate(int steps){if(pivot)pivot.Rotate(0,steps*5,0,Space.World);}
        public void ResetPose(){
            body.position=initial;body.linearVelocity=Vector3.zero;
            if(pivot)pivot.localRotation=start;
        }
        void LateUpdate(){
            if(Time.timeScale==0)return;
            bool carrying=hand.Held==body;
            if(held&&!carrying)body.linearVelocity=Vector3.zero;
            held=carrying;
            if(body.position.y<-2)ResetPose();
            if(!pivot)return;
            if(!held&&(hand.Held||!Physics.Raycast(hand.transform.position,hand.transform.forward,out var hit,3,~0,QueryTriggerInteraction.Ignore)||hit.rigidbody!=body))return;
            float scroll=Mouse.current?.scroll.ReadValue().y??0;
            if(scroll!=0)Rotate(scroll>0?1:-1);
            hand.hud.prompt=held?"ЛКМ  Поставить     Колесо  Повернуть":"ЛКМ  Взять     Колесо  Повернуть";
        }
    }
}
