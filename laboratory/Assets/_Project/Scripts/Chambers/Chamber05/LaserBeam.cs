using UnityEngine;
using UnityEngine.InputSystem;
namespace Lab
{
    public class LaserBeam : MonoBehaviour
    {
        public PlayerController player;
        public LineRenderer[] lines;
        public Transform source,wheel,liquid,carriage,locker,relay;
        public BoxCollider water,prism,receiver,photocell;
        public Renderer lamps,relayLamp,lockLight;
        public Material lit;
        public Light port;
        public Door door;
        public GameObject gate;
        public RailObserver observer;
        public float level=.25f,charge;
        public bool split,through,hit,unlocked,blocked;
        public OpticMirror[] optics;
        public TMPro.TMP_Text meter;
        float previous=-1,activation,destination;
        bool powered;
        Vector3 initial,scale;
        readonly RaycastHit[] contacts=new RaycastHit[64];
        void OnEnable()=>Narrator.Requested+=Notice;
        void OnDisable()=>Narrator.Requested-=Notice;
        void Notice(string key){if(key=="inspect.05.watched")observer.Focus(player.view,4);}
        void Start(){
            Narrator.Say("enter");destination=carriage.position.x;
            initial=liquid.localPosition;scale=liquid.localScale;
        }
        public void Shift(){
            destination=destination<-2?-1.1f:-3.18f;
        }
        static Vector3 Bend(Vector3 d,Vector3 normal,float ratio){
            float c=-Vector3.Dot(d,normal);
            float k=1-ratio*ratio*(1-c*c);
            return k<0?Vector3.Reflect(d,normal):ratio*d+(ratio*c-Mathf.Sqrt(k))*normal;
        }
        void Trace(int channel,Vector3 p,Vector3 d){
            var line=lines[channel];line.positionCount=1;line.SetPosition(0,p);
            bool wet=false;
            for(int i=0;i<12;i++){
                RaycastHit best=default;float distance=40;
                int count=Physics.RaycastNonAlloc(p,d,contacts,40,~0,QueryTriggerInteraction.Collide);
                for(int j=0;j<count;j++){
                    var contact=contacts[j];var c=contact.collider;
                    if(c.isTrigger&&c!=prism&&c!=water&&c!=receiver&&c!=photocell)continue;
                    if(c!=water&&c.transform.IsChildOf(carriage))continue;
                    if(c.GetComponentInParent<OpticTap>())continue;
                    if(contact.distance<distance){best=contact;distance=contact.distance;}
                }
                var end=p+d*distance;
                line.positionCount++;line.SetPosition(line.positionCount-1,end);
                if(!best.collider)break;
                if(best.collider.GetComponentInParent<PlayerController>()){blocked=true;break;}
                if(best.collider==photocell){powered=channel==0;break;}
                if(best.collider==prism&&channel==0&&unlocked){
                    split=true;
                    // The red channel is the calibrated reference axis of this optical assembly.
                    for(int j=1;j<=3;j++)Trace(j,end+d*.015f,Quaternion.Euler(0,(j-1)*16,0)*d);
                    break;
                }
                if(best.collider==receiver){if(channel==1&&wet){hit=through=true;}break;}
                if(best.collider==water){
                    var inside=Bend(d,best.normal,1/1.33f);
                    if(!water.Raycast(new Ray(end+inside*4,-inside),out var exit,4))break;
                    end=exit.point;line.positionCount++;line.SetPosition(line.positionCount-1,end);
                    d=Bend(inside,-exit.normal,1.33f);wet=true;
                }else if(best.collider.gameObject.layer==3&&best.collider.GetComponentInParent<OpticMirror>())
                    d=Vector3.Reflect(d,best.normal);
                else break;
                p=end+d*.028f;
            }
        }
        void FixedUpdate(){
            float dt=Time.fixedDeltaTime;
            if(unlocked){
                relay.position=Vector3.MoveTowards(relay.position,new(-3,-1.83f,-2),dt*2.3f);
                locker.position=Vector3.MoveTowards(locker.position,new(2.8f,3.15f,-2.92f),dt*2.3f);
            }
            var next=Vector3.MoveTowards(carriage.position,new(destination,0,4),dt*1.7f);
            if(next!=carriage.position){
                bool free=true;
                foreach(var c in Physics.OverlapBox(next+Vector3.up*.86f,new(1,.76f,.50f),carriage.rotation,~0,QueryTriggerInteraction.Ignore))
                    if(!c.transform.IsChildOf(carriage)){free=false;break;}
                if(free)carriage.position=next;
            }
            if(!Mathf.Approximately(previous,level)){
                previous=level;
                var v=scale;v.y*=level/.5f;liquid.localScale=v;
                liquid.localPosition=initial;
                water.size=new(1.86f,level,.86f);water.center=new(0,.19f+level*.5f,0);
                meter.text=$"{level:0.00} м";
            }
            Physics.SyncTransforms();
            foreach(var line in lines)line.positionCount=0;
            hit=powered=split=through=blocked=false;Trace(0,source.position,source.forward);
            if(!unlocked){
                activation=powered?activation+dt:0;
                if(activation>.55f){
                    unlocked=true;relayLamp.sharedMaterial=lockLight.sharedMaterial=lit;
                    player.hand.hud.idle.Progress();player.hand.hud.idle.message="Красный фильтр пропускает только один цвет. Вода смещает луч в сторону.";
                    observer.Focus(locker,2);Narrator.Say("unlock");
                }
            }
            port.color=hit?Color.green:Color.red;
            port.intensity=hit?2.6f:1.15f;
            if(gate.activeSelf)return;
            charge=hit?charge+dt:0;
            if(charge>1.15f){LabAudio.PlayAt("charge",port.transform.position);gate.SetActive(true);door.Open();lamps.sharedMaterial=lit;Narrator.Say("success");}
        }
        void LateUpdate(){
            if(Time.timeScale==0||player.Inspecting)return;
            var k=Keyboard.current;
            if(k!=null&&k.rKey.wasPressedThisFrame){
                player.hand.Drop();foreach(var optic in optics)optic.ResetPose();
            }
        }
    }
}
