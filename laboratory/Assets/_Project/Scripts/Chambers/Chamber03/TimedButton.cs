using UnityEngine;
using UnityEngine.InputSystem;
namespace Lab
{
    public class TimedButton : MonoBehaviour
    {
        public Door door;
        public GameObject gate;
        public TMPro.TMP_Text display,hud;
        public SlowBridge bridge;
        public SurfaceDetector surface;
        public float duration=6,remaining;
        void Start(){Narrator.Say("enter");}
        void OnTriggerEnter(Collider other){if(other.GetComponent<PlayerController>())Press();}
        public void Press(){remaining=duration;door.Open();gate.SetActive(true);bridge.extending=true;Sfx.Play("button");}
        void Update(){
            if(remaining>0 && (remaining-=Time.deltaTime)<=0){
                remaining=0;door.Close();gate.SetActive(false);bridge.extending=false;Narrator.Say("fail");}
            display.text=remaining>0?remaining.ToString("0.00"):"06.00";
            display.color=remaining>0&&remaining<2?Color.red:Color.cyan;
            hud.text=$"SHIFT  /  РАЗБЕГ     μ = {(surface.icy?.02f:.4f):0.00}      {surface.GetComponent<Rigidbody>().linearVelocity.magnitude:0.0} м/с";
        }
    }
}
