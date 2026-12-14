using UnityEngine;
using UnityEngine.InputSystem;
namespace Lab
{
    public sealed class GravityManager : MonoBehaviour
    {
        public PlayerController player;
        public GravityNode field,liftPort,lockA,lockB,reverse,restore,callTop,callBase;
        public PowerCell first,second;
        public Door door;
        public GameObject exit;
        public Rigidbody lift;
        public Transform inner,outer,upperRack,spawn,landing;
        public Light reactor;
        public RailObserver observer;
        public ParticleSystem dust;
        public LineRenderer[] arcs;
        public Transform[] fragments;
        Vector3[] rest;
        int flash=-1;
        public Vector3 gravityDir=>player.gravityDir*player.gravityScale;
        public bool Solved=>lockA.cell && lockB.cell;
        float destination=6,wait;
        bool arrived=true,stopped,upper;
        public Renderer core;
        public Material charged,standby;
        Rigidbody rider;
        Vector3 liftHome;

        void Start()
        {
            rider=player.GetComponent<Rigidbody>();
            liftHome=lift.position;
            rest=System.Array.ConvertAll(fragments,f=>f.position);
            player.respawned+=Recover;
            Refresh();
        }
        void Recover()
        {
            player.gravityScale=field.cell ? .37f:1;

            foreach(var c in new[]{first,second})if(!c.dock)c.Park(c.home,false);
        }
        public void ResetPuzzle()
        {
            player.hand.Drop();
            foreach(var port in new[]{field,liftPort,lockA,lockB})port.cell=null;
            first.dock=second.dock=null;
            second.home=initialRack;
            upper=stopped=false;arrived=true;wait=0;
            lift.position=liftHome;destination=6;
            player.SavePose(spawn);player.Respawn();
            Refresh();
        }
        public Transform initialRack;
        int poweredPorts=-1;
        public void Refresh()
        {
            bool power=field.cell;
            int filled=0;foreach(var n in new[]{field,liftPort,lockA,lockB})if(n.cell)filled++;
            if(poweredPorts>=0&&filled>poweredPorts)LabAudio.Play("power_on");else if(filled<poweredPorts)LabAudio.Play("release");
            poweredPorts=filled;
            player.gravityScale=power && player.gravityDir.y<0 ? .37f:1;
            if(!power && player.gravityDir.y>0)player.TurnGravity(Vector3.down);
            reactor.intensity=power?30:3;
            core.sharedMaterial=power?charged:standby;
            foreach(var n in new[]{field,liftPort,lockA,lockB})n.LightUp(n.cell);
            reverse.LightUp(power);restore.LightUp(power);
            callTop.LightUp(liftPort.cell);callBase.LightUp(liftPort.cell);
            if(Solved){player.SavePose(landing);door.Open();}else door.Close();
            exit.SetActive(Solved);
            player.hand.hud.idle.Progress();
        }
        public void Flip(bool inverted)
        {
            if(!field.cell || inverted==(player.gravityDir.y>0))return;
            var rb=player.GetComponent<Rigidbody>();
            rb.linearVelocity=Vector3.zero;
            player.TurnGravity(inverted?Vector3.up:Vector3.down);
            LabAudio.Play("gravity_flip");
            player.gravityScale=inverted?1:.37f;
            player.hand.hud.idle.Progress();
            observer.Focus(inverted?initialRack:liftPort.transform,2);
            dust.transform.position=player.view.position;
            var force=dust.forceOverLifetime;force.enabled=true;force.y=inverted?12:-8;
            dust.Play();
        }
        public void Call(bool up)
        {
            if(!liftPort.cell || Mathf.Abs(lift.position.y-(up?6:0))<.01f)return;
            destination=up?6:0;stopped=true;wait=0;
        }
        void FixedUpdate()
        {
            var p=rider.position;
            var d=p-lift.position;
            bool aboard=Mathf.Abs(d.x)<1.33f && Mathf.Abs(d.z)<1.32f && d.y>-.14f && d.y<.25f;
            if(player.gravityDir.y>0 && p.y>12.2f)Flip(false);
            if(!upper && p.z>6.25f && p.y>5.94f && p.y<6.15f && player.gravityDir.y<0){
                upper=true;player.SavePose(landing);
                if(!second.Body.isKinematic || second.dock)second.home=upperRack;
            }
            if(liftPort.cell && !Solved){
                float dy=destination-lift.position.y;
                if(Mathf.Abs(dy)>.001f){
                    arrived=false;
                    var next=Vector3.MoveTowards(lift.position,liftHome+Vector3.up*(destination-6),Time.fixedDeltaTime*2.65f);
                    // Carry the rider down as well as up, independent of local gravity.
                    if(aboard && rider.linearVelocity.y<2)
                        rider.position+=next-lift.position;
                    lift.MovePosition(next);
                }else{
                    if(!arrived){arrived=true;stopped=aboard;wait=0;}
                    if(!aboard){wait=0;stopped=false;}
                    else if(!stopped && (wait+=Time.fixedDeltaTime)>.65f)Call(destination<3);
                }
            }
            RecoverCell(first);
            RecoverCell(second);
        }
        void RecoverCell(PowerCell c)
        {
            if(c.Body.isKinematic)return;
            var p=c.transform.position;
            if(p.y>12.4f||p.y< -1.6f){
                if(player.hand.Held==c.Body)player.hand.Drop();
                c.Park(c.home,false);
            }
        }
        bool crossing;
        void LateUpdate()
        {
            // Fade with the distance travelled. The player can back out before the trigger.
            if(!Solved || crossing)return;
            var pos=player.view.position;
            if(pos.z>11.54f && Mathf.Abs(pos.x)<1.7f){
                float t=Mathf.InverseLerp(11.54f,13.18f,pos.z);
                player.fader.cover.alpha=Mathf.SmoothStep(0,1,t);
                if(player.GetComponent<LevelLoader>().Leaving){
                    crossing=true;
                    player.fader.cover.alpha=1;
                    var stats=player.GetComponent<LevelLoader>().stats;
                    if(stats)stats.transform.SetAsLastSibling();
                }
            }
            else if(player.transform.position.y>5.95f && pos.z>10)player.fader.cover.alpha=0;
        }
        void Update()
        {
            if(Time.timeScale==0)return;
            if(!crossing && !player.Inspecting && Keyboard.current?.rKey.wasPressedThisFrame==true){
                if(Solved){player.fader.cover.alpha=0;player.Respawn();}else ResetPuzzle();
            }
            int tick=(int)(Time.time*12);
            if(flash!=tick){
                flash=tick;
                for(int i=0;i<arcs.Length;i++){
                    var arc=arcs[i];
                    arc.enabled=(tick+i*9)%27<3;
                    if(!arc.enabled)continue;
                    for(int j=1;j<10;j++){
                        var offset=new Vector3(0,Mathf.Sin(j*7.7f+tick*8.9f),Mathf.Cos(tick+5.3f*j))*.21f;
                        arc.SetPosition(j,Vector3.Lerp(arc.GetPosition(0),arc.GetPosition(10),j*.1f)+offset);
                    }
                }
            }
            for(int i=0;i<fragments.Length;i++){
                float h=field.cell ? .55f+.23f*Mathf.Sin(Time.time+i):0;
                if(player.gravityDir.y>0)h+=7;
                fragments[i].position=Vector3.MoveTowards(fragments[i].position,rest[i]+Vector3.up*h,Time.deltaTime*(field.cell?1.4f:4));
            }
            float rate=field.cell?1:.12f;
            inner.Rotate(0,48*Time.deltaTime*rate,0);outer.Rotate(0,0,-34*Time.deltaTime*rate);
            var idle=player.hand.hud.idle;
            idle.message=Solved?"":!field.cell&&!upper?"Проверьте питание фиолетового контура.   R — сброс":
                player.gravityDir.y>0?"Поищите вторую батарею на потолке.   R — сброс":
                !upper?"При слабом поле прыжок становится выше.   R — сброс":
                !liftPort.cell?"У шлюза два независимых контакта.   R — сброс":"Встаньте в центр платформы.   R — сброс";
        }
    }
}
