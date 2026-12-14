using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Linq;
namespace Lab.Editor
{
    public sealed partial class Chamber01Builder
    {
        RailObserver Hall(int id,int w,int d,Vector3 start,string lesson,string hint){
            if(Application.isPlaying||SceneManager.GetActiveScene().isDirty)throw new System.Exception("Save scene first");
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            number=id;sceneName="Chamber0"+id;
            Materials();Style();
            foreach(string key in new[]{"Floor","WallPanel","Steel","Dark","Naval","Amber"})palette[key]=Ink("Used_"+key);
            room=new GameObject(sceneName+" | Architecture").transform;
            player=Installed("Player",start).GetComponent<PlayerController>();
            Dress(player,id,lesson,hint);
            var banner=player.hand.hud.banner.GetComponent<RectTransform>();
            banner.anchorMin=banner.anchorMax=new(.16f,.89f);Record(banner);
            Lighting();
            int north=14;
            Box("Roof",new(0,14.22f,(north-d)*.5f),new(w*2,.44f,north+d),"Dark",room,true);
            foreach(int s in new[]{-1,1}){
                int end=s==1?north:-d;
                Collider(room.gameObject,new(.2f,24,north+d),new(s*w,3,(north-d)*.5f));
                Collider(room.gameObject,new(w*2,24,.2f),new(0,3,end));
                for(int y=0;y<14;y+=3){
                    for(int z=-d+1;z<north;z+=2)Kit("Wall_2x3_Plain",new(s*w,y,z),s*90,"Panel");
                    for(int x=1-w;x<w;x+=2)Kit("Wall_2x3_Plain",new(x,y,end),s==1?0:180,"Panel");
                }
                for(int z=-d+2;z<14;z+=6){
                    Box("Column",new(s*(w-.26f),6.9f,z),new(.44f,14,.42f),"Steel",room,true);
                    Box("Return light",new(s*(w-.49f),5.71f,z),new(.035f,4,.09f),"Lamp",room);
                    Print(room,"Leak",new(s*(w-.165f),8,z+1.89f),new(3.5f,4),new(0,s*90,0),Ink("Seepage"));
                    if(s==1)Box("Truss",new(0,13.42f,z),new(2*w,.92f,.36f),"Steel",room);
                }
                for(int j=0;j<3;j++)Box("Conduit",new(s*(w-.4f),10.2f+j*.42f,(north-d)*.5f),new(.58f,.35f,north+d),"Naval",room);
                Box("Portal",new(s*(w+1.8f)/2,2,11.36f),new(w-1.8f,4,.54f),"Naval",room,true);
                Box("Edge light",new(s*1.92f,1.54f,11.062f),new(.06f,2.96f,.07f),"Lamp",room);
                Box("Tunnel",new(s*1.8f,1.6f,12.6f),new(.27f,3.2f,2.5f),"Ink",room,true);
                for(int j=0;j<4;j++)Box("Rib",new(s*1.57f,1.5f,11.7f+.55f*j),new(.15f,3,.13f),"Steel",room,true);
            }
            Box("Lintel",new(0,3.63f,11.36f),new(3.6f,.74f,.54f),"Steel",room,true);
            Box("Tunnel roof",new(0,3.29f,12.7f),new(3.6f,.3f,2.54f),"Ink",room);
            palette["Transit02"]=AssetDatabase.LoadAssetAtPath<Material>(Root+"Materials/M_Transit02.mat");
            Box("Beyond",new(0,1.56f,13.69f),new(3.6f,3.2f,.09f),"Transit02",room);
            door=Installed("Door",new(0,0,11.36f),180).GetComponent<Door>();
            gate=Trigger("Threshold",new(0,1.4f,12.73f),new(3.4f,3,.6f));gate.AddComponent<LevelExit>();gate.SetActive(false);
            Glow(new(0,3.3f,9.3f),"Lamp",12,6);
            var eye=Installed("ObserverRail",new(3.65f,5.63f,6.58f)).GetComponent<RailObserver>();
            eye.target=player.view;Record(eye);
            foreach(int s in new[]{-1,1})Box("Drop rail",new(3.65f+s*2.16f,9.9f,6.58f),new(.18f,8.28f,.26f),"Steel",room);
            return eye;
        }
        [MenuItem("Lab/Build Chamber04")] public static void Build04()=>new Chamber01Builder().Room04();
        void Room04(){
            var eye=Hall(4,7,18,new(-3.6f,.05f,-16.75f),"ИМПУЛЬС","Тележки можно поменять местами. Скорость старта постоянна.");
            Deck02("Dispatch",0,0,-12,14,12);Deck02("Receiver",0,0,10,14,8);
            var terminal=Obj("Terminal",room,new(-2.18f,0,-7.8f));
            var console=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Art/Models/Chamber04/catapult_terminal.fbx"),terminal.transform);
            console.transform.localRotation=Quaternion.Euler(0,180,0);Record(console.transform);
            var l=terminal.AddComponent<Launcher>();Collider(terminal,new(.92f,1.65f,.67f),new(0,.82f,0));
            l.player=player;l.gate=gate;l.door=door;l.observer=eye;l.lit=palette["Green"];
            var rb=player.GetComponent<Rigidbody>();rb.mass=70;Record(rb);
            l.display=Label(terminal.transform,"ОЖИДАНИЕ",new(0,1.54f,-.17f),.105f,Color.cyan);
            Box("Mount",new(0,1.34f,0),new(.23f,.39f,.12f),"Steel",terminal.transform);
            Box("Instrument",new(0,1.53f,-.087f),new(1.04f,.29f,.14f),"Naval",terminal.transform);
            var hud=player.hand.hud;
            if(!hud.GetComponent<GraphicRaycaster>())hud.gameObject.AddComponent<GraphicRaycaster>();
            var screen=Plate(hud.transform,"Launch control",.19f,644,198);
            l.panel=screen.gameObject;
            screen.GetComponent<Image>().color=new Color(.014f,.034f,.054f,.96f);
            screen.GetComponent<Outline>().effectColor=new Color(.09f,.5f,.62f,.44f);
            l.readout=UI(screen,"Data",new(292,124),.61f,mono,21);
            l.readout.lineSpacing=12;l.readout.alignment=TMPro.TextAlignmentOptions.Left;l.readout.rectTransform.anchoredPosition=new(-148,0);
            UI(screen,"Keys",new(610,42),.14f,semi,20,"E   Закрыть                       F   Пуск груза");
            Slider Control(float y,int lo,int hi,int start){
                var r=Rect("Track",screen,new(277,24),y);r.anchoredPosition=new(150,0);
                r.gameObject.AddComponent<Image>().color=new(.14f,.26f,.32f);
                var h=Rect("Grip",r,new(17,34),.5f);
                var slider=r.gameObject.AddComponent<Slider>();
                slider.targetGraphic=h.gameObject.AddComponent<Image>();slider.targetGraphic.color=Color.cyan;
                slider.minValue=lo;slider.maxValue=hi;slider.wholeNumbers=true;slider.handleRect=h;slider.value=start;
                slider.navigation=new UnityEngine.UI.Navigation{mode=UnityEngine.UI.Navigation.Mode.None};return slider;}
            l.angle=Control(.765f,15,65,42);l.speed=Control(.59f,16,40,23);
            screen.gameObject.SetActive(false);
            l.keys=screen.Find("Keys").GetComponent<TMPro.TMP_Text>();
            BallisticDisplay(l);
            var machine=ModelAt("Chamber04/Catapult",new(0,-.35f,-7.95f),90);
            l.arm=Find(machine,"Arm");var deck=Find(machine,"Platform");
            deck.localRotation=Quaternion.identity;deck.localPosition=new(-1.9f,.15f,0);Record(deck);
            l.pad=Obj("Departure",room,new(0,.49f,-7.3f)).transform;
            Box("Board",new(0,-.073f,0),new(1.66f,.146f,1.6f),"Amber",l.pad,true);
            Box("Tread",new(0,.003f,0),new(1.48f,.008f,1.42f),"Dark",l.pad);
            for(int i=0;i<3;i++)Box("Grating",new(0,.091f+i*.158f,-8.86f+i*.338f),new(1.72f,.18f,.35f),"Steel",room);
            var ramp=Obj("Boarding slope",room,new(0,.244f,-8.58f));ramp.transform.Rotate(-26,0,0);
            Collider(ramp,new(1.72f,.11f,1.19f),new(0,-.04f,0));
            l.wind=Fx("Dust",player.transform,Vector3.up);l.wind.Stop();
            Glow(new(0,3,-7.4f),"Orange",10,6);
            var cargo=Obj("Cargo",room,new(2.64f,.55f,-8.14f));
            Collider(cargo,Vector3.one*.78f);
            l.cube=cargo.AddComponent<Rigidbody>();l.cube.mass=15;l.cube.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
            cargo.AddComponent<Grabbable>();
            Box("Crate",Vector3.zero,Vector3.one*.76f,"WallPanel",cargo.transform);
            foreach(int s in new[]{-1,1})Box("Rib",new(.28f*s,0,0),new(.094f,.78f,.78f),"Amber",cargo.transform);
            Label(cargo.transform,"15 кг",new(0,0,-.384f),.13f,Color.black);
            var sensor=Trigger("Load cell",new(0,.175f,8.35f),new(2.6f,.29f,2.5f)).AddComponent<ImpulseSensor>();
            sensor.controller=l;
            l.target=Box("Target",new(0,.046f,8.35f),new(2.8f,.092f,2.7f),"Orange",room,true).GetComponent<Renderer>();
            Box("Core",new(0,.093f,8.35f),new(2.47f,.01f,2.38f),"Dark",room);
            Glow(new(0,.98f,8.35f),"Orange",6);
            for(int s=-1;s<=1;s+=2){
                Box("Locator",new(1.5f*s,.54f,8.4f),new(.145f,1.09f,.22f),"Steel",room);
                Box("Optical target",new(1.5f*s,.76f,8.27f),new(.084f,.59f,.065f),"Orange",room);
                Box("Board guide",new(.851f*s,.427f,-7.3f),new(.039f,.096f,1.56f),"Orange",room);
            }
            Label(room,"15,6 м",new(0,-.37f,5.91f),.24f,Color.white);
            Box("Range",new(0,-.37f,5.95f),new(1.68f,.53f,.05f),"Naval",room);
            RailBench(l);Gantry(l);End();
        }
        void BallisticDisplay(Launcher l){
            Material Ink04(string id,Color color){
                var m=Mat(id,"FFFFFF");
                m.shader=Shader.Find("Universal Render Pipeline/Unlit");
                m.SetColor("_BaseColor",color);EditorUtility.SetDirty(m);
                return m;
            }
            Ink04("ScopeGround",new(.055f,.102f,.145f));
            Ink04("ScopeGrid",new(.136f,.213f,.271f));
            Ink04("ScopeFill",new(.26f,.368f,.436f));
            var blue=Ink04("ScopeRay",new(.065f,1.56f,2.15f));
            l.blockedInk=Ink04("ScopeAmber",new(2.2f,.48f,.035f));
            l.clearInk=Ink04("ScopeGreen",new(.03f,2.2f,.55f));
            // Isolated elevation drawing outside the hall, in the same metre coordinates.
            var chart=Obj("Elevation display",room,new(30,0,0)).transform;
            l.caption=chart.gameObject;
            Box("Canvas",new(-1,4,0),new(.05f,100,200),"ScopeGround",chart);
            for(int z=-17;z<=17;z++)
                Box("Grid",new(-.9f,6,z),new(.025f,26,.024f),"ScopeGrid",chart);
            for(int y=-6;y<=19;y++)
                Box("Grid",new(-.88f,y,0),new(.025f,.024f,35),"ScopeGrid",chart);
            Box("Floor",new(-.76f,0,0),new(.02f,.027f,35),"ScopeFill",chart);
            for(int s=-1;s<=1;s+=2){
                Box("Deck",new(-.46f,-.23f,11.5f*s),new(.1f,.46f,11),"ScopeFill",chart);
                Box("Edge",new(-.38f,-.019f,11.5f*s),new(.09f,.037f,11),"ScopeRay",chart);
            }
            Box("Launch",new(0,.245f,-7.3f),new(.12f,.49f,1.6f),"ScopeFill",chart);
            Box("Bed",new(.12f,.49f,-7.3f),new(.09f,.064f,1.6f),"ScopeRay",chart);
            Box("Payload",new(.11f,.91f,-7.3f),new(.08f,.78f,.78f),"ScopeAmber",chart);
            Box("Sensor",new(.12f,.078f,8.35f),new(.1f,.155f,2.7f),"ScopeAmber",chart);
            for(int s=-1;s<=1;s+=2)
                Box("Gate",new(.15f,.21f,8.35f+s*1.35f),new(.085f,.42f,.051f),"ScopeAmber",chart);
            Label(chart,"СТАРТ",new(.2f,-.78f,-7.3f),.28f,new(.61f,.84f,1),-90);
            Label(chart,"ПРИЁМНИК",new(.2f,-.78f,8.35f),.28f,new(1,.77f,.44f),-90);
            Label(chart,"15,6 м",new(.2f,-1.44f,8.35f),.205f,Color.white,-90);
            l.shieldView=Obj("Shutter section",chart,Vector3.zero).transform;
            Box("Screen",new(-.35f,2.42f,0),new(.1f,4.84f,.56f),"ScopeFill",l.shieldView);
            for(int i=0;i<12;i++)
                Box("Hatch",new(-.23f,.24f+i*.389f,0),new(.03f,.072f,.51f),"ScopeGrid",l.shieldView).transform.Rotate(34,0,0);
            Box("Limit",new(-.12f,.033f,0),new(.077f,.073f,.74f),"ScopeAmber",l.shieldView);
            Label(l.shieldView,"ЗАСЛОНКА",new(.03f,1.62f,1.78f),.205f,new(.65f,.8f,.91f),-90);
            l.arc=Obj("Trajectory",chart,Vector3.zero).AddComponent<LineRenderer>();
            l.arc.useWorldSpace=false;l.arc.positionCount=0;l.arc.widthMultiplier=.054f;l.arc.sharedMaterial=blue;
            l.impact=Obj("First contact",chart,Vector3.zero).AddComponent<LineRenderer>();
            l.impact.useWorldSpace=false;l.impact.loop=true;l.impact.positionCount=32;l.impact.widthMultiplier=.071f;
            chart.gameObject.SetActive(false);
        }
        void RailBench(Launcher l){
            Box("Partition",new(-1.77f,3.03f,-12),new(10.46f,6.15f,.42f),"Naval",room,true);
            Box("Canopy",new(0,5.99f,-14.99f),new(14,.41f,6.3f),"Steel",room);
            Box("Lock",new(5.25f,4.55f,-12),new(3.55f,3,.49f),"Steel",room,true);
            l.hatch=Obj("Dispatch gate",room,new(5.25f,0,-12)).transform;
            Box("Rolling door",new(0,1.56f,0),new(3.52f,3.18f,.21f),"Dark",l.hatch,true);
            for(int i=0;i<9;i++)Box("Slat",new(0,.2f+i*.34f,-.11f),new(3.44f,.32f,.05f),"Steel",l.hatch);
            Label(room,"04",new(-4.6f,3.42f,-12.24f),1.46f,Color.white);
            Label(room,"p = m·v",new(-.48f,3.35f,-12.24f),.46f,new(.58f,.8f,.89f));
            Box("Lamp",new(-1.1f,4.98f,-12.47f),new(9.3f,.075f,.19f),"Lamp",room);
            Glow(new(-3,3.37f,-14.9f),"Lamp",14,7);Glow(new(3,3,-14.7f),"Lamp",9,6);
            for(int i=0;i<4;i++){
                Box("Duct",new(-1.22f,4.07f+i*.14f,-12.28f),new(4.65f,.072f,.10f),"Dark",room);
                Box("Cabinet",new(-4.9f+2.03f*i,1.04f,-12.24f),new(1.98f,1.97f,.12f),"Steel",room);
            }
            Box("Rail bed",new(-1.12f,.27f,-13.89f),new(9.37f,.54f,1.39f),"Dark",room,true);
            foreach(int s in new[]{-1,1})Box("Rail",new(-1.12f,.59f,-13.89f+s*.38f),new(9.4f,.12f,.1f),"Steel",room);
            for(int i=0;i<29;i++)Box("Graduation",new(-5.54f+i*.31f,.44f,-14.6f),new(.038f,i%5==0?.185f:.09f,.02f),"WallPanel",room);
            var mat=AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(Root+"Materials/Rail.physicMaterial");
            Rigidbody Cart(float station,int mass){
                var c=Obj("Carrier "+mass,room,new(station,1.145f,-13.89f));
                Collider(c,new(1,.98f,1));c.GetComponent<Collider>().sharedMaterial=mat;
                var b=c.AddComponent<Rigidbody>();b.mass=mass;b.useGravity=false;b.isKinematic=true;
                b.constraints=RigidbodyConstraints.FreezeRotation|RigidbodyConstraints.FreezePositionY|RigidbodyConstraints.FreezePositionZ;
                Box("Ballast",Vector3.zero,new(.985f,.96f,.98f),mass==100?"Dark":"WallPanel",c.transform);
                foreach(int side in new[]{-1,1})Box("Clamp",new(side*.41f,0,0),new(.092f,1,1.01f),"Steel",c.transform);
                Label(c.transform,mass+" кг",new(0,0,-.497f),.179f,mass==100?Color.white:Color.black);
                Box("Bogie",new(0,-.426f,0),new(1.022f,.152f,1.11f),"Steel",c.transform);
                foreach(float x in new[]{-.32f,.32f}){
                    var hub=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    Object.DestroyImmediate(hub.GetComponent<Collider>());hub.name="Axle";
                    hub.transform.SetParent(c.transform,false);hub.transform.localPosition=new(x,-.422f,0);
                    hub.transform.localScale=new(.172f,.57f,.172f);hub.transform.localRotation=Quaternion.Euler(90,0,0);
                    hub.GetComponent<Renderer>().sharedMaterial=palette["Dark"];
                    Box("Bearing",new(x,-.422f,-.581f),new(.067f,.067f,.025f),"Amber",c.transform);
                }
                var ctl=c.AddComponent<RailCart>();ctl.system=l;
                return b;
            }
            l.first=Cart(-3.65f,10);l.second=Cart(-.42f,100);
            var change=Box("Exchange",new(-2.02f,.8f,-14.69f),new(.83f,.51f,.22f),"Amber",room,true);
            var m=change.AddComponent<RailCart>();m.system=l;m.swap=true;
            Label(room,"<  > ",new(-2.02f,.82f,-14.815f),.2f,Color.black);
            Box("Contact housing",new(3.4f,1,-13.89f),new(.42f,1.48f,1.24f),"Steel",room,true);
            l.contact=Box("Latch",new(3.17f,1.12f,-13.89f),new(.096f,1.06f,1.29f),"Orange",room).GetComponent<Renderer>();
            for(int j=0;j<3;j++)Box("Bus",new(3.38f+j*.16f,2.21f,-13.9f),new(.13f,2.35f,.14f),"Steel",room);
            Prop("Papers",new(-5,.02f,-15.4f));Print(room,"Track dirt",new(.4f,.013f,-15.3f),new(3,1),new(90,5,0),Ink("Slide"));
        }
        void Gantry(Launcher l){
            l.shutter=Obj("Freight shutter",room,new(0,3.22f,0)).transform;
            Box("Blast shield",new(0,2.42f,0),new(9.1f,4.84f,.56f),"Naval",l.shutter,true);
            for(int i=-3;i<=3;i++)Box("Sheet",new(i*1.27f,2.45f,-.293f),new(1.24f,4.46f,.07f),"Steel",l.shutter);
            Box("Warning bar",new(0,.14f,-.35f),new(9.15f,.24f,.18f),"Amber",l.shutter);
            for(int i=-10;i<=10;i++)Box("Stripe",new(.42f*i,.14f,-.45f),new(.17f,.26f,.014f),"Ink",l.shutter).transform.Rotate(0,0,28);
            Label(l.shutter,"04",new(0,2.66f,-.35f),1.53f,Color.white);
            Label(l.shutter,"ГРУЗОВОЙ ПРОЛЁТ",new(0,1.24f,-.35f),.26f,new(.6f,.8f,.91f));
            for(int s=-1;s<=1;s+=2){
                Box("Guide tower",new(s*4.92f,2,0),new(.78f,23,1.31f),"Dark",room,true);
                Box("Track",new(s*4.92f,3,-.69f),new(.29f,20,.15f),"Steel",room);
                Box("Clearance",new(s*4.92f,2.22f,-.79f),new(.09f,2,.06f),"Lamp",room);
                Box("Cable",new(s*3.5f,6,0),new(.115f,12,.13f),"Steel",l.shutter);
                Rail02(new(s*1.53f,0,-6.13f),new(s*6.74f,0,-6.13f));
                Rail02(new(s*1.87f,0,6.13f),new(s*6.74f,0,6.13f));
                Box("Vault",new(0,-4.63f,s*6.22f),new(14,8.48f,.44f),"Naval",room,true);
                Box("Well",new(s*6.81f,-4.5f,0),new(.38f,9,12),"Steel",room);
                for(int j=0;j<4;j++){
                    Box("Return",new(s*6.42f,-2.1f-j*1.6f,0),new(.63f,.35f,12),"Dark",room);
                    Box("Sub light",new(0,-1.09f-j*1.8f,s*5.96f),new(6,.056f,.09f),"CyanGlow",room);
                }
                Fx("Dust",room,new(s*2,-2,0));Glow(new(s*3,4,-4),"Lamp",14,8);
            }
            Box("Well floor",new(0,-9,0),new(14,.25f,12),"Ink",room);
            Trigger("Recovery",new(0,-5,0),new(14,2,12)).AddComponent<KillZone>();
            Check(new(4.91f,0,-10.37f));
            Prop("Crate",new(-5.7f,0,-10.87f));
            Glow(new(4.4f,2,-10),"Lamp",7,5);
            Print(room,"Scuffs",new(2.28f,.014f,-8.36f),new(2.6f,1),new(90,33,0),Ink("Slide"));
        }
    }
}
