using UnityEngine;
using UnityEngine.InputSystem;
namespace Lab
{
    public class LaserBeam : MonoBehaviour
    {
        public PlayerController player;
        public LineRenderer[] lines;
        public Transform source,wheel,liquid;
        public BoxCollider water,prism,receiver;
        public Renderer lamps;
        public Material lit;
        public Door door;
        public GameObject gate;
        public float level=.25f,charge;
        public TMPro.TMP_Text hud;
        public bool split,through,hit;
        float previous;
        int mask;
        Vector3 initial,scale;
        void Start(){
            Narrator.Say("enter");mask=LayerMask.GetMask("Mirror","Water","Default");
            initial=liquid.localPosition;scale=liquid.localScale;previous=-1;
        }
        static Vector3 Bend(Vector3 d,Vector3 normal,float ratio){
            float c=-Vector3.Dot(d,normal);
            float k=1-ratio*ratio*(1-c*c);
            return k<0?Vector3.Reflect(d,normal):ratio*d+(ratio*c-Mathf.Sqrt(k))*normal;
        }
        void Trace(int channel,Vector3 p,Vector3 d){
            var line=lines[channel];line.positionCount=1;line.SetPosition(0,p);
            for(int i=0;i<10;i++){
                RaycastHit best=default;float distance=40;
                foreach(var contact in Physics.RaycastAll(p,d,40,mask,QueryTriggerInteraction.Collide)){
                    var c=contact.collider;
                    if(c.isTrigger&&c!=prism&&c!=water&&c!=receiver||c.GetComponent<PlayerController>())continue;
                    if(contact.distance<distance){best=contact;distance=contact.distance;}}
                var end=p+d*distance;
                var delta=player.transform.position+Vector3.up*.83f-p;
                if((delta-d*Mathf.Clamp(Vector3.Dot(delta,d),0,distance)).magnitude<.37f)
                    player.GetComponent<Rigidbody>().AddForce(d*1.1f,ForceMode.VelocityChange);
                line.positionCount++;line.SetPosition(line.positionCount-1,end);
                if(!best.collider)break;
                if(best.collider==prism&&channel==0){
                    split=true;
                    for(int j=1;j<=3;j++)Trace(j,prism.transform.position,Quaternion.Euler(0,46-j*16,0)*d);
                    break;}
                if(best.collider==receiver){if(channel==1)hit=true;break;}
                if(best.collider==water){
                    through=true;var inside=Bend(d,best.normal,1/1.33f);
                    if(!water.Raycast(new Ray(end+inside*4,-inside),out var exit,4))break;
                    end=exit.point;line.positionCount++;line.SetPosition(line.positionCount-1,end);
                    d=Bend(inside,-exit.normal,1.33f);
                }else if(best.collider.gameObject.layer==LayerMask.NameToLayer("Mirror"))
                    d=Vector3.Reflect(d,best.normal);
                else break;
                p=end+d*.04f;
            }
        }
        void FixedUpdate(){
            if(!Mathf.Approximately(previous,level)){
                previous=level;
                var v=scale;v.y*=level/.5f;liquid.localScale=v;
                liquid.localPosition=initial;
                liquid.position+=Vector3.up*(water.transform.position.y+.19f-liquid.GetComponent<Renderer>().bounds.min.y);
                water.size=new(1.86f,level,.86f);water.center=new(0,.19f+level*.5f,0);
            }
            foreach(var line in lines)line.positionCount=0;
            bool was=hit;hit=split=through=false;Trace(0,source.position,source.forward);
            if(!hit&&was&&!gate.activeSelf)Narrator.Say("fail");
            charge=hit?charge+Time.fixedDeltaTime:0;
            if(hit&&!gate.activeSelf)lamps.material.SetColor("_EmissionColor",Color.red*charge*8);
            if(charge>.5f&&!gate.activeSelf){gate.SetActive(true);door.Open();lamps.sharedMaterial=lit;Sfx.Play("light");Narrator.Say("success");}
            hud.text=$"ЛКМ  /  ЗЕРКАЛО     КОЛЕСО  /  15°     Вода {level:0.00} м     n = 1.33";
        }
    }
}
