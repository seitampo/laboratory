using UnityEngine;
using UnityEngine.InputSystem;
namespace Lab
{
    public class RailCart : Interactable
    {
        public override string Hint=>"Передать импульс";
        public override void Use(bool pressed){
            if(pressed){GetComponent<Rigidbody>().AddForce(Vector3.right*520,ForceMode.Impulse);Sfx.Play("push");}}
    }
}
