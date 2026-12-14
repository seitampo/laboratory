using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Lab
{
    // Plays N.A.V.I. lines and shows subtitles for every Narrator.Say request.
    // Text: Resources/Voice/lines.csv (id,subtitle,est_s). Audio: Resources/Voice/<id> (optional).
    public sealed class VoiceDirector : MonoBehaviour
    {
        static VoiceDirector instance;
        readonly Dictionary<string,(string text,float length)> lines=new();
        readonly Queue<string> queue=new();
        readonly HashSet<string> spoken=new();
        readonly Dictionary<string,int> counters=new();
        AudioSource source;
        CanvasGroup group;
        TMP_Text label;
        float until, requested=-9, duck;
        AudioMixer mixer;
        string current;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if(instance)return;
            var go=new GameObject("VoiceDirector");
            DontDestroyOnLoad(go);
            instance=go.AddComponent<VoiceDirector>();
        }

        void Awake()
        {
            source=gameObject.AddComponent<AudioSource>();
            source.playOnAwake=false;
            source.spatialBlend=0;
            source.ignoreListenerPause=true;
            var data=Resources.Load<TextAsset>("Voice/lines");
            if(data)Parse(data.text);
            BuildCanvas();
            Narrator.Requested+=Request;
            SceneManager.sceneLoaded+=OnScene;
            OnScene(SceneManager.GetActiveScene(),LoadSceneMode.Single);
        }

        void OnDestroy()
        {
            Narrator.Requested-=Request;
            SceneManager.sceneLoaded-=OnScene;
        }

        void OnScene(Scene scene,LoadSceneMode mode)
        {
            // Lines asked for right before the load (restart, skip) carry over; older ones end with their scene.
            // Exit lines and the end of the final speech run over the scene change.
            if(Time.unscaledTime-requested>1.5f)
            {
                var kept=new List<string>();
                foreach(var id in queue)if(Carries(id))kept.Add(id);
                queue.Clear();
                foreach(var id in kept)queue.Enqueue(id);
                if(!(Carries(current) && source.isPlaying))Hush();
            }
            spoken.Clear();
            counters.Clear();
            var menu=FindAnyObjectByType<LabMenu>(FindObjectsInactive.Include);
            if(menu && menu.mixer && source.outputAudioMixerGroup==null)
            {
                mixer=menu.mixer;
                var found=menu.mixer.FindMatchingGroups("Voice");
                if(found.Length>0)source.outputAudioMixerGroup=found[0];
            }
            if(label && label.font==TMP_Settings.defaultFontAsset)
            {
                foreach(var t in FindObjectsByType<TMP_Text>(FindObjectsInactive.Include))
                    if(t!=label && t.font && t.font.name.Contains("Exo2")){label.font=t.font;break;}
            }
        }

        void Parse(string csv)
        {
            int i=0;
            var row=new List<string>();
            bool header=true;
            while(i<csv.Length)
            {
                row.Clear();
                while(true)
                {
                    var cell=new System.Text.StringBuilder();
                    if(i<csv.Length && csv[i]=='"')
                    {
                        i++;
                        while(i<csv.Length)
                        {
                            if(csv[i]=='"'){if(i+1<csv.Length && csv[i+1]=='"'){cell.Append('"');i+=2;continue;}i++;break;}
                            cell.Append(csv[i++]);
                        }
                    }
                    while(i<csv.Length && csv[i]!=',' && csv[i]!='\n' && csv[i]!='\r')cell.Append(csv[i++]);
                    row.Add(cell.ToString());
                    if(i<csv.Length && csv[i]==','){i++;continue;}
                    while(i<csv.Length && (csv[i]=='\r'||csv[i]=='\n'))i++;
                    break;
                }
                if(header){header=false;continue;}
                if(row.Count>=3 && float.TryParse(row[2],System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out var len))
                    lines[row[0].Trim('﻿')]=(row[1],len);
            }
        }

        // Scene hooks that are reused by several chambers, or that open a chain of lines.
        string[] Resolve(string key)
        {
            string scene=SceneManager.GetActiveScene().name;
            int cycles=PlayerPrefs.GetInt(FinalSequence.Cycles);
            if(key.StartsWith("inspect."))
            {
                var parts=key.Split('.');
                if(parts.Length!=3)return null;
                if(key=="inspect.01.tally" && cycles>0)return new[]{"vo_loop_tally"};
                return new[]{$"vo_wall_{parts[1]}_{parts[2]}"};
            }
            switch(key)
            {
                case "pause":return Cycle(key,"vo_gen_pause_01","vo_gen_pause_02");
                case "restart":return Cycle(key,"vo_gen_restart_01","vo_gen_restart_02","vo_gen_restart_03");
                case "skip":return Cycle(key,"vo_gen_skip_01","vo_gen_skip_02","vo_gen_skip_03");
                case "menu":
                    if(cycles>0)return new[]{"vo_menu_afterend"};
                    return new[]{PlayerPrefs.GetInt("vo.launched")==0?"vo_menu_first":"vo_menu_return_01"};
                case "recall":
                    int n=Bump(key);
                    return n==1?new[]{"vo_c1_recall_01"}:n==3?new[]{"vo_c1_recall_02"}:null;
            }
            switch(scene)
            {
                case "Chamber01":
                    if(key=="start")
                    {
                        if(GameState.loop)return null;
                        // After a finished cycle the loop lines replace the intro.
                        if(cycles>=3)return new[]{"vo_loop_wake_3plus","vo_loop_wake_02","vo_c1_enter"};
                        if(cycles>0)return new[]{"vo_loop_wake","vo_loop_wake_02","vo_c1_enter"};
                        return new[]{"vo_intro_wake","vo_c1_enter"};
                    }
                    if(key=="hint")return new[]{"vo_c1_idle_01"};
                    // The entry line already explains E = m·g·h.
                    if(key=="vo_c1_physics")return null;
                    if(key=="low")return Cycle(key,"vo_c1_low_01","vo_c1_low_02","vo_c1_low_03");
                    if(key=="break")return new[]{"!vo_c1_success"};
                    break;
                case "Chamber04":
                    if(key=="enter")return new[]{"vo_c4_enter"};
                    if(key=="fail")return Cycle(key,"vo_c4_miss_01","vo_c4_miss_02","vo_c4_miss_03");
                    if(key=="success")return new[]{"!vo_c4_cargo_hit"};
                    break;
                case "Chamber05":
                    if(key=="enter")return new[]{"vo_c5_enter"};
                    if(key=="unlock")return new[]{"vo_c5_unlock"};
                    if(key=="success")return new[]{"!vo_c5_success"};
                    break;
                case "Chamber06":
                    if(key=="enter")return new[]{"vo_c6_enter"};
                    if(key=="lights_out")return new[]{"vo_c6_lights_out"};
                    if(key=="lights_on")return new[]{"!vo_c6_lights_on"};
                    break;
                case "Finale":
                    if(key=="freedom")return new[]{"vo_fin_freedom"};
                    if(key=="final_speech")return new[]{"!vo_fin_speech_01"};
                    break;
            }
            return key.StartsWith("vo_")||key.StartsWith("!vo_")?new[]{key}:null;
        }

        int Bump(string key){counters.TryGetValue(key,out var n);counters[key]=++n;return n;}
        string[] Cycle(string key,params string[] ids)=>new[]{ids[Mathf.Min(Bump(key)-1,ids.Length-1)]};

        static bool Carries(string id)=>id!=null && (id.EndsWith("_exit")||id.StartsWith("vo_fin_speech"));
        // Lines that are never cut short by a newer one: exits and the finale cutscene.
        static bool Protected(string id)=>Carries(id) || (id!=null && (id.StartsWith("vo_fin")||id.StartsWith("vo_loop_fin")));

        bool hushing;
        // Fades the current line out quickly instead of cutting it mid-word.
        void Hush()
        {
            until=0;
            if(source.isPlaying)hushing=true;
        }

        void Request(string key)
        {
            var ids=Resolve(key);
            if(ids==null)return;
            bool cut=false;
            requested=Time.unscaledTime;
            foreach(var raw in ids)
            {
                bool urgent=raw.StartsWith("!");
                var id=urgent?raw.Substring(1):raw;
                if(!lines.ContainsKey(id))continue;
                // Situational lines play once per scene. Cycled groups pick a new id each time.
                if(!spoken.Add(id) && !id.Contains("_0"))continue;
                if(urgent){queue.Clear();Hush();}
                // A situational remark that would have to wait in line is dropped, so lines never pile up.
                else if(Minor(id)){if(queue.Count>0 || Time.unscaledTime<until)continue;}
                // Something new and important happened: the old line steps aside instead of making it wait.
                else if(!cut && !Protected(current) && (source.isPlaying || queue.Count>0)){cut=true;queue.Clear();Hush();}
                if(queue.Count<6)queue.Enqueue(id);
            }
            if(key=="menu")PlayerPrefs.SetInt("vo.launched",1);
        }

        const float Gap=1.2f;

        // True while N.A.V.I. is talking or has lines waiting.
        public static bool Speaking=>instance && (instance.source.isPlaying || instance.queue.Count>0);

        // Small reactions to what the player is doing. Story, entry, success, exit and hint lines are kept.
        static bool Minor(string id)
        {
            if(id.StartsWith("vo_loop_slip")||id=="vo_loop_fast")return true;
            if(!(id.StartsWith("vo_c1_")||id.StartsWith("vo_c2_")||id.StartsWith("vo_c3_")||id.StartsWith("vo_c4_")||id.StartsWith("vo_c5_")||id.StartsWith("vo_c6_")))return false;
            foreach(var keep in new[]{"_enter","_exit","_success","_unlock","_lights_","_idle_","_cargo_hit","_low","_recall","_better","_station","_drop","_monitor","_hole","_physics","_invert"})
                if(id.Contains(keep))return false;
            return true;
        }

        // While N.A.V.I. speaks, music and effects step back and the voice comes forward.
        void Duck()
        {
            if(!mixer)return;
            bool speaking=source.isPlaying;
            duck=Mathf.MoveTowards(duck,speaking?1:0,Time.unscaledDeltaTime*(speaking?5:1.6f));
            float Level(string key)=>20*Mathf.Log10(Mathf.Max(.0001f,PlayerPrefs.GetInt(key,80)*.01f));
            mixer.SetFloat("Music",Level("Music")-10*duck);
            mixer.SetFloat("SFX",Level("SFX")-7*duck);
            mixer.SetFloat("Voice",Level("Voice")+3);
        }

        void Update()
        {
            Duck();
            float now=Time.unscaledTime;
            if(hushing)
            {
                source.volume=Mathf.MoveTowards(source.volume,0,Time.unscaledDeltaTime/.3f);
                if(source.volume<=0 || !source.isPlaying){source.Stop();source.volume=1;hushing=false;}
            }
            if(!hushing && now>=until && queue.Count>0)
            {
                current=queue.Dequeue();
                var (text,length)=lines[current];
                var clip=Resources.Load<AudioClip>("Voice/"+current);
                if(clip){source.clip=clip;source.Play();length=clip.length;}
                label.text=text;
                // The final speech is one thought: its parts follow each other closely.
                until=now+length+(current.StartsWith("vo_fin_speech")?.35f:Gap);
            }
            float target=now<until-.2f?1:0;
            group.alpha=Mathf.MoveTowards(group.alpha,target,Time.unscaledDeltaTime*6);
        }

        void BuildCanvas()
        {
            var canvasGo=new GameObject("Subtitles",typeof(Canvas),typeof(CanvasScaler),typeof(CanvasGroup));
            canvasGo.transform.SetParent(transform,false);
            var canvas=canvasGo.GetComponent<Canvas>();
            canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder=500;
            var scaler=canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new Vector2(1920,1080);
            scaler.matchWidthOrHeight=.5f;
            group=canvasGo.GetComponent<CanvasGroup>();
            group.alpha=0;group.blocksRaycasts=false;group.interactable=false;

            var plate=new GameObject("Plate",typeof(RectTransform),typeof(Image),typeof(ContentSizeFitter),typeof(HorizontalLayoutGroup));
            var rect=(RectTransform)plate.transform;
            rect.SetParent(canvasGo.transform,false);
            rect.anchorMin=rect.anchorMax=new Vector2(.5f,0);
            rect.pivot=new Vector2(.5f,0);
            rect.anchoredPosition=new Vector2(0,196);
            var image=plate.GetComponent<Image>();
            image.color=new Color(.008f,.02f,.03f,.72f);
            image.raycastTarget=false;
            var layout=plate.GetComponent<HorizontalLayoutGroup>();
            layout.padding=new RectOffset(30,30,13,15);
            layout.childControlWidth=layout.childControlHeight=true;
            var fit=plate.GetComponent<ContentSizeFitter>();
            fit.horizontalFit=fit.verticalFit=ContentSizeFitter.FitMode.PreferredSize;

            var textGo=new GameObject("Line",typeof(RectTransform),typeof(TextMeshProUGUI),typeof(LayoutElement));
            textGo.transform.SetParent(rect,false);
            label=textGo.GetComponent<TextMeshProUGUI>();
            label.font=TMP_Settings.defaultFontAsset;
            label.fontSize=30;
            label.color=new Color(.86f,.95f,1f);
            label.alignment=TextAlignmentOptions.Center;
            label.textWrappingMode=TextWrappingModes.Normal;
            label.raycastTarget=false;
            textGo.GetComponent<LayoutElement>().preferredWidth=-1;
            textGo.AddComponent<WidthLimit>().max=1100;
        }

        // Keeps a single short line on one row and wraps long lines at a fixed width.
        sealed class WidthLimit : MonoBehaviour
        {
            public float max;
            TMP_Text text;LayoutElement element;string last;
            void Awake(){text=GetComponent<TMP_Text>();element=GetComponent<LayoutElement>();}
            void LateUpdate()
            {
                if(text.text==last)return;
                last=text.text;
                element.preferredWidth=Mathf.Min(max,text.GetPreferredValues(text.text,9999,0).x+2);
            }
        }
    }
}
