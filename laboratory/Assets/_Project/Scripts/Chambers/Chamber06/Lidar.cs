using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Lab
{
    public sealed class Lidar : Interactable
    {
        public PlayerController player;
        public Door door;
        public GameObject gate,indicator,writing;
        public Transform handle;
        public Transform[] nosings;
        public RailObserver observer;
        public EchoCloud dots,ring;
        public TMPro.TMP_Text hud;
        public Material black;
        public Material handInk;
        public Renderer[] beacons;
        public Collider[] steel,glass;
        public bool dark,solved;
        public int pulses;
        float nextFan,nextRing;
        int shown=-1;
        const float Recharge=3.6f;
        readonly HashSet<Collider> metal=new(),windows=new();
        readonly List<(Renderer surface,Material[] materials)> originals=new();
        readonly List<(Light light,float power)> lights=new();
        Inscription[] marks;
        readonly Dictionary<Renderer,Material> cuts=new();
        public override string Hint=>dark?"Восстановить питание":"";

        IEnumerator Start(){
            Narrator.Say("enter");
            metal.UnionWith(steel);windows.UnionWith(glass);
            marks=writing.GetComponentsInChildren<Inscription>(true);
            foreach(var mark in marks){
                foreach(var r in mark.GetComponentsInChildren<MeshRenderer>())cuts[r]=r.sharedMaterial;
                mark.gameObject.SetActive(false);
            }
            hud.transform.parent.gameObject.SetActive(false);
            player.respawned+=Reorient;
            yield return new WaitForSeconds(3.2f);
            observer.enabled=false;
            foreach(var lamp in FindObjectsByType<Light>()){
                if(!lamp.enabled)continue;
                lights.Add((lamp,lamp.intensity));lamp.enabled=false;
            }
            var exempt=new HashSet<Renderer>(beacons);
            var masks=new Dictionary<int,Material[]>();
            foreach(var r in FindObjectsByType<Renderer>()){
                if(!r||r.transform.IsChildOf(player.transform)||exempt.Contains(r))continue;
                var mats=r.sharedMaterials;
                originals.Add((r,mats));
                if(!masks.TryGetValue(mats.Length,out var cover))
                    masks[mats.Length]=cover=Enumerable.Repeat(black,mats.Length).ToArray();
                r.sharedMaterials=cover;
            }
            foreach(var pair in cuts){
                pair.Key.enabled=pair.Key.name=="Grooves";
                if(pair.Key.enabled)pair.Key.sharedMaterial=handInk;
            }
            RenderSettings.fog=false;dark=player.hand.scanning=true;
            hud.transform.parent.gameObject.SetActive(true);
            Narrator.Say("lights_out");
            Sweep(true,12500);
        }
        void OnDestroy(){if(player)player.respawned-=Reorient;}
        void Reorient(){
            if(!dark)return;
            nextRing=0;Sweep(true,10500);
        }
        void Update(){
            if(!dark||Time.timeScale==0)return;
            hud.transform.parent.gameObject.SetActive(!player.Inspecting);
            if(player.Inspecting)return;
            var mouse=Mouse.current;
            if(mouse!=null){
                if(mouse.rightButton.wasPressedThisFrame&&Time.time>=nextRing){
                    Sweep(true,14000);nextRing=Time.time+Recharge;
                }else if(mouse.leftButton.isPressed&&Time.time>=nextFan){
                    Sweep(false,1056);nextFan=Time.time+.15f;
                }
            }
            int remaining=Mathf.Max(0,Mathf.CeilToInt(nextRing-Time.time));
            if(shown==remaining)return;
            shown=remaining;
            hud.text="ЛКМ   Сканировать       ПКМ   "+(remaining>0?$"Импульс через {remaining} с":"Круговой импульс");
        }
        public void Sweep(bool radial,int samples){
            if(!dark)return;
            var cloud=radial?ring:dots;
            cloud.Begin();pulses++;
            Transform eye=player.view;
            var origin=eye.position;
            float phase=pulses*1.773f;
            for(int i=0;i<samples;i++){
                float u=(i+.5f)/samples;
                float a=i*2.39996323f+phase;
                Vector3 dir;
                if(radial){
                    float y=u*1.82f-1;
                    float r=Mathf.Sqrt(1-y*y);
                    dir=new(r*Mathf.Cos(a),y,r*Mathf.Sin(a));
                }else{
                    // Successive sweeps interleave horizontal scan lines.
                    float x=((i%44)+Mathf.Repeat(pulses*.618f+.19f*Mathf.Sin(a),1))/44;
                    float y=((i/44)+Mathf.Repeat(pulses*.414f,1))/Mathf.Ceil(samples/44f);
                    dir=eye.TransformDirection(new Vector3((x-.5f)*1.55f,(y-.61f)*1.01f,1).normalized);
                }
                if(!Physics.Raycast(origin,dir,out var hit,36,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))continue;
                if(hit.collider.transform.IsChildOf(player.transform))continue;
                bool alloy=metal.Contains(hit.collider);
                bool pane=windows.Contains(hit.collider);
                if(pane&&i%3!=0)continue;
                float f=Mathf.Clamp01(hit.distance/24);
                Color c=hit.collider.gameObject==gameObject?new Color(1,.49f,.07f):
                    pane?new Color(.68f,.46f,1):
                    alloy?new Color(.15f,.78f,1):
                    hit.normal.y>.64f?new Color(.025f,1,.79f):new Color(.07f,.27f,1);
                c*=(radial?.8f:.62f)*(1-.68f*f);
                float size=Mathf.Min(.069f,Mathf.Min(.009f*hit.distance,.0053f+hit.distance*.0031f))*(alloy?1.17f:1);
                cloud.Add(hit.point-dir*.03f+hit.normal*(hit.normal.y>.74f&&hit.normal.y<.965f?.083f:.018f),c,Time.time+hit.distance/(radial?29:62),size);
            }
            // Sweep a denser row along the cap rail. A ray still has to reach the rail.
            foreach(var rail in steel){
                Transform t=rail.transform;
                float length=t.localScale.z;
                if(length<.7f||t.localScale.y>.105f||t.localScale.x<.09f)continue;
                int n=Mathf.CeilToInt(length/.074f);
                for(int j=0;j<=n;j++){
                    Vector3 ray=t.position+t.forward*(length*((float)j/n-.5f))-origin;
                    float distance=ray.magnitude;
                    if(distance>20||!radial&&Vector3.Dot(eye.forward,ray)<distance*.81f)continue;
                    if(!Physics.Raycast(origin,ray,out var h,distance+.05f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)||h.collider!=rail)continue;
                    cloud.Add(h.point+h.normal*.016f,new Color(.11f,.71f,1)*.69f,Time.time+distance/(radial?29:62),.008f+.0024f*distance);
                }
            }
            // The stair collision surface is a smooth slope. Sample the visible treads as well.
            foreach(var step in nosings){
                var centre=step.position+Vector3.up*.035f;
                var delta=centre-origin;
                if(delta.sqrMagnitude>169||!radial&&Vector3.Dot(eye.forward,delta)<delta.magnitude*.72f)continue;
                for(int j=0;j<=24;j++){
                    var at=centre+step.right*(step.localScale.x*(j/24f-.5f));
                    Vector3 ray=at-origin;
                    float range=ray.magnitude;
                    if(Physics.Raycast(origin,ray,range-.08f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))continue;
                    cloud.Add(at,new Color(.12f,.75f,.63f)*.58f,Time.time+range/(radial?29:62),.007f+.0025f*range);
                }
            }
            cloud.Send();
            foreach(var mark in marks){
                // The lever remains the only interaction on the switch until power returns.
                if(mark.gameObject.activeSelf||mark.cue=="inspect.06.wear")continue;
                var v=mark.transform.position-origin;
                if(v.sqrMagnitude>64||Vector3.Dot(v,mark.transform.forward)<=0)continue;
                if(!radial&&Vector3.Dot(v.normalized,eye.forward)<.87f)continue;
                if(!Physics.Raycast(origin,v,v.magnitude-.09f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
                    StartCoroutine(Expose(mark,v.magnitude/(radial?29:62)));
            }
        }
        IEnumerator Expose(Inscription mark,float delay){
            yield return new WaitForSeconds(delay);
            if(dark)mark.gameObject.SetActive(true);
        }
        public override void Use(bool pressed){
            if(!pressed||!dark)return;
            solved=true;dark=player.hand.scanning=false;
            hud.transform.parent.gameObject.SetActive(false);
            indicator.SetActive(false);Narrator.Say("lights_on");
            StartCoroutine(Restore());
        }
        IEnumerator Restore(){
            foreach(var pair in cuts){pair.Key.sharedMaterial=pair.Value;pair.Key.enabled=true;}
            foreach(var mark in marks)mark.gameObject.SetActive(true);
            foreach(var beacon in beacons)beacon.enabled=false;
            for(int zone=0;zone<8;zone++){
                float limit=10-zone*4.5f;
                for(int i=originals.Count-1;i>=0;i--){
                    var item=originals[i];
                    if(!item.surface||zone<7&&item.surface.bounds.center.z<limit)continue;
                    item.surface.sharedMaterials=item.materials;originals.RemoveAt(i);
                }
                foreach(var pair in lights)
                    if(pair.light&&!pair.light.enabled&&(zone==7||pair.light.transform.position.z>=limit)){
                        pair.light.enabled=true;StartCoroutine(Rise(pair.light,pair.power));
                    }
                handle.localRotation=Quaternion.Euler(Mathf.Lerp(-38,38,Mathf.Min(1,zone*.5f)),0,0);
                yield return new WaitForSeconds(.16f);
            }
            dots.Clear();ring.Clear();observer.enabled=true;
            RenderSettings.fog=true;door.Open();gate.SetActive(true);
            player.hand.hud.idle.message="";
        }
        IEnumerator Rise(Light lamp,float power){
            for(float t=0;t<1;t+=Time.deltaTime*3.5f){lamp.intensity=power*Mathf.SmoothStep(0,1,t);yield return null;}
            lamp.intensity=power;
        }
    }
}
