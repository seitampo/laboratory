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
    public sealed class Chamber01Builder
    {
        const string Root = "Assets/_Project/";
        const string Path = Root+"Scenes/Chamber01.unity";
        readonly Dictionary<string,Material> palette = new();
        readonly HashSet<string> inspected = new();
        Transform room;
        PhysicsMaterial slide;
        Font Font => Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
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
            Mat("WallPanel","E4EBF0"); Mat("Dark","293544",.46f); Mat("Floor","8796A4",.22f);
            Mat("Steel","566572",.66f); Mat("CyanGlow","36EAFF",0,2.5f);
            Mat("Lamp","D9F6FF",0,2.1f); Mat("Glass","69C3D52B");
            Mat("Orange","FF9D20",0,.35f); Mat("Red","FF352B",0,2);
            Mat("Green","48FA81",0,2); Mat("Water","00AEDD",0,.65f);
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
        TextMesh Label(Transform parent,string s,Vector3 p,float height,Color color,float yaw=0)
        {
            var g=Obj("Label "+s,parent,p);
            g.transform.localRotation=Quaternion.Euler(0,yaw,0);
            var t=g.AddComponent<TextMesh>();
            t.font=Font;t.fontSize=96;t.characterSize=height/7;
            t.alignment=TextAlignment.Center;t.anchor=TextAnchor.MiddleCenter;t.color=color;t.text=s;
            g.GetComponent<Renderer>().sharedMaterial=t.font.material;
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
        Text Caption(Transform parent,string n,float y,float width)
        {
            var panel=Rect(n,parent,new(width,58),y);
            panel.gameObject.AddComponent<Image>().color=new Color(.016f,.035f,.06f,.86f);
            var t=Rect("Text",panel,new(width-24,56),.5f).gameObject.AddComponent<Text>();
            t.font=Font;t.fontSize=23;t.alignment=TextAnchor.MiddleCenter;
            t.resizeTextForBestFit=true;t.resizeTextMinSize=16;t.resizeTextMaxSize=23;
            panel.gameObject.SetActive(false);
            return t;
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
            var tool=Model("Shared/Manipulator",c.transform);
            tool.transform.localPosition=new(.212f,-.162f,.36f);
            tool.transform.localRotation=Quaternion.Euler(0,-12,0);
            tool.transform.localScale=Vector3.one*.6f;
            PrefabUtility.RecordPrefabInstancePropertyModifications(tool.transform);
            hand.emitter=Find(tool,"EmitterGlow");
            hand.beam=c.AddComponent<LineRenderer>();
            hand.beam.positionCount=2;hand.beam.widthMultiplier=.012f;
            hand.beam.sharedMaterial=palette["CyanGlow"];hand.beam.enabled=false;
            var hud=Rect("HUD",g.transform,Vector2.zero,.5f);
            hud.gameObject.AddComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
            var scaler=hud.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new(1600,900);scaler.matchWidthOrHeight=.5f;
            Rect("Reticle",hud,new(7,7),.5f).gameObject.AddComponent<Image>().color=Color.black;
            Rect("Dot",hud,new(4,4),.5f).gameObject.AddComponent<Image>();
            hand.hint=Caption(hud,"Interaction",.19f,840);
            g.AddComponent<AIVoice>().subtitle=Caption(hud,"Subtitles",.09f,1080);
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
            s.wheel=Find(model,"ValveWheel");s.coupling=Find(model,"Coupling");
            s.tips=new[]{Find(model,"Coupling_Tip"),Find(model,"Coupling_Glow")}
                .Where(t=>!t.IsChildOf(s.coupling)).ToArray();
            Collider(g,new(.5f,.36f,.5f),new(0,.18f,0),true);
            foreach(var t in new[]{s.wheel,s.coupling})
            {
                var control=t.gameObject.AddComponent<StationControl>();
                control.station=s;control.valve=t==s.wheel;
                var b=t.gameObject.AddComponent<BoxCollider>();
                if (control.valve) b.size=Vector3.Max(b.size,Vector3.one*.32f);
            }
            var extension=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            extension.name="Wall feed";
            extension.transform.SetParent(g.transform,false);
            extension.transform.localPosition=new(0,2.25f,-1.31f);
            extension.transform.localRotation=Quaternion.Euler(90,0,0);
            extension.transform.localScale=new(.16f,.57f,.16f);
            extension.GetComponent<Renderer>().sharedMaterial=palette["Steel"];
            Object.DestroyImmediate(extension.GetComponent<Collider>());
            s.gauge=Label(g.transform,"Установите куб",new(.93f,1.53f,0),.085f,Color.white,180);
            Box("Station display",Vector3.forward*.012f,new(1.28f,.25f,.018f),"Ink",s.gauge.transform);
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
        void Architecture()
        {
            room=new GameObject("01 | Structure").transform;
            for(int x=-4;x<=4;x+=2)
            for(int z=-6;z<=6;z+=2)
            {
                if (x!=0||z!=2)
                {
                    var floor=Kit(Mathf.Abs(x)==4 && z%4==0?"FloorGrate_2x2":"Floor_2x2",new(x,0,z));
                    floor.transform.position-=Vector3.up*BoundsOf(floor).max.y;
                    PrefabUtility.RecordPrefabInstancePropertyModifications(floor.transform);
                    Collider(floor,new(2,.2f,2),new(0,-.1f-floor.transform.position.y,0));
                }
                Kit("Ceiling_2x2",new(x,9,z));
            }
            Collider(room.gameObject,new(10,.2f,14),new(0,9.1f,0));
            for(int tier=0;tier<3;tier++)
            foreach(int i in new[]{-1,1})
            {
                var wall=tier==0?"Wall_2x3":"Wall_2x3_Plain";
                for(int x=-4;x<=4;x+=2)Kit(wall,new(x,tier*3,i*7),i==1?0:180,"Panel");
                for(int z=-6;z<=6;z+=2)Kit(wall,new(i*5,tier*3,z),90*i,"Panel");
                foreach(int j in new[]{-1,1})
                    Collider(Kit("Pillar_3m",new(i*4.77f,tier*3,j*6.77f)),new(.42f,3,.42f),new(0,1.5f,0));
            }
            foreach(int i in new[]{-1,1})
            {
                Collider(room.gameObject,new(.2f,9,14),new(5*i,4.5f,0));
                Collider(room.gameObject,new(10,9,.2f),new(0,4.5f,7*i));
                for(int z=-6;z<=6;z+=2)Kit("Pipe_2m",new(4.65f*i,7.9f,z),90);
                for(int z=4;z<=6;z+=2)Collider(Kit("Railing_2m",new(i*2.97f,3,z),90),new(2,1.1f,.08f),new(0,.55f,0));
            }
            for(int x=-2;x<=2;x+=2)
            for(int z=4;z<=6;z+=2)Kit("Platform_2x2",new(x,3,z),0,"EdgeStripe");
            Collider(room.gameObject,new(6,.25f,4),new(0,2.875f,5));
            Collider(Kit("Railing_2m",new(2,3,3)),new(2,1.1f,.08f),new(0,.55f,0));
            var stairs=Kit("Stairs_3m",Vector3.zero);
            var bounds=BoundsOf(stairs);
            float run=bounds.size.z;
            stairs.transform.rotation=Quaternion.Euler(0,bounds.center.z<0?180:0,0);
            stairs.transform.position=new(-2,0,3-run);
            PrefabUtility.RecordPrefabInstancePropertyModifications(stairs.transform);
            // A single walkable incline avoids twelve collider lips.
            var ramp=Obj("Stair slope",room,new(-2,1.5f,3-run/2));
            ramp.transform.rotation=Quaternion.Euler(-Mathf.Atan2(3,run)*Mathf.Rad2Deg,0,0);
            Collider(ramp,new(2,.14f,Mathf.Sqrt(9+run*run)),new(0,-.07f,0));
            foreach(int i in new[]{-1,1})
                Collider(ramp,new(.07f,.86f,Mathf.Sqrt(9+run*run)),new(.98f*i,.43f,0));
            foreach(int side in new[]{-1,1})
            for(int j=0;j<=3;j++)
            {
                float f=(j+.5f)/4;
                Box("Rail post",new(-2+side*.97f,3*f+.42f,3-run+run*f),
                    new(.055f,.77f,.055f),"Dark",room);
            }
            // Stop the load slipping sideways while pushing through the opening.
            foreach(int i in new[]{-1,1})
                Box("Guide",new(.82f*i,3.04f,3.84f),new(.08f,.08f,1.66f),"Orange",room,true);
            foreach(int i in new[]{-1,1})
            {
                Box("Pit lining",new(i*1.075f,-2,2),new(.15f,4,2),"Dark",room,true);
                Box("Pit lining",new(0,-2,2+i*1.075f),new(2,4,.15f),"Dark",room,true);
                Box("Pit strip",new(i*.99f,-3.5f,2),new(.025f,.045f,2),"CyanGlow",room);
            }
            Box("Pit floor",new(0,-4.1f,2),new(2,.2f,2),"Floor",room,true);
            var exit=Obj("Exit to Chamber02",null,new(0,-3.28f,2));
            Collider(exit,new(2,1.42f,2),default,true);
            exit.AddComponent<LevelExit>();
            Box("Lesson header",new(0,6.78f,6.87f),new(9.2f,1.38f,.06f),"Dark",room);
            Label(room,"01",new(-3.5f,6.79f,6.81f),.88f,Color.white);
            Label(room,"m = ρ · V     /     E = m · g · h",new(.98f,6.78f,6.8f),.344f,Color.white);
            Box("Threshold",new(4.85f,2.05f,2),new(.06f,.94f,3.55f),"Dark",room);
            Label(room,"E ≥ 18 кДж",new(4.8f,2.05f,2),.38f,new Color(1,.68f,.15f),90);
            for(int i=0;i<9;i++)
                Box("Tally",new(-4.91f,1.55f,-4.4f+i*.065f),new(.018f,.29f,.016f),"Ink",room)
                    .transform.Rotate(i==4? -65:5+i,0,0);
            for(int i=0;i<2;i++)
            {
                Box("Balcony support",new(2.75f,1.38f,3.3f+i*3.2f),new(.26f,2.76f,.26f),"Dark",room,true);
                Box("Support light",new(2.75f,1.88f,3.16f+i*3.2f),new(.07f,1.5f,.02f),"CyanGlow",room);
            }
            Box("Dock instructions",new(2.01f,4.55f,6.84f),new(2.91f,.99f,.06f),"Dark",room);
            Label(room,"E   /   ЗАПРАВКА",new(2.01f,4.74f,6.8f),.155f,Color.cyan);
            Label(room,"E на кубе — снять фиксатор",new(2.01f,4.4f,6.8f),.112f,Color.white);
            Box("Height marker",new(-4.86f,2.7f,.8f),new(.05f,1.08f,2.5f),"Dark",room);
            Label(room,"↑   3 м",new(-4.8f,2.7f,.8f),.42f,Color.cyan,-90);
            foreach(var t in room.GetComponentsInChildren<Transform>()) t.gameObject.isStatic=true;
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
                Box("Warning",new(0,0,.48f),new(.97f,.02f,.034f),"Orange",t.transform);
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
            RenderSettings.ambientLight=new Color(.54f,.62f,.72f);
            RenderSettings.fog=true;RenderSettings.fogMode=FogMode.Exponential;
            RenderSettings.fogDensity=.012f;RenderSettings.fogColor=new Color(.65f,.76f,.85f);
            var sun=Obj("Soft key",null,new(0,8,0)).AddComponent<Light>();
            sun.type=LightType.Directional;sun.intensity=.55f;sun.shadows=LightShadows.Soft;
            sun.transform.rotation=Quaternion.Euler(53,-34,0);
            foreach(int x in new[]{-2,2})
            foreach(int z in new[]{-3,4})
            {
                foreach(var part in Kit("HangingLamp",new(x,9,z)).GetComponentsInChildren<Transform>())
                    part.gameObject.isStatic=true;
                var lamp=Obj("Cool light",null,new(x,7.57f,z)).AddComponent<Light>();
                lamp.type=LightType.Point;lamp.range=13;lamp.intensity=26;
                lamp.color=new Color(.83f,.93f,1);
            }
            var vol=new GameObject("Global Volume").AddComponent<Volume>();
            vol.isGlobal=true;
            string path=Root+"Materials/Chamber01Volume.asset";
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
            var bloom=Effect<Bloom>();bloom.intensity.Override(.6f);bloom.threshold.Override(1);
            Effect<Vignette>().intensity.Override(.17f);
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
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
            SceneManager.SetActiveScene(scene);
            try
            {
                Architecture();
                Lighting();
                var player=Place(Player(),new(-1.05f,.045f,-5.96f)).GetComponent<PlayerController>();
                var voice=player.GetComponent<AIVoice>();
                Place(Cube(),new(-2,.035f,-2.36f),180);
                var station=Place(Station(),new(0,3,5.04f),180).GetComponent<FillStation>();
                station.viewer=player.view;
                PrefabUtility.RecordPrefabInstancePropertyModifications(station);
                Place(Entry(),new(0,0,-6.62f));
                var eye=new GameObject("AIEye");
                var mount=Model("Shared/AIEye",eye.transform);
                foreach(var name in new[]{"Joint","Head"})
                {
                    var part=Find(mount,name);
                    part.localPosition=Vector3.down*(name=="Head"?.52f:.46f);
                    part.localRotation=Quaternion.identity;
                    PrefabUtility.RecordPrefabInstancePropertyModifications(part);
                }
                var observer=Place(Save(eye),new(.4f,8.96f,2.1f));
                var logic=new GameObject("Lesson 01").AddComponent<Chamber01>();
                logic.player=player;logic.slab=Slab(player,voice);
                var intro=logic.gameObject.AddComponent<ChamberIntro>();
                intro.head=Find(observer,"Head");intro.lens=Find(observer,"Lens");
                intro.player=player.view;intro.voice=voice;intro.slab=logic.slab;
                AssetDatabase.SaveAssets();
                if(previous.isLoaded) EditorSceneManager.CloseScene(previous,true);
                if(!EditorSceneManager.SaveScene(scene,Path)) throw new System.IO.IOException(Path);
                Selection.activeObject=player.gameObject;
                Debug.Log("Chamber01 built and saved.");
            }
            catch
            {
                if(previous.isLoaded) EditorSceneManager.CloseScene(scene,true);
                throw;
            }
        }
    }
}
