using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Linq;

namespace Lab.Editor
{
    public sealed partial class Chamber01Builder
    {
        [MenuItem("Lab/Build Chamber02")] public static void Build02()=>new Chamber01Builder().Room02();
        GravityManager shaft;
        void Room02()
        {
            if(Application.isPlaying||SceneManager.GetActiveScene().isDirty)throw new System.Exception("Save changes first");
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            sceneName="Chamber02";number=2;
            Materials();Style();Mat("Gold","FFBF24",.22f,.53f);
            foreach(string key in new[]{"Floor","WallPanel","Steel","Dark","Naval","Amber"})
                palette[key]=Ink("Used_"+key);
            room=new GameObject("02 | Inversion well").transform;
            player=Installed("Player",new(0,.06f,-13.9f)).GetComponent<PlayerController>();
            Dress(player,2,"ПРИТЯЖЕНИЕ","Проверьте питание генератора.");
            var banner=player.hand.hud.banner.GetComponent<RectTransform>();
            banner.anchorMin=banner.anchorMax=new(.16f,.89f);Record(banner);
            shaft=room.gameObject.AddComponent<GravityManager>();
            shaft.player=player;
            shaft.spawn=Obj("Intake",room,player.transform.position).transform;
            shaft.landing=Obj("Receiving deck",room,new(-2,6.06f,8)).transform;
            Structure02();
            Hardware02();
            Atmosphere02();
            End();
        }
        void Deck02(string name,float x,float y,float z,float w,float d,bool ceiling=false)
        {
            int s=ceiling?-1:1;
            Box(name,new(x,y-.26f*s,z),new(w,.47f,d),"Dark",room);
            Collider(room.gameObject,new(w,.5f,d),new(x,y-.25f*s,z));
            int nx=Mathf.RoundToInt(w/2),nz=Mathf.RoundToInt(d/2);
            float dx=w/nx,dz=d/nz;
            for(int i=0;i<nx;i++)for(int j=0;j<nz;j++){
                var p=new Vector3(x-w/2+dx*(i+.5f),y-.045f*s,z-d/2+dz*(j+.5f));
                Box("Removable panel",p,new(dx-.025f,.09f,dz-.025f),(i+j)%4==0?"Steel":"Floor",room);
            }
            foreach(int side in new[]{-1,1}){
                Box("Insulator",new(x,y-.22f*s,z+side*(d/2-.026f)),new(w-.025f,.17f,.08f),"Naval",room);
                Box("Deck edge",new(x+side*(w/2-.085f),y+.006f*s,z),new(.065f,.012f,d-.08f),ceiling?"Violet":"Amber",room);
            }
        }
        void Rail02(Vector3 from,Vector3 to,bool inverse=false)
        {
            var axis=to-from;var mid=(from+to)/2;
            var up=inverse?Vector3.down:Vector3.up;
            int count=Mathf.CeilToInt(axis.magnitude/1.8f);
            for(int j=0;j<=count;j++)
                Box("Stanchion",from+axis*j/count+up*.52f,new(.09f,1.04f,.09f),"Steel",room);
            var length=new Vector3(Mathf.Abs(axis.x),0,Mathf.Abs(axis.z));
            Box("Safety rail",mid+up*1.04f,length+Vector3.one*.075f,"Amber",room);
            Box("Knee rail",mid+up*.49f,length+Vector3.one*.055f,"Steel",room);
            Collider(room.gameObject,length+new Vector3(.09f,1.07f,.09f),mid+up*.535f);
        }
        void Structure02()
        {
            Deck02("Receiving bay",0,0,-11.5f,18,9);
            Deck02("Service passage",6.1f,0,-2,3.4f,10);
            Deck02("Field relay",-5.64f,2.5f,-2,4.48f,4);
            Deck02("Return deck",0,6,10.5f,18,9);
            Deck02("Inverted service walk",-5.64f,11.6f,-.5f,4.48f,7,true);
            Deck02("Inverted crosswalk",-4.26f,11.6f,4.5f,7.24f,3,true);
            Deck02("Ceiling supply",-2.85f,11.6f,8,4.42f,4,true);
            Deck02("Shuttle recess",6,0,4.5f,3,3);
            foreach(int s in new[]{-1,1}){
                Collider(room.gameObject,new(.22f,21,32),new(9*s,4.5f,0));
                Collider(room.gameObject,new(18,21,.22f),new(0,4.5f,16*s));
                for(int y=-3;y<15;y+=3){
                    for(int x=-8;x<=8;x+=2)Kit(y==0?"Wall_2x3":"Wall_2x3_Plain",new(x,y,16*s),s>0?0:180,"Panel");
                    for(int z=-15;z<=15;z+=2)Kit(y==0?"Wall_2x3":"Wall_2x3_Plain",new(s*9,y,z),s*90,"Panel");
                }
                for(int z=-12;z<=12;z+=6){
                    float x=8.72f*s;
                    Box("Load column",new(x,5,z),new(.5f,20,.54f),"Steel",room,true);
                    Box("Inspection slit",new(x-s*.27f,6,z),new(.042f,6.7f,.11f),"Lamp",room);
                    Box("Truss",new(0,14.23f,z+s*.3f),new(18,.54f,.28f),"Steel",room);
                }
                for(int j=0;j<3;j++)Box("Bus",new(s*8.25f,3.8f+j*.32f,0),new(.3f,.23f,31.6f),j==1?"Amber":"Dark",room);
                Box("Hatch jamb",new(s*5.35f,7.92f,12),new(7.1f,3.84f,.46f),"Naval",room,true);
                Box("Light return",new(s*1.83f,7.6f,11.73f),new(.08f,2.99f,.05f),"Lamp",room);
                for(int i=0;i<4;i++)Box("Airlock rib",new(1.61f*s,7.5f,12.7f+i*.68f),new(.18f,3,.24f),"Dark",room,true);
                Box("Channel",new(s*1.35f,6.013f,13.31f),new(.047f,.017f,2.52f),"CyanGlow",room);
                Box("Exit side",new(s*1.82f,7.5f,13.65f),new(.26f,3,3.4f),"Ink",room,true);
            }
            Box("Ceiling",new(0,15.2f,0),new(18,.4f,32),"Dark",room,true);
            Installed("Door",new(0,0,-15.58f));
            shaft.door=Installed("Door",new(0,6,12),180).GetComponent<Door>();
            Box("Lintel",new(0,9.53f,12),new(18,1,.58f),"Steel",room,true);
            Box("Airlock",new(0,9.26f,13.7f),new(3.8f,.5f,3.7f),"Ink",room,true);
            var blackout=Mat("Transit02","010203");
            blackout.shader=Shader.Find("Universal Render Pipeline/Unlit");
            Box("Beyond",new(0,7.5f,15.5f),new(4.5f,4,.1f),"Transit02",room);
            shaft.exit=Trigger("Threshold",new(0,7.45f,14),new(3.42f,3,.75f));
            shaft.exit.AddComponent<LevelExit>();shaft.exit.SetActive(false);
            Label(room,"02",new(-5.32f,8.12f,11.71f),1.42f,Color.white);
            Label(room,"ШЛЮЗ",new(0,9.51f,11.68f),.28f,Color.white);
            Rail02(new(-3.23f,0,-7.1f),new(4.32f,0,-7.1f));
            Rail02(new(-7.64f,2.5f,-.11f),new(-3.58f,2.5f,-.11f));
            Rail02(new(-3.52f,2.5f,-3.77f),new(-3.52f,2.5f,-.17f));
            Rail02(new(-3.53f,11.6f,-3.7f),new(-3.53f,11.6f,2.83f),true);
            Rail02(new(-.78f,11.6f,3.17f),new(-.78f,11.6f,9.88f),true);
            Rail02(new(-8.6f,6,6.12f),new(4.25f,6,6.12f));
            Rail02(new(4.56f,0,-6.91f),new(4.56f,0,2.9f));
            for(int j=0;j<5;j++){
                float z=-6+j*2;
                Piece("Pipe_2m",new(7.96f,2.8f,z),new(0,90,0));
                Box("Service lamp",new(7.72f,2.5f,z),new(.08f,.12f,1.25f),"Lamp",room);
                Box("Service duct",new(7.96f,1.3f,z),new(.34f,2.6f,2),"Naval",room,true);
                Box("Track",new(5.09f,.012f,z),new(.074f,.014f,1.66f),"Gold",room);
            }
            Box("Relay tower",new(-5.64f,-.69f,-2),new(4.13f,5.38f,3.61f),"Naval",room,true);
            for(int i=0;i<4;i++)Box("Field stripe",new(-5.65f,1.98f-i*.44f,-3.83f),new(2.08f-i*.36f,.059f,.04f),"Violet",room);
            Box("Mask",new(-5.65f,1.34f,-3.86f),new(1,.54f,.034f),"Naval",room);
            Label(room,"± g",new(-5.64f,1.34f,-3.89f),.24f,Color.white);
            Box("Battery deck foundation",new(0,1.1f,10.5f),new(17.8f,8.77f,8.91f),"Naval",room,true);
            for(int x=-8;x<9;x+=2)Box("Buttress",new(x,1.35f,6.08f),new(.26f,8.1f,.18f),"Steel",room);
            for(int i=0;i<3;i++)Box("Service line",new(-5.65f+i*.36f,12.62f,1),new(.29f,1.05f,10),"Dark",room);
        }

        GravityNode Port02(GravityNode.Kind kind,Vector3 foot,string caption,bool upside=false,float yaw=0)
        {
            bool socket=kind<=GravityNode.Kind.Door;
            var t=Obj("Circuit | "+kind,room,foot).transform;
            t.localRotation=Quaternion.Euler(0,yaw,upside?180:0);
            var node=t.gameObject.AddComponent<GravityNode>();
            node.kind=kind;node.manager=shaft;
            Box("Shoe",new(0,.07f,0),new(1.02f,.14f,.74f),"Dark",t);
            Box("Upright",new(0,.67f,0),new(.46f,1.15f,.38f),"Steel",t);
            Box("Enclosure",new(0,1.22f,0),new(1.05f,1.03f,.4f),"WallPanel",t);
            Box("Trim",new(0,1.21f,-.21f),new(.91f,.95f,.05f),"Ink",t);
            Collider(t.gameObject,new(1.08f,1.76f,.76f),new(0,.88f,-.13f));
            if(socket){
                var model=Model("Chamber02/BatterySocket",t);
                model.transform.localRotation=Quaternion.Euler(0,180,0)*model.transform.localRotation;
                Fit02(model,new(0,1.31f,-.3f),.64f);
                node.cradle=Obj("Contacts",t,new(0,1.3f,-.53f)).transform;
                node.cradle.localRotation=Quaternion.Euler(0,90,0);
            }else{
                Box("Switch",new(0,1.32f,-.27f),new(.54f,.44f,.12f),"Steel",t);
                Box("Button",new(0,1.32f,-.35f),new(.37f,.26f,.09f),kind==GravityNode.Kind.Call?"Gold":"Violet",t);
            }
            Label(t,caption,new(0,.872f,-.244f),.086f,Color.white);
            node.indicator=Box("Live",new(0,1.772f,0),new(.88f,.064f,.33f),"Amber",t).GetComponent<Renderer>();
            node.on=palette["Green"];node.off=palette["Amber"];
            return node;
        }
        void Fit02(GameObject model,Vector3 local,float target)
        {
            var t=model.transform;
            var size=BoundsOf(model).size;
            t.localScale*=target/Mathf.Max(size.x,size.y,size.z);
            t.position+=t.parent.TransformPoint(local)-BoundsOf(model).center;
            Record(t);
        }
        PowerCell Battery02(Vector3 p,bool inverted)
        {
            var dock=Obj("Magnetic shelf",room,p).transform;
            if(inverted)dock.localRotation=Quaternion.Euler(0,0,180);
            Box("Plinth",new(0,.43f,0),new(.99f,.86f,.68f),"Naval",dock,true);
            Box("Contact bar",new(0,.88f,0),new(1.14f,.055f,.77f),"Gold",dock);
            Box("Clamp",new(0,.935f,0),new(1.08f,.053f,.73f),"Steel",dock);
            var h=Obj("Cell home",dock,new(0,1.19f,0)).transform;
            var item=Obj("Portable cell",room,h.position);
            item.transform.rotation=h.rotation;
            var model=Model("Chamber02/Battery",item.transform);
            Fit02(model,Vector3.zero,.83f);
            foreach(var part in model.GetComponentsInChildren<Renderer>())
                if(part.name.Contains("Band")||part.name.Contains("Battery")||part.name.Contains("Glow")){
                    part.sharedMaterial=palette["Gold"];Record(part);}
            var size=BoundsOf(model).size;
            Collider(item,size);
            var body=item.AddComponent<Rigidbody>();body.mass=4;body.isKinematic=true;body.useGravity=false;
            body.collisionDetectionMode=CollisionDetectionMode.ContinuousSpeculative;
            item.AddComponent<GravityBody>().manager=shaft;
            var cell=item.AddComponent<PowerCell>();cell.manager=shaft;cell.home=h;
            Glow(h.position+(inverted?Vector3.down:Vector3.up)*.62f,"Gold",1.8f,2.6f);
            return cell;
        }

        void Hardware02()
        {
            var g=ModelAt("Chamber02/GravityGenerator",new(0,2.5f,0));
            g.transform.localScale=Vector3.one*2.28f;
            shaft.inner=Find(g,"Ring_A");shaft.outer=Find(g,"Ring_B");
            var r=Find(g,"Core").GetComponent<Renderer>();
            shaft.standby=palette["Violet"];
            shaft.charged=Mat("FieldActive","C798FF",.18f,4.15f);
            shaft.core=r;r.sharedMaterial=shaft.standby;Record(r);
            shaft.reactor=Glow(r.bounds.center,"Violet",3,10);
            Box("Reactor spine",new(0,-.54f,0),new(2.5f,5.94f,2.5f),"Dark",room,true);
            Box("Induction mount",new(0,2.47f,0),new(3.4f,.21f,3.4f),"Steel",room);
            for(int i=0;i<5;i++)Box("Flux band",new(0,2.09f-i*.46f,0),new(2.62f,.075f,2.62f),"Violet",room);
            for(int side=-1;side<=1;side+=2){
                Box("Feed rail",new(side*1.16f,1.16f,-2.6f),new(.16f,.15f,5.13f),"Steel",room);
                Box("Conduit",new(side*1.16f,.36f,-5.14f),new(.16f,1.75f,.16f),"Dark",room);
            }
            shaft.dust=Fx("Dust",room,Vector3.zero);
            shaft.first=Battery02(new(-1.46f,0,-10.43f),false);
            shaft.second=Battery02(new(-4.21f,11.6f,6.94f),true);
            shaft.initialRack=shaft.second.home;
            shaft.upperRack=Obj("Battery return",room,new(-2.62f,6.32f,9)).transform;
            Box("Recovery tray",new(-2.62f,6.04f,9),new(1.1f,.08f,.78f),"Steel",room);
            shaft.field=Port02(GravityNode.Kind.Field,new(-3.83f,0,-7.91f),"ПОЛЕ");
            shaft.reverse=Port02(GravityNode.Kind.Reverse,new(-5.6f,2.5f,-.73f),"ИНВЕРСИЯ");
            shaft.restore=Port02(GravityNode.Kind.Restore,new(-2.58f,11.6f,9.37f),"ВОЗВРАТ",true);
            shaft.liftPort=Port02(GravityNode.Kind.Lift,new(7.17f,6,7.72f),"ПОДЪЁМНИК",false,90);
            shaft.lockA=Port02(GravityNode.Kind.Door,new(-2.62f,6,11.34f),"ШЛЮЗ  I");
            shaft.lockB=Port02(GravityNode.Kind.Door,new(2.62f,6,11.34f),"ШЛЮЗ  II");
            shaft.callTop=Port02(GravityNode.Kind.Call,new(3.89f,6,6.72f),"ВЫЗОВ",false,-90);
            shaft.callBase=Port02(GravityNode.Kind.Call,new(7.19f,0,2.18f),"ВЫЗОВ",false,90);
            var lift=Obj("Freight elevator",room,new(6,6,4.5f));
            shaft.lift=lift.AddComponent<Rigidbody>();shaft.lift.isKinematic=true;
            shaft.lift.interpolation=RigidbodyInterpolation.Interpolate;
            Collider(lift,new(2.99f,6.36f,2.99f),new(0,-3.18f,0));
            Box("Piston",new(0,-3.23f,0),new(2.945f,6.03f,2.945f),"Steel",lift.transform);
            Box("Table",new(0,-.117f,0),new(2.98f,.234f,2.98f),"Amber",lift.transform);
            Box("Tread",new(0,.002f,0),new(2.68f,.01f,2.68f),"Dark",lift.transform);
            for(int i=-1;i<=1;i++)
                Box("Stripe",new(.29f*i,.012f,0),new(.135f,.009f,.87f),"Gold",lift.transform).transform.Rotate(0,22,0);
            for(int j=0;j<2;j++){
                Box("Guide rail",new(7.62f,4,3.27f+2.5f*j),new(.21f,8,.27f),"Dark",room,true);
                Box("Pilot light",new(7.48f,4,3.27f+2.5f*j),new(.05f,7.81f,.079f),"Gold",room);
            }
            Label(room,"ЛИФТ",new(5.99f,2.33f,2.998f),.32f,Color.white).transform.SetParent(lift.transform,true);
            Label(room,"ЛИФТ",new(6,.02f,-6.46f),.26f,Color.white).transform.rotation=Quaternion.Euler(90,0,0);
            Label(room,"0,37 g",new(-4.64f,.027f,-9.24f),.25f,Color.white).transform.rotation=Quaternion.Euler(90,0,0);
        }

        void Atmosphere02()
        {
            Lighting();
            var m=shaft;
            var eye=Installed("ObserverRail",new(.44f,7.68f,-4.62f));
            m.observer=eye.GetComponent<RailObserver>();m.observer.target=player.view;Record(m.observer);
            foreach(int side in new[]{-1,1}){
                Box("Hanger",new(.44f+side*2.18f,11,-4.62f),new(.15f,6.71f,.27f),"Steel",room);
                Box("Window post",new(5.9f+side*2.04f,3.02f,-11.29f),new(.22f,3.82f,.38f),"Dark",room);
            }
            Box("Booth",new(5.87f,1.05f,-12.81f),new(4.31f,2.1f,3.48f),"Naval",room,true);
            Box("Glazing",new(5.87f,3.45f,-11.17f),new(4.2f,2.69f,.048f),"Glass",room,true);
            Box("Roof",new(5.87f,4.82f,-12.81f),new(4.31f,.26f,3.48f),"Steel",room,true);
            Box("Window seal",new(5.87f,2.15f,-11.06f),new(4.31f,.16f,.29f),"Steel",room);
            Prop("Crate",new(5.34f,2.11f,-12.13f));
            Prop("Monitor",new(5.34f,2.81f,-12.13f),28);
            Prop("Cable",new(4.93f,2.13f,-11.79f));
            Glow(new(6,3.95f,-12.41f),"CyanGlow",4,4);
            Glow(new(-2.74f,3.6f,-11.3f),"Lamp",16,8);
            Glow(new(-5.67f,4.7f,-3.17f),"Lamp",8,6);
            Glow(new(1,9,8.5f),"Lamp",21,10);
            Glow(new(-3.36f,9.62f,6.83f),"Lamp",6,6);
            Glow(new(5.74f,7.92f,5.46f),"Gold",5,5);
            Glow(new(5.45f,2.62f,-1),"Lamp",6,4);
            for(int i=0;i<3;i++){
                Prop("Crate",new(-7.5f+i*1.05f,0,-14.15f),12*i);
                Box("Cable tray",new(-5.72f+i*.14f,.015f,-9.37f),new(.086f,.024f,4.53f),i==1?"Violet":"Dark",room);
            }
            foreach(float z in new[]{-3.62f,2.75f,5.66f,9.55f}){
                float x=z>6?-3.1f:-5.6f;
                Box("Suspension",new(x,13.48f,z),new(.38f,2.83f,.38f),"Steel",room);
                Box("Coupling",new(x,12.31f,z),new(.73f,.36f,.68f),"Amber",room);
            }
            Box("Service spine",new(0,10.22f,12),new(17.94f,.45f,.82f),"Dark",room);
            for(int j=0;j<8;j++)
                Box("Vent",new(-5.24f,6.34f+j*.066f,11.73f),new(2.64f,.036f,.08f),"Steel",room);
            var stains=Ink("Seepage");
            foreach(int s in new[]{1,-1})foreach(int z in new[]{-9,-3,3,9})
                Print(room,"Condensate",new(8.84f*s,8.32f,z),new(4.4f,3.1f),new(0,90*s,0),stains);
            Print(room,"Wheel marks",new(1,.014f,-11.2f),new(3.3f,1.3f),new(90,-7,0),Ink("Slide"));
            var here=Finish("WasHere",FinishMap("IWasHere",768,154,b=>b.Message("Я БЫЛ ТУТ",new(.33f,.07f,.04f,.86f))),null,true);
            Mark(Print(room,"Former test subject",new(-8.84f,1.42f,-10.43f),new(1.6f,.33f),new(0,-90,4),here),"02.here");
            Mark(Print(room,"Reverse side",new(-5.48f,11.584f,1.57f),new(1.18f,.39f),new(-90,0,180),Ink("Chalk")),"02.again");
            Mark(Print(room,"Behind the lift",new(5.6f,6.017f,9.16f),new(.92f,.28f),new(90,155,0),Ink("Dust")),"02.doubt");
            m.fragments=new Transform[10];
            for(int i=0;i<m.fragments.Length;i++){
                m.fragments[i]=Box("Loose foil",new(-3.09f+i*.14f,.02f,-8.35f+.83f*Mathf.Sin(i*4.2f)),new(.116f,.004f,.16f),"WallPanel",room).transform;
                m.fragments[i].Rotate(0,i*39,0);
            }
            Box("Coolant",new(0,-2.23f,0),new(18,.3f,14),"Water",room);
            Box("Reservoir",new(0,-2.5f,0),new(18,.25f,14),"Ink",room);
            Trigger("Live coolant",new(0,-2.32f,0),new(18,1.3f,14)).AddComponent<KillZone>();
            m.arcs=new LineRenderer[9];
            for(int i=0;i<m.arcs.Length;i++){
                float z=-5.95f+i*1.35f;
                float x=i<3?-5.5f:i<6?2.96f:-4.1f;
                var line=Obj("Short circuit",room,Vector3.zero).AddComponent<LineRenderer>();
                m.arcs[i]=line;line.positionCount=11;line.widthMultiplier=.031f;
                line.sharedMaterial=palette["CyanGlow"];
                for(int j=0;j<11;j++)line.SetPosition(j,new(x-1.22f+.244f*j,-1.29f,z));
                foreach(int side in new[]{1,-1}){
                    Box("Electrode",new(x+side*1.22f,-1.88f,z),new(.25f,1.21f,.25f),"Steel",room);
                    Box("Voltage",new(x+side*1.22f,-1.4f,z),new(.28f,.074f,.28f),"CyanGlow",room);
                }
                if(i%2==0)Glow(new(x,-1.2f,z),"CyanGlow",3,3.1f);
            }
        }
    }
}
