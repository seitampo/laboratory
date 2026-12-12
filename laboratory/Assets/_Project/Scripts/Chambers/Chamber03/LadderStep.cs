using UnityEngine;
using UnityEngine.InputSystem;
namespace Lab
{
    public class LadderStep : MonoBehaviour
    {
        void OnTriggerStay(Collider other){
            if(other.TryGetComponent<PlayerController>(out var p)&&p.climbing&&p.transform.position.y>=.04f){
                p.climbing=false;p.GetComponent<Rigidbody>().linearVelocity=transform.forward*4+Vector3.up*2;
            }
        }
    }
}
