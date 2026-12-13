using UnityEngine;
using UnityEngine.InputSystem;

namespace Lab
{
    // Only installed on the chamber 03 player.
    public class SurfaceDetector : MonoBehaviour
    {
        public enum Phase { Walk, Slide, Coast, Rebound, Adhesive, Drop, Launch }
        public Phase phase;
        public BouncePad trainer, carriage, kicker;
        public StickyWall resin;
        public Transform first,second,checkpoint,sample;
        public Door door;
        public GameObject gate;
        public RailObserver observer;
        public Light contact;
        public int slot;
        public TMPro.TMP_Text scale;
        public bool testing;
        public TrailRenderer trail;
        public Renderer[] lamps;
        public Material lit,unlit;
        public Camera inspection;
        public UnityEngine.UI.RawImage feed;
        public RectTransform preview;
        public Transform finish;
        RenderTexture video;
        float close,lookDown;
        void OnDestroy()
        {
            if(!video)return;
            if(inspection)inspection.targetTexture=null;
            video.Release();
            Destroy(video);
        }
        PlayerController player;
        bool next,won,loading;
        int lane;
        float speed,drift;
        Vector3 velocity;
        Rigidbody probe;
        float probeSpeed,probeTime;
        Phase probePhase;
        Vector3 probeVelocity;
        public bool Ready=>!testing && Mathf.Abs(carriage.transform.position.z-RailZ)<.02f;
        float RailZ=>-6.32f+slot*1.62f;


        void Start()
        {
            player=GetComponent<PlayerController>();
            player.respawned+=ResetMotion;
            probe=sample.GetComponent<Rigidbody>();
            ResetMotion();
            Display();
        }

        void ResetMotion()
        {
            if(won)player.fader.cover.alpha=0;
            contact.intensity=1;
            phase=Phase.Walk;
            velocity=Vector3.zero;
            speed=drift=0;
            player.hand.hud.prompt="";
            player.hand.hud.idle.Progress();
            if(!won){door.Close(true);gate.SetActive(false);}
        }

        public void Adjust(int delta)
        {
            if(!Ready)return;
            slot=Mathf.Clamp(slot+delta,0,4);
            Display();
            player.hand.hud.idle.Progress();
        }

        void Display()
        {
            scale.text=(slot+1).ToString("00");
            for(int i=0;i<lamps.Length;i++)lamps[i].sharedMaterial=i==slot?lit:unlit;
        }

        public void Test()
        {
            if(!Ready)return;
            testing=true;probeTime=0;probeSpeed=4.5f;probePhase=Phase.Slide;
            if(!video){
                video=new RenderTexture(800,450,24);
                feed.texture=inspection.targetTexture=video;
            }
            preview.gameObject.SetActive(true);
            inspection.enabled=true;
            close=Time.time+6;
            sample.position=second.position+Vector3.up*.23f;
            probeVelocity=Vector3.zero;
            sample.gameObject.SetActive(true);
            probe.position=second.position+Vector3.up*.23f;
            trail.Clear();
            observer.Focus(sample,3);
            player.hand.hud.idle.Progress();
        }

        // Fixed-timestep integration shared by the load and the player.
        // The ramp's local Z follows the slope. Sliding friction is 0.02.
        static Vector3 Downhill(Transform ramp,ref float v,float lateral)
        {
            float g=Physics.gravity.magnitude;
            v+=g*(-ramp.forward.y-.02f*ramp.up.y)*Time.fixedDeltaTime;
            return ramp.forward*v+ramp.right*lateral;
        }
        static bool Hit(Vector3 p,Vector3 v,BouncePad pad)
        {
            var d=p-pad.transform.position;
            return v.y<0 && d.y>=-.3f && d.y+v.y*Time.fixedDeltaTime<=.025f &&
                Mathf.Abs(d.x)<pad.halfWidth && Mathf.Abs(d.z)<pad.halfDepth;
        }
        void FixedUpdate()
        {
            var pos=carriage.transform.position;
            pos.z=Mathf.MoveTowards(pos.z,RailZ,Time.fixedDeltaTime*4);
            carriage.transform.position=pos;
            if(!testing)return;
            var p=probe.position-Vector3.up*.23f;
            if(probePhase==Phase.Slide && p.z<=second.position.z-10)probePhase=Phase.Coast;
            if(probePhase==Phase.Slide)probeVelocity=Downhill(second,ref probeSpeed,0);
            else{
                probeVelocity+=Physics.gravity*Time.fixedDeltaTime;
                if(probePhase==Phase.Coast && Hit(p,probeVelocity,carriage)){
                    probeVelocity=carriage.Rebound(probeVelocity);
                    probePhase=Phase.Rebound;
                }
            }
            probe.MovePosition(probe.position+probeVelocity*Time.fixedDeltaTime);
            if((probeTime+=Time.fixedDeltaTime)>4.7f || p.z< -12.1f || p.y< -3){
                sample.gameObject.SetActive(false);testing=false;close=Time.time+.87f;
            }
        }

        bool StartRun(Vector3 p,Vector3 motion,Transform ramp,int n)
        {
            var d=ramp.InverseTransformPoint(p);
            if(d.z<.03f || d.z>5 || Mathf.Abs(d.x)>2.12f || d.y<-.32f || d.y>.36f)return false;
            lane=n;
            speed=Mathf.Max(0,Vector3.Dot(motion,ramp.forward));
            drift=Mathf.Clamp(Vector3.Dot(motion,ramp.right),-1.6f,1.6f);
            phase=Phase.Slide;
            player.hand.hud.idle.Progress();
            return true;
        }

        public bool Step(Rigidbody rb,Vector3 wish,bool jump)
        {
            var p=rb.position;
            float dt=Time.fixedDeltaTime;
            if(phase==Phase.Walk){
                if(!next && p.y>7 && p.y<7.6f && p.z>9.1f){
                    next=true;player.SavePose(checkpoint);
                    observer.Focus(carriage.transform,1.15f);
                }
                if(!StartRun(p,rb.linearVelocity,first,0)&&!StartRun(p,rb.linearVelocity,second,1))return false;
            }
            var ramp=lane==0?first:second;
            var pad=lane==0?trainer:carriage;
            if(phase==Phase.Slide){
                if(Vector3.Dot(p-ramp.position,Vector3.forward)*(lane==0?1:-1)>=10){
                    phase=Phase.Coast;
                }else{
                    var x=ramp.InverseTransformPoint(p).x;
                    drift=Mathf.MoveTowards(drift,Mathf.Clamp(Vector3.Dot(wish,ramp.right),-2.15f,2.15f),dt*3.25f);
                    if(Mathf.Abs(x)>1.71f && x*drift>0)drift=0;
                    velocity=Downhill(ramp,ref speed,drift);
                    rb.linearVelocity=velocity;
                    return true;
                }
            }
            if(phase==Phase.Adhesive){
                float side=Mathf.Clamp(wish.x,-1.6f,1.6f);
                velocity=resin.Slide(p,side);
                if(jump){
                    phase=Phase.Drop;
                    velocity=new(side*.22f,-1.3f,0);
                }
                rb.linearVelocity=velocity;
                return true;
            }
            velocity+=Physics.gravity*dt;
            if(phase==Phase.Coast && Hit(p,velocity,pad)){
                velocity=pad.Rebound(velocity);phase=Phase.Rebound;
            }
            if(phase==Phase.Rebound && lane==1 && resin.Catches(p,velocity)){
                phase=Phase.Adhesive;
                velocity=Vector3.down*.52f;
                contact.intensity=7;lookDown=.46f;
                player.hand.hud.idle.Progress();
            }
            if(phase==Phase.Drop && Hit(p,velocity,kicker)){
                phase=Phase.Launch;
                velocity=kicker.Rebound(velocity);
                observer.Focus(kicker.transform,1);
            }
            if(phase==Phase.Rebound && lane==0 && p.z>9 && p.y<=7.38f && p.y>=7.07f && velocity.y<0){
                phase=Phase.Walk;
                rb.linearVelocity=new(0,-1,2);
                return true;
            }
            if(phase==Phase.Launch && p.z< -16.9f && p.y<=-2.12f && p.y>=-2.55f && velocity.y<0){
                phase=Phase.Walk;won=true;player.SavePose(finish);
                door.Open();gate.SetActive(true);
                rb.linearVelocity=new(0,-1,-2);
                return true;
            }
            rb.linearVelocity=velocity;
            return true;
        }

        void Update()
        {
            if(Time.timeScale<=0 || loading)return;
            if(inspection.enabled && (Time.time>=close || phase!=Phase.Walk || player.Inspecting)){
                inspection.enabled=false;
                preview.gameObject.SetActive(false);
            }
            if(player.Inspecting)return;
            if(phase==Phase.Adhesive && lookDown>0){
                float pitch=Mathf.DeltaAngle(0,player.view.localEulerAngles.x);
                lookDown-=Time.deltaTime;
                if(pitch<54)player.Look(new Vector2(0,-Mathf.Min(54-pitch,Time.deltaTime*96)));
            }
            if(player.GetComponent<LevelLoader>().Leaving){loading=true;if(won){player.fader.cover.alpha=1;player.GetComponent<LevelLoader>().stats.transform.SetAsLastSibling();}return;}
            if(Keyboard.current?.rKey.wasPressedThisFrame==true){player.fader.cover.alpha=0;player.Respawn();}
            player.hand.hud.idle.message=won?"":next?
                "С пробным грузом видно, куда приходится падение.   R — повтор":
                "На льду разгоняет сам склон.   R — повтор";
        }
        void LateUpdate()
        {

            if(won && !loading && player.view.position.y> -2 && player.view.position.z< -19.5f)
                player.fader.cover.alpha=Mathf.SmoothStep(0,1,Mathf.InverseLerp(-20.6f,-22.35f,player.view.position.z));
        }
    }
}
