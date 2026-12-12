using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;
using System.Linq;

namespace Lab.Editor
{
    public sealed partial class Chamber01Builder
    {
        TMP_FontAsset regular,semi,bold,mono,digits;
        void Folder(string path)
        {
            var dir="Assets/_Project";
            foreach(var p in path.Split('/')){
                if(!AssetDatabase.IsValidFolder(dir+"/"+p))AssetDatabase.CreateFolder(dir,p);
                dir+="/"+p;
            }
        }
        TMP_FontAsset Typeface(string name)
        {
            var path=Root+"Art/Fonts/"+name;
            var f=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path+".asset");
            if(f)return f;
            f=TMP_FontAsset.CreateFontAsset(AssetDatabase.LoadAssetAtPath<Font>(path+".ttf"));
            f.name=name;
            f.isMultiAtlasTexturesEnabled=true;

            AssetDatabase.CreateAsset(f,path+".asset");
            AssetDatabase.AddObjectToAsset(f.material,f);
            AssetDatabase.AddObjectToAsset(f.atlasTexture,f);
            f.TryAddCharacters(string.Concat(Enumerable.Range(32,95).Concat(Enumerable.Range(1040,64)).Select(i=>(char)i))+"ЁёΔ·ρ≥²½→↑—…№°");
            if(name.StartsWith("Exo"))f.fallbackFontAssetTable=new(){mono};
            EditorUtility.SetDirty(f);
            return f;
        }
        void Style()
        {
            foreach(var d in new[]{"Settings","Prefabs/UI","Prefabs/Props","Prefabs/Kit","Prefabs/FX"})Folder(d);
            mono=Typeface("JetBrainsMono-Regular");digits=Typeface("JetBrainsMono-Bold");
            regular=Typeface("Exo2-Regular");semi=Typeface("Exo2-SemiBold");bold=Typeface("Exo2-Bold");
            if(!AssetDatabase.LoadAssetAtPath<LabPalette>(Root+"Art/LabPalette.asset"))
                AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<LabPalette>(),Root+"Art/LabPalette.asset");
            palette["WallPanel"]=Mat("WhitePlastic","E8ECEF");
            palette["Dark"]=Mat("Graphite","23272C",.4f);
            palette["Steel"]=Mat("DarkMetal","3A4148",.8f);
            Mat("Floor","52616E",.32f);
            palette["Orange"]=Mat("OrangeGlow","FF8A1F",.1f,.55f);
            Mat("Violet","A45CFF",0,2.8f);
            string path=Root+"Materials/Wear.asset";
            var wear=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if(!wear)
            {
                wear=new Texture2D(256,256,TextureFormat.RGBA32,true,true);
                var rng=new System.Random(119);
                for(int y=0;y<256;y++)
                for(int x=0;x<256;x++)
                {
                    float v=(float)rng.NextDouble();
                    wear.SetPixel(x,y,new Color(.5f,.68f+v*.32f,.95f,.5f));
                }
                for(int i=0;i<90;i++)
                {
                    int x=rng.Next(204),y=rng.Next(245),len=rng.Next(4,49);
                    for(int j=0;j<len;j++)wear.SetPixel(x+j,y+j/6,new Color(.5f,.31f,.75f,.5f));
                }
                wear.Apply();AssetDatabase.CreateAsset(wear,path);
            }
            foreach(string n in new[]{"WallPanel","Steel","Floor"})
            {
                var m=palette[n];m.SetTexture("_OcclusionMap",wear);m.EnableKeyword("_OCCLUSIONMAP");
                m.SetFloat("_OcclusionStrength",.34f);EditorUtility.SetDirty(m);
            }
            var dirt=Mat("Grime","39414A39");
            dirt.SetFloat("_Surface",1);dirt.SetFloat("_ZWrite",0);
            dirt.SetFloat("_SrcBlend",5);dirt.SetFloat("_DstBlend",10);dirt.renderQueue=3010;
            dirt.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        }
        TMP_Text UI(Transform parent,string name,Vector2 size,float y,TMP_FontAsset font,int px,string value="")
        {
            var t=Rect(name,parent,size,y).gameObject.AddComponent<TextMeshProUGUI>();
            t.font=font;t.fontSize=px;t.alignment=TextAlignmentOptions.Center;t.text=value;
            t.enableAutoSizing=true;t.fontSizeMin=12;t.fontSizeMax=px;t.raycastTarget=false;return t;
        }
        RectTransform Plate(Transform parent,string name,float y,float w,float h)
        {
            var panel=Rect(name,parent,new(w,h),y);
            panel.gameObject.AddComponent<Image>().color=new Color(.018f,.03f,.05f,.88f);
            var border=panel.gameObject.AddComponent<Outline>();
            border.effectDistance=new Vector2(1,-1);border.effectColor=new Color(.23f,.82f,1,.72f);
            return panel;
        }
        GameObject Library(GameObject obj,string folder)
        {
            string path=Root+"Prefabs/"+folder+"/"+obj.name+".prefab";
            var prefab=PrefabUtility.SaveAsPrefabAsset(obj,path);
            Object.DestroyImmediate(obj);
            return prefab;
        }
        GameObject Spawn(string path,Transform parent,Vector3 pos)
        {
            var g=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Prefabs/"+path+".prefab"),parent);
            g.transform.localPosition=pos;PrefabUtility.RecordPrefabInstancePropertyModifications(g.transform);
            return g;
        }
        void SetupHud(GameObject g,PlayerController pc)
        {
            var canvas=Rect("HUD",null,Vector2.zero,.5f);
            canvas.gameObject.AddComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
            var scale=canvas.gameObject.AddComponent<CanvasScaler>();
            scale.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scale.referenceResolution=new(1600,900);scale.matchWidthOrHeight=.5f;
            var hud=canvas.gameObject.AddComponent<LabHUD>();
            hud.idle=canvas.gameObject.AddComponent<IdleHint>();
            hud.ring=Rect("Focus",canvas,new(19,19),.5f).gameObject.AddComponent<Image>();
            string path=Root+"Art/Reticle.asset";
            var sp=AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if(!sp)
            {
                var tex=new Texture2D(64,64,TextureFormat.RGBA32,false);
                for(int x=0;x<64;x++)for(int y=0;y<64;y++)
                    tex.SetPixel(x,y,Mathf.Abs(new Vector2(x-31.5f,y-31.5f).magnitude-28)<2?Color.white:Color.clear);
                tex.Apply();
                sp=Sprite.Create(tex,new Rect(0,0,64,64),Vector2.one*.5f);
                AssetDatabase.CreateAsset(sp,path);AssetDatabase.AddObjectToAsset(tex,sp);
            }
            hud.ring.sprite=sp;
            Rect("Dot",canvas,new(4,4),.5f).gameObject.AddComponent<Image>();
            var panel=Plate(canvas,"Hint",.135f,690,54);
            var key=Plate(panel,"Key",.5f,42,40);key.anchoredPosition=new(-316,0);
            hud.key=UI(key,"Action",new(40,38),.5f,semi,22);
            hud.hint=UI(panel,"Hint text",new(610,50),.5f,semi,23);
            hud.hint.rectTransform.anchoredPosition=new(22,0);
            panel.gameObject.SetActive(false);
            hud.banner=Rect("Intro",canvas,new(800,152),.77f).gameObject.AddComponent<CanvasGroup>();
            hud.title=UI(hud.banner.transform,"Number",new(760,85),.69f,bold,64);
            hud.lesson=UI(hud.banner.transform,"Lesson",new(760,44),.23f,regular,30);
            hud.title.color=hud.lesson.color=new Color(.1f,.17f,.23f);
            hud.banner.gameObject.AddComponent<Image>().color=new Color(.92f,.97f,1,.87f);
            var values=Plate(canvas,"Telemetry",.52f,202,124);
            values.anchorMin=values.anchorMax=new(.99f,.52f);values.anchoredPosition=new(-111,0);
            hud.values=UI(values,"Readout",new(185,110),.5f,mono,21);
            hud.values.alignment=TextAlignmentOptions.Left;values.gameObject.SetActive(false);
            hud.pause=UI(Plate(canvas,"Pause",.5f,480,106),"Pause text",new(460,90),.5f,bold,24,"ПАУЗА    /    ESC — продолжить");
            hud.pause.transform.parent.gameObject.SetActive(false);
            var stat=Rect("ChamberStats",null,new(810,90),.35f);
            var stats=stat.gameObject.AddComponent<ChamberStats>();
            stats.label=UI(Plate(stat,"Result",.5f,790,80),"Stats",new(766,60),.5f,digits,22);
            stats.label.transform.parent.gameObject.SetActive(false);
            Library(stat.gameObject,"UI");
            Spawn("UI/ChamberStats",canvas,Vector3.zero);
            var fade=Rect("Fade",canvas,new(6000,6000),.5f);
            fade.gameObject.AddComponent<Image>().color=Color.black;
            fade.gameObject.AddComponent<CanvasGroup>().alpha=0;
            Library(canvas.gameObject,"UI");
            var instance=Spawn("UI/HUD",g.transform,Vector3.zero);
            pc.hand.hud=instance.GetComponent<LabHUD>();
            pc.fader.cover=Find(instance,"Fade").GetComponent<CanvasGroup>();
            pc.feedback=g.AddComponent<CameraShake>();
            var load=g.AddComponent<LevelLoader>();load.fader=pc.fader;load.stats=instance.GetComponentInChildren<ChamberStats>();
            g.AddComponent<AIVoice>();
        }

        ParticleSystem Fx(string name,Transform p,Vector3 at)=>Spawn("FX/"+name,p,at).GetComponent<ParticleSystem>();
        void BuildLibrary()
        {
            foreach(string key in new[]{"Dust","Sparks","Splash"})
            {
                var g=new GameObject(key);
                var ps=g.AddComponent<ParticleSystem>();
                var main=ps.main;main.loop=main.playOnAwake=key=="Dust";
                main.duration=key=="Dust"?6:.28f;main.startLifetime=key=="Dust"?6:.36f;
                main.startSpeed=key=="Dust"?.32f:1;main.startSize=key=="Dust"?.009f:.026f;
                var emission=ps.emission;emission.rateOverTime=key=="Dust"?9:60;
                var shape=ps.shape;shape.radius=.34f;
                g.transform.rotation=Quaternion.Euler(90,0,0);
                g.GetComponent<ParticleSystemRenderer>().sharedMaterial=palette[key=="Splash"?"Water":key=="Sparks"?"Orange":"WallPanel"];
                Library(g,"FX");
            }
            foreach(var guid in AssetDatabase.FindAssets("t:Model",new[]{Root+"Art/Models/Kit"}))
            {
                string n=System.IO.Path.GetFileNameWithoutExtension(AssetDatabase.GUIDToAssetPath(guid));
                var g=new GameObject(n);
                var model=Model("Kit/"+n.Substring(3),g.transform);
                foreach(var f in model.GetComponentsInChildren<MeshFilter>())
                    f.gameObject.AddComponent<MeshCollider>().sharedMesh=f.sharedMesh;
                Library(g,"Kit");
            }
            foreach(string n in new[]{"Normal","Flicker","Broken"})
            {
                var g=new GameObject("Lamp"+n);
                var l=Spawn("Kit/SM_HangingLamp",g.transform,Vector3.zero);
                var lamp=Obj("Light",g.transform,new(0,-1.35f,0)).AddComponent<Light>();
                lamp.range=11;lamp.intensity=24;lamp.enabled=n!="Broken";
                if(n=="Flicker")g.AddComponent<FlickerLight>().lamp=lamp;
                if(n=="Broken")foreach(var r in l.GetComponentsInChildren<Renderer>())
                    if(r.name.StartsWith("Glow")){r.sharedMaterial=palette["Dark"];PrefabUtility.RecordPrefabInstancePropertyModifications(r);}
                Library(g,"Kit");
            }
            foreach(string n in new[]{"Chair","Crate","Papers","Cable","Tape","Monitor","WallSign","Ball","Bucket","MiniCube"})
            {
                var obj=new GameObject(n);var p=obj.transform;
                GameObject Part(Vector3 at,Vector3 size,string m="Steel")=>Box(n+" part",at,size,m,p);
                switch(n)
                {
                    case "Chair":
                        Part(new(0,.46f,0),new(.53f,.06f,.5f),"Dark");
                        Part(new(0,.68f,.22f),new(.51f,.44f,.055f),"WallPanel");
                        foreach(int x in new[]{-1,1})foreach(int z in new[]{-1,1})Part(new(.2f*x,.22f,.2f*z),new(.04f,.44f,.04f));
                        break;
                    case "Papers":
                        for(int i=0;i<7;i++)Part(new(.013f*i,.004f*i,0),new(.21f,.004f,.30f),"WallPanel").transform.Rotate(0,i*7,0);
                        break;
                    case "Cable":
                        for(int i=0;i<14;i++)Part(new(i*.12f,.017f,.085f*Mathf.Sin(i*.7f)),new(.153f,.032f,.035f),"Ink").transform.Rotate(0,-24*Mathf.Cos(i*.7f),0);
                        break;
                    case "Tape":
                        Part(Vector3.zero,new(1.9f,.084f,.014f),"Ink");
                        for(int i=-6;i<=6;i++)Part(new(.14f*i,0,0),new(.074f,.09f,.015f),"Orange").transform.Rotate(0,0,-28);
                        break;
                    case "Monitor":
                        Part(new(0,.32f,0),new(.64f,.4f,.09f));Part(new(0,.32f,-.05f),new(.59f,.35f,.024f),"Ink");
                        Part(new(0,.07f,0),new(.1f,.14f,.08f));Part(new(0,.02f,0),new(.38f,.04f,.27f));
                        Part(new(.07f,.31f,-.064f),new(.006f,.3f,.003f),"Floor").transform.Rotate(0,0,36);break;
                    case "WallSign":
                        Part(new(0,0,.018f),new(4.24f,1.04f,.04f),"CyanGlow");
                        Part(Vector3.zero,new(4.2f,1,.06f),"Dark");
                        Label(p,"01",new(-1.62f,0,-.04f),.48f,Color.white);
                        Label(p,"E = m · g · h",new(.44f,0,-.04f),.24f,Color.cyan);break;
                    case "Ball":case "Bucket":case "MiniCube":
                        var geo=GameObject.CreatePrimitive(n=="Ball"?PrimitiveType.Sphere:n=="Bucket"?PrimitiveType.Cylinder:PrimitiveType.Cube);
                        geo.transform.SetParent(p,false);geo.transform.localScale=n=="Bucket"?new(.33f,.19f,.33f):Vector3.one*.24f;
                        geo.GetComponent<Renderer>().sharedMaterial=palette[n=="Ball"?"Orange":"Steel"];
                        if(n=="Bucket")Part(new(0,.19f,0),new(.21f,.006f,.21f),"Ink");
                        obj.AddComponent<Rigidbody>().mass=2;obj.AddComponent<Grabbable>();break;
                    default:
                        Part(new(0,.34f,0),Vector3.one*.68f,"Steel");
                        foreach(float y in new[]{.04f,.64f})Part(new(0,y,0),new(.7f,.08f,.7f),"Dark");
                        Collider(obj,Vector3.one*.68f,Vector3.up*.34f);break;
                }
                Library(obj,"Props");
            }
        }
        void Dress(PlayerController pc,int id,string name,string hint)
        {
            var h=pc.hand.hud;
            h.title.text=$"КАМЕРА {id:00}";h.lesson.text=name;h.idle.message=hint;
            foreach(var t in new Component[]{h.title,h.lesson,h.idle})PrefabUtility.RecordPrefabInstancePropertyModifications(t);
            var probe=Obj("Reflection",room,new(0,3,0)).AddComponent<ReflectionProbe>();
            probe.size=new(30,18,36);probe.resolution=128;
            probe.mode=UnityEngine.Rendering.ReflectionProbeMode.Realtime;
            probe.refreshMode=UnityEngine.Rendering.ReflectionProbeRefreshMode.OnAwake;
            if(id!=1)return;
            Spawn("Props/Chair",room,new(4,.02f,-4));
            Spawn("Props/Papers",room,new(3.6f,.02f,-4.2f));
            Spawn("Props/Crate",room,new(-4,.01f,5));
            Spawn("Props/Monitor",room,new(-4,.71f,5));
            Spawn("Props/Cable",room,new(-4,.02f,4));
            Spawn("Props/Ball",null,new(3,.17f,-4));
            Spawn("Props/MiniCube",null,new(-4,.16f,3));
            foreach(int side in new[]{-1,1})
            {
                Box("Scuff",new(4.913f*side,.24f,4),new(.01f,.45f,3),"Grime",room);
                Spawn("Props/Tape",room,new(side*2,2.88f,2.986f));
                Spawn("Props/Tape",room,new(0,.014f,2+side*.96f)).transform.Rotate(90,0,0);
            }
            foreach(var pos in new[]{new Vector3(0,5.5f,4),new Vector3(0,1.8f,2)})
            {
                var l=Obj("Task light",room,pos).AddComponent<Light>();l.range=4;l.intensity=6;
            }
        }
    }
}
