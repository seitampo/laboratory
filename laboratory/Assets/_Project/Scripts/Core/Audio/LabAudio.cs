using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

namespace Lab
{
    // Ambient beds, random distant details and every sound effect in the game.
    // Clips: Resources/Audio/Ambient/<name> (long loops, streamed) and Resources/Audio/Sfx/<id>[_N] (variants).
    // Created automatically; scenes need no setup.
    public sealed class LabAudio : MonoBehaviour
    {
        static LabAudio instance;
        readonly Dictionary<string,List<AudioClip>> sfx=new();
        readonly Dictionary<string,float> lastPlayed=new();
        readonly List<AudioSource> pool=new();
        AudioMixerGroup musicGroup,sfxGroup;
        AudioSource[] beds;
        AudioSource flat;
        int activeBed;
        float bedLevel=1, duck=1, duckUntil, nextDetail;
        string bedName;
        string[] details=System.Array.Empty<string>();
        AudioListener fallback;
        Coroutine fade;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if(instance)return;
            var go=new GameObject("LabAudio");
            DontDestroyOnLoad(go);
            instance=go.AddComponent<LabAudio>();
        }

        // ---------- public API ----------
        public static void Play(string id,float volume=1)
        {
            if(!instance)return;
            instance.Hook(id);
            var clip=instance.Pick(id);
            if(!clip)return;
            instance.flat.pitch=Random.Range(.96f,1.04f);
            instance.flat.PlayOneShot(clip,volume*Gain(id));
        }

        public static AudioSource PlayAt(string id,Vector3 position,float volume=1,float pitch=1)
        {
            if(!instance)return null;
            var clip=instance.Pick(id);
            if(!clip)return null;
            var s=instance.Free();
            s.transform.position=position;
            s.clip=clip;s.loop=false;
            s.volume=Mathf.Clamp01(volume*Gain(id));
            s.pitch=pitch*Random.Range(.95f,1.05f);
            s.Play();
            return s;
        }

        // A looping 3D source parented to target. Volume is driven by the caller.
        public static AudioSource Loop(string id,Transform target,float maxDistance=18)
        {
            if(!instance)return null;
            var clip=instance.Pick(id);
            if(!clip)return null;
            var s=new GameObject("Loop "+id).AddComponent<AudioSource>();
            s.transform.SetParent(target,false);
            s.outputAudioMixerGroup=instance.sfxGroup;
            s.clip=clip;s.loop=true;s.playOnAwake=false;
            s.spatialBlend=1;s.rolloffMode=AudioRolloffMode.Linear;s.minDistance=1.5f;s.maxDistance=maxDistance;
            s.dopplerLevel=0;s.volume=0;
            s.time=Random.Range(0,clip.length*.9f);
            s.Play();
            return s;
        }

        public static bool Has(string id)=>instance && instance.sfx.ContainsKey(id);

        static float Gain(string id)=>id switch{
            "footstep"=>.32f, "land"=>.55f, "ladder"=>.4f, "ui_hover"=>.35f, "ui_click"=>.6f,
            "grab"=>.45f, "release"=>.4f, "respawn"=>.5f, "lidar"=>.4f, "water"=>.7f,
            _=>.85f };

        // ---------- setup ----------
        void Awake()
        {
            var menu=Resources.Load<LabMenu>("PauseMenu");
            var mixer=menu?menu.mixer:null;
            if(mixer){
                var m=mixer.FindMatchingGroups("Music");if(m.Length>0)musicGroup=m[0];
                var s=mixer.FindMatchingGroups("SFX");if(s.Length>0)sfxGroup=s[0];
            }
            beds=new AudioSource[2];
            for(int i=0;i<2;i++){
                beds[i]=gameObject.AddComponent<AudioSource>();
                beds[i].loop=true;beds[i].playOnAwake=false;beds[i].spatialBlend=0;
                beds[i].outputAudioMixerGroup=musicGroup;beds[i].volume=0;beds[i].ignoreListenerPause=true;
            }
            flat=gameObject.AddComponent<AudioSource>();
            flat.playOnAwake=false;flat.spatialBlend=0;flat.outputAudioMixerGroup=sfxGroup;flat.ignoreListenerPause=true;

            var variant=new Regex(@"_\d+$");
            foreach(var clip in Resources.LoadAll<AudioClip>("Audio/Sfx")){
                string key=variant.Replace(clip.name,"");
                if(!sfx.TryGetValue(key,out var list))sfx[key]=list=new List<AudioClip>();
                list.Add(clip);
            }
            Narrator.Requested+=OnNarrator;
            SceneManager.sceneLoaded+=OnScene;
            OnScene(SceneManager.GetActiveScene(),LoadSceneMode.Single);
        }

        void OnDestroy()
        {
            Narrator.Requested-=OnNarrator;
            SceneManager.sceneLoaded-=OnScene;
        }

        void OnScene(Scene scene,LoadSceneMode mode)
        {
            string name=scene.name;
            string bed=name switch{
                "MainMenu"=>"amb_menu",
                "Finale"=>"amb_finale",
                "Credits"=>"amb_credits",
                _=>name.StartsWith("Chamber")?"amb_"+name.ToLowerInvariant():"amb_chamber01"
            };
            bedLevel=name switch{"MainMenu"=>.8f,"Credits"=>.85f,"Finale"=>.6f,_=>.7f};
            SetBed(bed,name=="Credits"?1f:2.5f);
            details=name switch{
                "MainMenu"=>new string[0],
                "Credits"=>new string[0],
                "Finale"=>new string[0],
                "Chamber01"=>new[]{"det_drip","det_creak","det_vent","det_flicker"},
                "Chamber02"=>new[]{"det_clang","det_creak","det_vent"},
                "Chamber03"=>new[]{"det_creak","det_clang","det_vent"},
                "Chamber04"=>new[]{"det_clang","det_vent","det_creak"},
                "Chamber05"=>new[]{"det_flicker","det_drip","det_creak"},
                "Chamber06"=>new[]{"det_drip","det_creak","det_clang"},
                _=>new[]{"det_creak","det_drip"}
            };
            nextDetail=Time.unscaledTime+Random.Range(6f,12f);
            StartCoroutine(Attach());
        }

        IEnumerator Attach()
        {
            // Runtime-built chambers create their objects during Start.
            yield return null;
            yield return null;
            if(!FindAnyObjectByType<AudioListener>()){
                if(!fallback)fallback=gameObject.AddComponent<AudioListener>();
                fallback.enabled=true;
            }else if(fallback && FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Length>1)fallback.enabled=false;

            foreach(var player in FindObjectsByType<PlayerController>(FindObjectsSortMode.None))
                if(!player.GetComponent<LabFootsteps>())player.gameObject.AddComponent<LabFootsteps>();
            foreach(var body in FindObjectsByType<Rigidbody>(FindObjectsSortMode.None)){
                if(body.GetComponent<PlayerController>()||body.GetComponent<LabImpact>())continue;
                if(body.GetComponent<Grabbable>()||body.GetComponent<WaterCube>()||body.GetComponent<PowerCell>()||!body.isKinematic)
                    body.gameObject.AddComponent<LabImpact>();
            }
            foreach(var station in FindObjectsByType<FillStation>(FindObjectsSortMode.None))
                LabLoopWatch.Add(station.transform,"loop_water",18,()=>station.spray&&station.spray.isPlaying?1f:0f);
            foreach(var beam in FindObjectsByType<LaserBeam>(FindObjectsSortMode.None))
                LabLoopWatch.Add(beam.transform,"loop_laser",14,()=>beam.isActiveAndEnabled?.45f:0f);
            foreach(var finale in FindObjectsByType<FinalSequence>(FindObjectsSortMode.None))
                if(finale.gas!=null&&finale.gas.Length>0&&finale.gas[0]){
                    var vent=finale.gas[0];
                    LabLoopWatch.Add(vent.transform,"loop_gas",20,()=>vent.isPlaying?1f:0f);
                }
        }

        // ---------- ambience ----------
        void SetBed(string name,float seconds)
        {
            if(name==bedName)return;
            var clip=Resources.Load<AudioClip>("Audio/Ambient/"+name);
            if(!clip)return;
            bedName=name;
            int next=1-activeBed;
            beds[next].clip=clip;
            beds[next].time=0;
            beds[next].Play();
            if(fade!=null)StopCoroutine(fade);
            fade=StartCoroutine(Crossfade(activeBed,next,seconds));
            activeBed=next;
        }

        IEnumerator Crossfade(int from,int to,float seconds)
        {
            float start=beds[from].volume;
            for(float t=0;t<1;t+=Time.unscaledDeltaTime/Mathf.Max(.01f,seconds)){
                beds[from].volume=start*(1-t);
                beds[to].volume=Target*t;
                yield return null;
            }
            beds[from].Stop();beds[from].volume=0;
            beds[to].volume=Target;
            fade=null;
        }

        float Target=>bedLevel*duck;

        void Update()
        {
            float want=Time.unscaledTime<duckUntil?.6f:1f;
            duck=Mathf.MoveTowards(duck,want,Time.unscaledDeltaTime*(want<duck?2.5f:.6f));
            if(fade==null&&beds!=null)beds[activeBed].volume=Mathf.MoveTowards(beds[activeBed].volume,Target,Time.unscaledDeltaTime*.5f);

            if(details.Length>0&&Time.timeScale>0&&Time.unscaledTime>=nextDetail){
                nextDetail=Time.unscaledTime+Random.Range(9f,22f);
                var cam=Camera.main;
                if(cam){
                    var dir=Random.onUnitSphere;dir.y=Mathf.Abs(dir.y)*.4f;
                    var s=PlayAt(details[Random.Range(0,details.Length)],cam.transform.position+dir.normalized*Random.Range(7f,14f),
                        Random.Range(.3f,.55f),Random.Range(.85f,1.05f));
                    if(s){s.maxDistance=30;}
                }
            }
        }

        // ---------- events ----------
        void OnNarrator(string id)
        {
            switch(id){
                case "low": PlayAt("crack",CamPos(2),.9f); break;
                case "success": Play("success",.7f); break;
                case "fail": Play("fail",.6f); break;
                case "lights_out": Play("lights_out"); bedLevel=.45f; break;
                case "lights_on": Play("lights_on"); bedLevel=.7f; break;
                case "unlock": Play("unlock",.8f); break;
            }
            duckUntil=Time.unscaledTime+3.5f;
        }

        // Ids sent through Sfx.Play by game code that also change the mix.
        void Hook(string id)
        {
            if(id=="glitch")SetBed("amb_chamber06",4);
        }

        static Vector3 CamPos(float ahead)
        {
            var cam=Camera.main;
            return cam?cam.transform.position+cam.transform.forward*ahead:Vector3.zero;
        }

        AudioClip Pick(string id)
        {
            if(!sfx.TryGetValue(id,out var list)||list.Count==0)return null;
            // Avoid machine-gun repeats from physics jitter.
            if(lastPlayed.TryGetValue(id,out var last)&&Time.unscaledTime-last<.04f)return null;
            lastPlayed[id]=Time.unscaledTime;
            return list[Random.Range(0,list.Count)];
        }

        AudioSource Free()
        {
            foreach(var s in pool)if(s&&!s.isPlaying){s.maxDistance=25;return s;}
            var go=new GameObject("Sfx");
            go.transform.SetParent(transform,false);
            var src=go.AddComponent<AudioSource>();
            src.playOnAwake=false;src.spatialBlend=1;src.rolloffMode=AudioRolloffMode.Linear;
            src.minDistance=2;src.maxDistance=25;src.dopplerLevel=0;src.outputAudioMixerGroup=sfxGroup;
            pool.Add(src);
            return src;
        }
    }

    // Steps, landings, ladder grips and the respawn swell.
    [DisallowMultipleComponent]
    public sealed class LabFootsteps : MonoBehaviour
    {
        PlayerController player;
        Rigidbody body;
        float stride, airborne, fallSpeed, nextRung;
        bool wasGrounded=true;
        void Awake()
        {
            player=GetComponent<PlayerController>();
            body=GetComponent<Rigidbody>();
            player.respawned+=()=>LabAudio.Play("respawn");
        }
        void FixedUpdate()
        {
            if(!body||body.isKinematic)return;
            var up=-player.gravityDir.normalized;
            bool grounded=Physics.SphereCast(body.position+up*.43f,.29f,-up,out _,.3f,
                Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            var v=body.linearVelocity;
            float vertical=Vector3.Dot(v,up);
            float flat=Vector3.ProjectOnPlane(v,up).magnitude;
            if(player.climbing){
                if(Mathf.Abs(vertical)>.5f&&Time.time>=nextRung){nextRung=Time.time+.42f;LabAudio.Play("ladder");}
                wasGrounded=false;airborne=0;return;
            }
            if(!grounded){airborne+=Time.fixedDeltaTime;fallSpeed=Mathf.Max(fallSpeed,-vertical);}
            else{
                if(!wasGrounded&&airborne>.28f&&fallSpeed>3.2f){
                    LabAudio.Play("land",Mathf.Clamp01(fallSpeed/9f)+.25f);
                    stride=0;
                }
                airborne=0;fallSpeed=0;
                if(flat>1.2f){
                    stride+=flat*Time.fixedDeltaTime;
                    float length=flat>5.5f?2.3f:1.85f;
                    if(stride>=length){stride=0;LabAudio.Play("footstep",flat>5.5f?1f:.8f);}
                }else stride=Mathf.Min(stride,1.2f);
            }
            wasGrounded=grounded;
        }
    }

    // Collision sounds for loose objects. Heavy bodies thud, light ones clunk.
    [DisallowMultipleComponent]
    public sealed class LabImpact : MonoBehaviour
    {
        Rigidbody body;
        float next, born;
        void Awake(){body=GetComponent<Rigidbody>();born=Time.time;}
        void OnCollisionEnter(Collision hit)
        {
            if(Time.time<next||Time.time-born<.5f||!body)return;
            if(hit.rigidbody&&hit.rigidbody.GetComponent<PlayerController>())return;
            float speed=hit.relativeVelocity.magnitude;
            if(speed<1.4f)return;
            next=Time.time+.12f;
            bool heavy=body.mass>150;
            var point=hit.contactCount>0?hit.GetContact(0).point:transform.position;
            LabAudio.PlayAt(heavy?"impact_heavy":"impact_light",point,Mathf.Clamp01(speed/(heavy?7f:6f))+.1f,heavy?1:Random.Range(.95f,1.15f));
        }
    }

    // Fades a looping 3D source in and out from a level function.
    public sealed class LabLoopWatch : MonoBehaviour
    {
        AudioSource source;
        System.Func<float> level;
        public static void Add(Transform target,string id,float distance,System.Func<float> level)
        {
            var s=LabAudio.Loop(id,target,distance);
            if(!s)return;
            var w=s.gameObject.AddComponent<LabLoopWatch>();
            w.source=s;w.level=level;
        }
        void Update()
        {
            float want=0;
            try{want=level();}catch{want=0;}
            if(Time.timeScale==0)want=0;
            source.volume=Mathf.MoveTowards(source.volume,want,Time.unscaledDeltaTime*3);
        }
    }
}
