using TMPro;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace Lab.Editor
{
    public sealed partial class Chamber01Builder
    {
        const string Root = "Assets/_Project/";
        const string Path = Root+"Scenes/Chamber01.unity";
        readonly Dictionary<string,Material> palette = new();
        readonly HashSet<string> inspected = new();
        Transform room;
        PhysicsMaterial slide;
        Material Mat(string name, string hex, float metal=0, float glow=0)
        {
            string path = Root+"Materials/M_"+name+".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!m)
            {
                m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(m,path);
            }
            ColorUtility.TryParseHtmlString("#"+hex,out var c);
            m.SetColor("_BaseColor",c);
            m.SetFloat("_Metallic",metal);
            m.SetFloat("_Smoothness",metal>.1f ? .48f : .24f);
            if (glow>0)
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor",c.linear*glow);
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeIndirectEmission;
            }
            if (name=="Glass")
            {
                m.SetFloat("_Surface",1);
                m.SetFloat("_ZWrite",0);
                m.SetFloat("_SrcBlend",(float)BlendMode.SrcAlpha);
                m.SetFloat("_DstBlend",(float)BlendMode.OneMinusSrcAlpha);
                m.SetOverrideTag("RenderType","Transparent");
                m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                m.renderQueue=3000;
            }
            EditorUtility.SetDirty(m);
            return palette[name]=m;
        }
        void Materials()
        {
            Mat("WallPanel","E8ECEF"); Mat("Dark","293544",.46f); Mat("Floor","8796A4",.22f);
            Mat("Steel","566572",.66f); Mat("CyanGlow","3FD8FF",0,3);
            Mat("Lamp","D9F6FF",0,2.1f); Mat("Glass","69C3D52B");
            Mat("Orange","FF8A1F",0,.35f); Mat("Red","FF3B3B",0,2);
            Mat("Green","3DFF8A",0,2); Mat("Water","00AEDD",0,.65f);
            Mat("Ink","101923"); Mat("Slab","BCC2C3");
            string path=Root+"Materials/ChamberSlide.physicMaterial";
            slide=AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(path);
            if (!slide)
            {
                slide=new PhysicsMaterial("ChamberSlide");
                AssetDatabase.CreateAsset(slide,path);
            }
            slide.staticFriction=slide.dynamicFriction=.035f;
            slide.frictionCombine=PhysicsMaterialCombine.Minimum;
            EditorUtility.SetDirty(slide);
        }
        string Surface(string name, string asset)
        {
            if (name.Contains("Glass")) return "Glass";
            if (name.Contains("Cyan")) return asset.Contains("Ceiling")||asset.Contains("Lamp") ? "Lamp":"CyanGlow";
            if (name.Contains("Water")) return "Water";
            if (name.Contains("Yellow")||name.Contains("Orange")) return "Orange";
            if (name.Contains("Red")) return "Red";
            if (name.Contains("Floor")) return "Floor";
            if (name.Contains("White")||name.Contains("Panel")||name.Contains("Guard")) return "WallPanel";
            return name.Contains("Dark") ? "Dark":"Steel";
        }
        GameObject Obj(string n,Transform parent,Vector3 pos)
        {
            var g=new GameObject(n);
            g.transform.SetParent(parent,false);
            g.transform.localPosition=pos;
            return g;
        }
        Transform Find(GameObject g,string n) =>
            g.GetComponentsInChildren<Transform>(true).First(t=>t.name==n);
        Bounds BoundsOf(GameObject g)
        {
            var rs=g.GetComponentsInChildren<Renderer>();
            var b=rs.First().bounds;
            foreach(var r in rs) b.Encapsulate(r.bounds);
            return b;
        }
        GameObject Model(string path,Transform parent)
        {
            var file=Root+"Art/Models/"+path.Replace("/","/SM_")+".fbx";
            var asset=AssetDatabase.LoadAssetAtPath<GameObject>(file);
            if (!asset) throw new System.IO.FileNotFoundException(file);
            var g=(GameObject)PrefabUtility.InstantiatePrefab(asset,parent);
            foreach(var r in g.GetComponentsInChildren<Renderer>())
            {
                r.sharedMaterials=r.sharedMaterials.Select(m=>palette[Surface(m?m.name:"Dark",path)]).ToArray();
                PrefabUtility.RecordPrefabInstancePropertyModifications(r);
            }
            if (inspected.Add(path)) Debug.Log(path+" bounds: "+BoundsOf(g));
            return g;
        }
        BoxCollider Collider(GameObject g,Vector3 size,Vector3 center=default,bool trigger=false)
        {
            var c=g.AddComponent<BoxCollider>();
            c.size=size; c.center=center; c.isTrigger=trigger;
            return c;
        }
        GameObject Box(string n,Vector3 pos,Vector3 size,string mat,Transform parent,bool solid=false)
        {
            var g=GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.name=n; g.transform.SetParent(parent,false);
            g.transform.localPosition=pos;g.transform.localScale=size;
            g.GetComponent<Renderer>().sharedMaterial=palette[mat];
            if (!solid) Object.DestroyImmediate(g.GetComponent<BoxCollider>());
            return g;
        }
        TMP_Text Label(Transform parent,string s,Vector3 p,float height,Color color,float yaw=0)
        {
            var t=new GameObject("Label "+s,typeof(TextMeshPro)).GetComponent<TextMeshPro>();
            t.transform.SetParent(parent,false);
            t.transform.localPosition=p;
            t.transform.localRotation=Quaternion.Euler(0,yaw,0);
            t.font=s.Contains("=")||s.Contains("≥")||s=="01"?mono:bold;
            t.fontSize=10;t.rectTransform.sizeDelta=new(34,2);
            t.textWrappingMode=TextWrappingModes.NoWrap;
            t.alignment=TextAlignmentOptions.Center;t.color=color;t.text=s;
            t.transform.localScale=Vector3.one*height*1.5f;
            return t;
        }
        GameObject Save(GameObject g)
        {
            var path=Root+"Prefabs/"+g.name+".prefab";
            var saved=PrefabUtility.SaveAsPrefabAsset(g,path);
            if (!saved) throw new System.Exception(path);
            Object.DestroyImmediate(g);
            return saved;
        }
        GameObject Place(GameObject prefab,Vector3 p,float yaw=0)
        {
            var g=(GameObject)PrefabUtility.InstantiatePrefab(prefab);
            g.transform.SetPositionAndRotation(p,Quaternion.Euler(0,yaw,0));
            PrefabUtility.RecordPrefabInstancePropertyModifications(g.transform);
            return g;
        }
        RectTransform Rect(string n,Transform parent,Vector2 size,float y)
        {
            var r=(RectTransform)new GameObject(n,typeof(RectTransform)).transform;
            r.SetParent(parent,false);
            r.anchorMin=r.anchorMax=new Vector2(.5f,y);
            r.sizeDelta=size;
            return r;
        }
        GameObject Player()
        {
            var g=new GameObject("Player");
            var pc=g.AddComponent<PlayerController>();
            var cap=g.GetComponent<CapsuleCollider>();
            cap.height=1.8f;cap.center=Vector3.up*.9f;cap.radius=.32f;cap.sharedMaterial=slide;
            var rb=g.GetComponent<Rigidbody>();rb.mass=70;rb.useGravity=false;rb.freezeRotation=true;
            rb.interpolation=RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
            pc.fader=g.AddComponent<ScreenFader>();
            var c=Obj("Main Camera",g.transform,Vector3.up*1.65f);
            c.tag="MainCamera";c.AddComponent<AudioListener>();
            var cam=c.AddComponent<Camera>();cam.fieldOfView=72;cam.nearClipPlane=.025f;
            cam.allowHDR=true;cam.GetUniversalAdditionalCameraData().renderPostProcessing=true;
            pc.view=c.transform;
            var hand=pc.hand=c.AddComponent<Manipulator>();
            SetupHud(g,pc);
            return Save(g);
        }

        GameObject Cube()
        {
            var g=new GameObject("WaterCube");
            var model=Model("Chamber01/WaterCube",g.transform);
            Collider(g,Vector3.one,Vector3.up*.5f).sharedMaterial=slide;
            var cube=g.AddComponent<WaterCube>();
            cube.body=g.AddComponent<Rigidbody>();cube.body.mass=20;
            cube.body.freezeRotation=true;
            cube.body.interpolation=RigidbodyInterpolation.Interpolate;
            cube.body.collisionDetectionMode=CollisionDetectionMode.ContinuousSpeculative;
            g.AddComponent<Grabbable>();
            foreach(var n in new[]{"Valve_Cap","Valve_Gasket"})
            {
                var ring=Find(model,n);
                ring.localPosition=Vector3.up*(n=="Valve_Cap"?.052f:.025f);
                ring.localRotation=Quaternion.identity;
                PrefabUtility.RecordPrefabInstancePropertyModifications(ring);
            }
            cube.water=Find(model,"Water_Level");
            cube.label=Label(g.transform,"m = 20 кг",new(0,1.23f,0),.095f,Color.cyan);
            cube.label.gameObject.SetActive(false);
            return Save(g);
        }
        GameObject Station()
        {
            var g=new GameObject("FillStation");
            var model=Model("Chamber01/FillStation",g.transform);
            var s=g.AddComponent<FillStation>();
            s.wheel=Handwheel(g,model);s.coupling=Find(model,"Coupling");
            s.tips=new[]{Find(model,"Coupling_Tip"),Find(model,"Coupling_Glow")}
                .Where(t=>!t.IsChildOf(s.coupling)).ToArray();
            Collider(g,new(.5f,.36f,.5f),new(0,.18f,0),true);
            foreach(var t in new[]{s.wheel,s.coupling})
            {
                var control=t.gameObject.AddComponent<StationControl>();
                control.station=s;control.valve=t==s.wheel;
                var b=t.gameObject.AddComponent<BoxCollider>();
                if (control.valve) b.size=new(.5f,.5f,.19f);
            }
            var extension=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            extension.name="Wall feed";
            extension.transform.SetParent(g.transform,false);
            extension.transform.localPosition=new(0,2.25f,-1.31f);
            extension.transform.localRotation=Quaternion.Euler(90,0,0);
            extension.transform.localScale=new(.16f,.57f,.16f);
            extension.GetComponent<Renderer>().sharedMaterial=palette["Steel"];
            Object.DestroyImmediate(extension.GetComponent<Collider>());
            s.gauge=Label(g.transform,"Установите куб",new(.97f,1.62f,-.7f),.069f,Color.white,180);
            Box("Station display",Vector3.forward*.1f,new(12.6f,2.7f,.15f),"Ink",s.gauge.transform);
            s.spray=Fx("Splash",g.transform,new(0,1.14f,0));
            return Save(g);
        }
        GameObject Entry()
        {
            var g=new GameObject("Door");
            var model=Model("Shared/Door",g.transform);
            var d=g.AddComponent<Door>();
            d.left=Find(model,"Door_L");d.right=Find(model,"Door_R");
            d.lamp=Find(model,"StatusLamp").GetComponent<Renderer>();
            d.red=palette["Red"];d.green=palette["Green"];
            foreach(var t in new[]{d.left,d.right})t.gameObject.AddComponent<BoxCollider>();
            return Save(g);
        }
        GameObject Kit(string asset,Vector3 pos,float yaw=0,string marker=null)
        {
            var g=Model("Kit/"+asset,room);
            if (marker!=null)
            {
                var feature=g.GetComponentsInChildren<Renderer>().First(t=>t.name.StartsWith(marker));
                if (feature.bounds.center.z>0) yaw+=180;
            }
            g.transform.SetPositionAndRotation(pos,Quaternion.Euler(0,yaw,0)*g.transform.rotation);
            PrefabUtility.RecordPrefabInstancePropertyModifications(g.transform);
            return g;
        }
        BreakableSlab Slab(PlayerController pc,AIVoice voice)
        {
            var pos=new Vector3(0,-.1f,2);
            var slab=Box("Breakable slab",pos,new(2,.2f,2),"Slab",null,true).AddComponent<BreakableSlab>();
            slab.player=pc;slab.voice=voice;
            slab.cracks=new Transform[3];
            for(int i=0;i<4;i++)
            {
                var group=Obj("Fracture "+i,slab.transform,new(0,.515f,0));
                for(int k=0;k<4;k++)
                {
                    var a=(i*22+k*90+8)*Mathf.Deg2Rad;
                    var line=Box("Crack",new(.2f*Mathf.Sin(a),0,.2f*Mathf.Cos(a)),new(.01f,.02f,.41f),"Ink",group.transform);
                    line.transform.Rotate(0,a*Mathf.Rad2Deg,0);
                }
                if(i>0){slab.cracks[i-1]=group.transform;group.SetActive(false);}
            }
            for(int i=0;i<4;i++)
            {
                var t=Obj("Edge",slab.transform,new(0,.52f,0));
                t.transform.Rotate(0,90*i,0);
                Box("Warning",new(0,0,.48f),new(.94f,.02f,.024f),"Amber",t.transform);
            }
            var debris=new GameObject("Fragments").transform;
            slab.fragments=new Rigidbody[20];
            for(int i=0;i<20;i++)
            {
                var part=Box("Shard "+i,pos+new Vector3((i%5-2)*.4f,0,(i/5-1.5f)*.5f),
                    new(.37f,.17f,.47f),"Slab",debris,true);
                slab.fragments[i]=part.AddComponent<Rigidbody>();
                part.SetActive(false);
            }
            var dust=slab.dust=Obj("Dust",null,new(0,.03f,2)).AddComponent<ParticleSystem>();
            dust.transform.rotation=Quaternion.Euler(-90,0,0);
            var main=dust.main;main.playOnAwake=false;main.loop=false;
            main.startSpeed=1.6f;main.startSize=.08f;main.startLifetime=.7f;
            var em=dust.emission;em.rateOverTime=0;
            em.SetBursts(new[]{new ParticleSystem.Burst(0,65)});
            dust.GetComponent<ParticleSystemRenderer>().sharedMaterial=palette["Slab"];
            return slab;
        }
        void Lighting()
        {
            RenderSettings.ambientMode=AmbientMode.Flat;
            RenderSettings.ambientLight=new Color(.33f,.43f,.56f);
            RenderSettings.fog=true;RenderSettings.fogMode=FogMode.Exponential;
            RenderSettings.fogDensity=.008f;RenderSettings.fogColor=new Color(.009f,.019f,.036f);
            var sun=Obj("Soft key",null,new(0,8,0)).AddComponent<Light>();
            sun.type=LightType.Directional;sun.intensity=.36f;sun.shadows=LightShadows.Soft;
            sun.transform.rotation=Quaternion.Euler(53,-34,0);
            foreach(int x in new[]{-5,5})
            foreach(int z in new[]{-8,3})
            {
                Kit("HangingLamp",new(x,14,z));
                var lamp=Glow(new(x,x<0?7.2f:9.6f,z),"Lamp",z>0?29:25,15);
                lamp.color=new Color(.84f,.92f,1);
                Fx("Dust",room,lamp.transform.position);
            }
            var vol=new GameObject("Global Volume").AddComponent<Volume>();
            vol.isGlobal=true;
            string path=Root+"Settings/LabVolume.asset";
            var profile=AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if (!profile)
            {
                profile=ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile,path);
            }
            T Effect<T>() where T:VolumeComponent
            {
                if (profile.TryGet<T>(out var existing)) return existing;
                var effect=profile.Add<T>();
                AssetDatabase.AddObjectToAsset(effect,profile);
                return effect;
            }
            var bloom=Effect<Bloom>();bloom.intensity.Override(.5f);bloom.threshold.Override(1.1f);
            Effect<FilmGrain>().intensity.Override(.12f);Effect<WhiteBalance>().temperature.Override(-6);
            Effect<Vignette>().intensity.Override(.22f);
            Effect<Tonemapping>().mode.Override(TonemappingMode.ACES);
            vol.sharedProfile=profile;
            foreach(var effect in profile.components) EditorUtility.SetDirty(effect);
            EditorUtility.SetDirty(profile);
        }
        [MenuItem("Lab/Build Chamber01")]
        public static void Build() => new Chamber01Builder().BuildScene();
        void BuildScene()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            var previous=SceneManager.GetSceneByPath(Path);
            if(previous.isLoaded && previous.isDirty)
            {
                Debug.LogError("Save changes in Chamber01 before rebuilding.");
                return;
            }
            foreach(string n in new[]{"Materials","Prefabs"})
                if(!AssetDatabase.IsValidFolder(Root+n))AssetDatabase.CreateFolder("Assets/_Project",n);
            inspected.Clear();
            Materials();
            Style();
            if(SceneManager.GetActiveScene().isDirty)throw new System.Exception("Save scene before building");
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            SceneManager.SetActiveScene(scene);
            {
                BuildPotential();
                AssetDatabase.SaveAssets();
                if(!EditorSceneManager.SaveScene(scene,Path)) throw new System.IO.IOException(Path);
                Selection.activeObject=player.gameObject;
                Debug.Log("Chamber01 built and saved.");
            }

        }
    }
}
