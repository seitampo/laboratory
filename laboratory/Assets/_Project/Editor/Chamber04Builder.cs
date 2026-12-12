using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using System.Linq;
namespace Lab.Editor
{
    public sealed partial class Chamber01Builder
    {
        [MenuItem("Lab/Build Chamber04")] public static void Build04()=>new Chamber01Builder().Room04();
        void Room04()
        {
            Begin(4,"ИМПУЛЬС","p = m·v","Настройте дугу так, чтобы она прошла через оранжевую плиту.",7,14,9,new(-4,.1f,-13),(x,z)=>Mathf.Abs(z)>6);
            var terminal=Obj("Terminal",room,new(-2.2f,0,-7.15f));
            var console=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Art/Models/Chamber04/catapult_terminal.fbx"),terminal.transform);
            console.transform.localRotation=Quaternion.Euler(0,180,0);Record(console.transform);
            foreach(var r in console.GetComponentsInChildren<Renderer>()){r.sharedMaterial=palette[r.name.Contains("Screen")?"CyanGlow":"Steel"];Record(r);}
            var l=terminal.AddComponent<Launcher>();Collider(terminal,new(.8f,2,.58f),Vector3.up);
            l.player=player;l.gate=gate;l.door=door;l.hud=Status();
            var rb=player.GetComponent<Rigidbody>();rb.mass=70;Record(rb);
            var screen=Rect("Control",terminal.transform,new(540,330),.5f);screen.localPosition=new(0,1.78f,-.25f);screen.localScale=Vector3.one*.00265f;
            var cv=screen.gameObject.AddComponent<Canvas>();cv.renderMode=RenderMode.WorldSpace;cv.worldCamera=player.view.GetComponentInChildren<Camera>();
            screen.gameObject.AddComponent<UnityEngine.UI.GraphicRaycaster>();
            screen.gameObject.AddComponent<UnityEngine.UI.Image>().color=new(.03f,.07f,.115f);
            new GameObject("UI input",typeof(UnityEngine.EventSystems.EventSystem),typeof(UnityEngine.InputSystem.UI.InputSystemUIInputModule));
            l.readout=UI(screen,"Data",new(500,316),.5f,mono,23);l.readout.alignment=TMPro.TextAlignmentOptions.Left;l.readout.raycastTarget=false;
            UnityEngine.UI.Slider Slider(float y,int lo,int hi,int start){
                var r=Rect("Track",screen,new(260,38),y);r.anchoredPosition=new(99,0);
                r.gameObject.AddComponent<UnityEngine.UI.Image>().color=new(.14f,.26f,.32f);
                var h=Rect("Grip",r,new(17,0),.5f);
                var s=r.gameObject.AddComponent<UnityEngine.UI.Slider>();
                s.targetGraphic=h.gameObject.AddComponent<UnityEngine.UI.Image>();s.targetGraphic.color=Color.cyan;
                s.minValue=lo;s.maxValue=hi;s.wholeNumbers=true;s.handleRect=h;s.value=start;return s;}
            l.angle=Slider(.8f,15,75,40);l.speed=Slider(.6f,10,40,20);l.mass=Slider(.4f,0,70,0);l.mass.interactable=false;
            Label(room,"R = v²·sin(2α) / g",new(-2,2.6f,-7),.24f,Color.cyan);
            l.arc=Obj("Trajectory",room,Vector3.zero).AddComponent<LineRenderer>();
            l.arc.positionCount=80;l.arc.widthMultiplier=.038f;l.arc.sharedMaterial=palette["CyanGlow"];l.arc.enabled=false;
            l.machine=ModelAt("Chamber04/Catapult",new(0,0,-7.55f),90);
            l.arm=Find(l.machine,"Arm");
            var deck=Find(l.machine,"Platform");deck.localRotation=Quaternion.identity;deck.localPosition=new(-1.9f,.15f,0);Record(deck);
            l.pad=Obj("Departure",room,new(0,.82f,-6.9f)).transform;
            Box("Board",new(0,-.08f,0),new(1.6f,.16f,1.6f),"Orange",l.pad,true);
            l.pad.SetParent(l.machine.transform,true);l.machine.SetActive(false);
            l.wind=Fx("Dust",player.transform,Vector3.up);
            Glow(new(0,3,-7),"Orange",6,6);
            l.cube=Box("Cargo",new(2,.45f,-8),Vector3.one*.78f,"Orange",room,true).AddComponent<Rigidbody>();
            l.cube.mass=15;l.cube.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;l.cube.gameObject.AddComponent<Grabbable>();
            var target=Trigger("Far sensor",new(0,.22f,8),new(2.7f,.54f,2.7f)).AddComponent<ImpulseSensor>();
            target.controller=l;target.goal=true;target.expected=l.cube;
            Box("Goal",new(0,.045f,8),new(2.7f,.09f,2.7f),"Orange",room);
            Glow(new(0,1,8),"Orange",5);Label(room,"15 м",new(0,1.5f,8),.55f,Color.white);
            string path=Root+"Materials/Rail.physicMaterial";var rail=AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(path);
            if(!rail){rail=new PhysicsMaterial("Rail");AssetDatabase.CreateAsset(rail,path);}
            rail.bounciness=.5f;rail.dynamicFriction=rail.staticFriction=0;
            for(int i=-1;i<=1;i+=2){
                Box("Rail",new(0,.22f,-11+i*.32f),new(10,.25f,.1f),"Steel",room,true);
                Box("Stop",new(i*5,.55f,-11),new(.25f,1.1f,1.25f),"Dark",room,true);}
            foreach(int mass in new[]{100,10}){
                var cart=Box("Cart "+mass,new(mass==100?-3:0,.9f,-11),Vector3.one,mass==100?"Dark":"WallPanel",room,true);
                var b=cart.AddComponent<Rigidbody>();b.constraints=RigidbodyConstraints.FreezeRotation|RigidbodyConstraints.FreezePositionY|RigidbodyConstraints.FreezePositionZ;b.mass=mass;
                b.collisionDetectionMode=CollisionDetectionMode.Continuous;cart.GetComponent<Collider>().sharedMaterial=rail;
                Label(cart.transform,mass+" кг",new(0,0,-.51f),.21f,mass==100?Color.white:Color.black);
                if(mass==100)cart.AddComponent<RailCart>();
                else{var sensor=Trigger("Unlock",new(4,.85f,-11),new(.5f,1,1.25f)).AddComponent<ImpulseSensor>();sensor.controller=l;sensor.expected=b;}}
            Box("Contact",new(4.45f,.86f,-11),new(.18f,1.12f,1.3f),"Gold",room);
            for(int i=0;i<24;i++)Box("Edge",new(-6+i*.5f,.02f,-6.22f),new(.24f,.045f,.36f),"Gold",room).transform.Rotate(0,25,0);
            for(int x=-6;x<=6;x+=2)for(int z=-5;z<6;z+=2)Pad(new(x,-3,z));
            foreach(int i in new[]{1,-1}){
                for(int x=-6;x<=6;x+=2)Kit("Wall_2x3_Plain",new(x,-3,i*6),i==1?0:180);
                for(int z=-5;z<=5;z+=2)Kit("Wall_2x3",new(i*7,-3,z),i*90);
                Collider(room.gameObject,new(.2f,3,12),new(i*7,-1.5f,0));
                Collider(room.gameObject,new(14,3,.2f),new(0,-1.5f,i*6));
                Piece("Stairs_3m",new(5*i,-3,-1.8f));
                var ramp=Obj("Return",room,new(5*i,-1.5f,-3.9f));ramp.transform.Rotate(35.54f,0,0);
                Collider(ramp,new(2,.14f,5.17f),new(0,-.07f,0));}
            Fx("Dust",room,new(0,-1,1));
            End();
        }
    }
}
