using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;
using System.Collections;
namespace Lab
{
    public class Chamber01 : MonoBehaviour
    {
        public PlayerController player;
        public BreakableSlab slab;
        public WaterCube cube;
        public RailObserver observer;
        public FillStation low, high;
        public TMP_Text instrument, caption, reading, recall;
        public Renderer[] pathLights;
        public Material openColor;
        public Light shaftGlow;
        public Light[] workLights;
        public Camera inspection;
        public RawImage feed;
        public GameObject monitor;
        public Transform tally, returnPose;
        [System.NonSerialized] public bool busy;
        RenderTexture video;
        float closeAt, previous;
        bool tested, lastFull;
        FillStation last;
        Vector3 pedestal;

        // Both stations share the same cube. Recovery is local to a deck only
        // after the player has transported the cube to the apparatus once.
        FillStation Nearby()
        {
            bool OnDeck(FillStation station)
            {
                var d=player.transform.position-station.transform.position;
                return Mathf.Abs(d.y)<.35f && Mathf.Abs(d.x)<2.3f && Mathf.Abs(d.z)<2.95f;
            }
            return OnDeck(low)?low:OnDeck(high)?high:null;
        }

        public void Recall()
        {
            if(busy || player.modal || !slab.gameObject.activeSelf)return;
            var target=tested?Nearby():null;
            var destination=target?target.transform.position:pedestal;
            if((player.transform.position-destination).sqrMagnitude<1.4f)return;
            player.hand.Drop();
            if(cube.station)cube.station.docked=null;
            cube.station=null;
            cube.body.isKinematic=false;
            cube.body.linearVelocity=cube.body.angularVelocity=Vector3.zero;
            cube.SetFill(0);
            Narrator.Say("recall");
            if(target)target.Dock(cube);
            else
            {
                cube.body.position=pedestal;
                cube.body.rotation=Quaternion.Euler(0,180,0);
            }
            closeAt=0;
        }

        public void Observe(FillStation station)
        {
            busy=true;
            last=station;
            lastFull=station.docked.fill>=station.Limit-.005f;
            observer.Focus(cube.transform,2.96f);
            player.hand.hud.idle.Progress();
            if(!video)
            {
                video=new RenderTexture(640,360,24);
                inspection.targetTexture=video;
                feed.texture=video;
            }
            inspection.enabled=true;
            monitor.SetActive(true);
            closeAt=Time.time+5;
            reading.color=Color.white;
            reading.text=$"{station.docked.body.mass:F0} кг     /     {station.transform.position.y:F0} м";
        }

        public void Impact(float energy)
        {
            bool opens=energy>=slab.threshold;
            tested=true;
            string value=$"{energy/1000:F1} / {slab.threshold/1000:F0} кДж";
            caption.text="УДАР   /   ПОРОГ";
            instrument.text=value;
            instrument.color=reading.color=opens?new Color(.34f,1,.81f):new Color(1,.67f,.3f);
            reading.text=previous>0?$"{value}     (было {previous:F1})":value;
            if(!opens)Narrator.Say(last==low && lastFull?"vo_c1_low_station":previous>0 && energy/1000>previous?"vo_c1_better":"low");
            previous=energy/1000;
            closeAt=Time.time+2.6f;
            if(opens)StartCoroutine(PowerDip());
        }

        IEnumerator PowerDip()
        {
            foreach(var light in workLights)light.intensity*=.15f;
            yield return new WaitForSeconds(.24f);
            foreach(var light in workLights)light.intensity*=4;
            foreach(var mark in pathLights)mark.sharedMaterial=openColor;
            for(float t=0;t<1;t+=Time.deltaTime)
            {
                shaftGlow.intensity=Mathf.Lerp(7,.95f,t);
                yield return null;
            }
        }

        void LateUpdate()
        {
            if(monitor.activeSelf)
            {
                if(Time.time>closeAt || player.modal)
                {
                    inspection.enabled=false;
                    monitor.SetActive(false);
                }
                else
                {
                    var p=cube.transform.position;
                    p.y=Mathf.Max(.03f,p.y);
                    var target=new Vector3(p.x*.86f,p.y+.27f,2);
                    inspection.transform.position=new Vector3(p.x*.45f,p.y+2.6f,-1.9f);
                    inspection.transform.LookAt(target);
                }
            }
            bool available=!busy && !player.modal && Time.timeScale>0 && slab.gameObject.activeSelf && !player.hand.Held;
            var here=tested?Nearby():null;
            bool show=available && !cube.station && (tested || (cube.transform.position-pedestal).sqrMagnitude>4);
            recall.transform.parent.gameObject.SetActive(show);
            if(show)
            {
                bool blocked=(player.transform.position-(here?here.transform.position:pedestal)).sqrMagnitude<1.4f;
                recall.text=blocked?"Отойдите от площадки":here?"R   /   вернуть куб сюда":tested?"R   /   ко входу или на станцию":"R   /   вернуть куб ко входу";
            }
            if(available && Keyboard.current?.rKey.wasPressedThisFrame==true)Recall();
        }
        void OnDestroy()
        {
            if(!video)return;
            if(inspection)inspection.targetTexture=null;
            video.Release();
            Destroy(video);
        }
        IEnumerator Start()
        {
            pedestal=cube.body.position;
            if(!GameState.loop)yield break;
            player.modal=true;
            player.hand.hud.banner.gameObject.SetActive(false);
            player.hand.hud.ring.transform.parent.Find("Dot").gameObject.SetActive(false);
            player.hand.hud.ring.gameObject.SetActive(false);
            var body=player.GetComponent<Rigidbody>();
            var view=player.view;
            var lens=view.GetComponent<Camera>();
            var start=view.rotation;
            float original=lens.fieldOfView;
            body.isKinematic=true;
            var spawn=body.position;
            for(float t=0;t<8.5f;t+=Time.deltaTime)
            {
                float wake=Mathf.SmoothStep(0,1,Mathf.Clamp01(t/2.65f));
                float turn=Mathf.SmoothStep(0,1,Mathf.Clamp01((t-2.8f)/3.3f));
                var at=Vector3.Lerp(spawn,returnPose.position,turn)+Vector3.up*Mathf.Lerp(.74f,1.65f,wake);
                var forward=start*Quaternion.Euler(32*(1-wake),0,-8*(1-wake));
                var target=Quaternion.LookRotation(tally.parent.position-at);
                view.SetPositionAndRotation(at,Quaternion.Slerp(forward,target,turn));
                lens.fieldOfView=Mathf.Lerp(original,39,turn);
                if(t>=6.15f&&!tally.gameObject.activeSelf){
                    tally.gameObject.SetActive(true);
                    Narrator.Say("vo_loop_welcome");
                }
                tally.localScale=new(1,Mathf.SmoothStep(.01f,1,Mathf.Clamp01((t-6.15f)/.48f)),1);
                yield return null;
            }
            GameState.loop=false;
            player.fader.Transition(()=>UnityEngine.SceneManagement.SceneManager.LoadScene("Credits"));
        }
        void FixedUpdate()
        {
            if (!slab || player.transform.position.y >= -1) return;
            if (slab.gameObject.activeSelf) { player.Respawn(); return; }
            if (player.fallingThrough) return;
            player.fallingThrough = true;
            player.hand.Drop();
            player.modal = true;
            Narrator.Say("vo_c1_exit");
            StartCoroutine(Descend());
        }
        IEnumerator Descend()
        {
            var view = player.view;
            var look = view.localRotation;
            while (player.transform.position.y > -16)
            {
                float depth = -player.transform.position.y;
                view.localRotation = Quaternion.Slerp(look, Quaternion.Euler(76,0,0), Mathf.SmoothStep(0,1,depth/8));
                RenderSettings.fogColor = Color.Lerp(RenderSettings.fogColor, Color.black, .18f);
                RenderSettings.fogDensity = .03f + .012f * depth;
                yield return null;
            }
            player.fader.Transition(()=>UnityEngine.SceneManagement.SceneManager.LoadScene("Chamber02"));
        }
    }
}
