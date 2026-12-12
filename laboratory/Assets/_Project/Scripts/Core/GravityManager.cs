using UnityEngine;
using UnityEngine.InputSystem;
namespace Lab
{
    public class GravityManager : MonoBehaviour
    {
        public PlayerController player;
        public GravityNode active;
        public Vector3 gravityDir=Vector3.down;
        public TMPro.TMP_Text status;
        public int inventory,inserted;
        public Door door;
        public GameObject exit;
        public ParticleSystem dust;
        readonly System.Collections.Generic.Queue<float> turns=new();
        void Start(){Narrator.Say("enter");player.respawned+=ResetGravity;}
        void ResetGravity(){active=null;gravityDir=player.gravityDir;}
        public void Switch(GravityNode node)
        {
            active=node;
            var dir=node?-node.transform.up:Vector3.down;
            player.TurnGravity(dir);
            gravityDir=dir;
            turns.Enqueue(Time.time);
            while(turns.Count>0&&Time.time-turns.Peek()>3)turns.Dequeue();
            if(turns.Count>=5){Narrator.Say("too_many_switches");turns.Clear();}
            if(dir.y>.9f){player.Shake();dust.transform.position=player.transform.position;dust.Play();}
            Sfx.Play("gravity");
        }
        void Update()
        {
            if(Time.timeScale==0)return;
            if(Keyboard.current?.rKey.wasPressedThisFrame==true)Switch(null);
            if(Mouse.current?.rightButton.wasPressedThisFrame==true &&
                Physics.Raycast(player.view.position,player.view.forward,out var hit,32,~0,QueryTriggerInteraction.Ignore)){
                var node=hit.collider.GetComponentInParent<GravityNode>();
                if(node)Switch(node);
            }
            status.text=$"ПКМ  /  ПРИТЯЖЕНИЕ    R  /  СБРОС     g = 9.8 м/с²\nБатареи: {inventory}/3     Подключено: {inserted}/3";
        }
    }
}
