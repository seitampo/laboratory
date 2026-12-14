using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using System.Linq;
namespace Lab.Editor
{
    public sealed partial class Chamber01Builder
    {
        [MenuItem("Lab/Build Chamber05")] public static void Build05()=>new Chamber01Builder().Room05();
        void Room05(){
            var eye=Hall(5,8,12,new(0,.06f,-10.5f),"ОПТИКА","Белый свет включает приёмник у шкафа. Колесо поворачивает зеркало, R возвращает оптику.");
            foreach(var light in room.GetComponentsInChildren<Light>()){
                light.intensity*=.32f;Record(light);
            }
            RenderSettings.ambientLight=new(.16f,.23f,.32f);
            RenderSettings.fogDensity=.018f;
            Deck02("Optical floor",0,0,1,16,26);
            var l=room.gameObject.AddComponent<LaserBeam>();l.player=player;l.door=door;l.gate=gate;l.observer=eye;
            l.lit=palette["Green"];l.lines=new LineRenderer[4];
            for(int i=0;i<4;i++){
                var line=Obj("Spectrum "+i,room,Vector3.zero).AddComponent<LineRenderer>();l.lines[i]=line;
                line.positionCount=0;line.widthMultiplier=i==0?.036f:.03f;
                var ray=Mat("OpticalRay"+i,"FFFFFF");
                ray.shader=Shader.Find("Universal Render Pipeline/Unlit");
                var tint=new[]{new Color(2.3f,2.45f,2.55f),new Color(4,.027f,.014f),new Color(.04f,3,.19f),new Color(.027f,.32f,4)};
                ray.SetColor("_BaseColor",tint[i]);line.sharedMaterial=ray;line.numCapVertices=4;
                line.shadowCastingMode=ShadowCastingMode.Off;
            }
            ModelAt("Chamber05/LaserEmitter",new(-7.86f,.84f,-7),90);
            l.source=Obj("White source",room,new(-7.31f,.84f,-7)).transform;l.source.Rotate(0,90,0);
            l.optics=new OpticMirror[4];
            foreach(int i in new[]{0,1,2}){
                var g=ModelAt("Chamber05/Mirror",new[]{new Vector3(-4.35f,.01f,-7),new Vector3(2,.01f,-5.2f),new Vector3(3,.01f,1.3f)}[i]);
                Box("Support",new(0,.255f,0),new(.076f,.35f,.076f),"Steel",g.transform);
                var m=Mobile(g);l.optics[i]=m;
                m.pivot=Find(g,"Mirror_Pivot");m.pivot.localRotation=Quaternion.Euler(0,i==0?-25:35,0)*Quaternion.Euler(-90,0,0);
                m.pivot.localPosition=Vector3.zero;
                var glass=Find(g,"Mirror_Glass").GetComponent<Renderer>();glass.sharedMaterial=palette["Lamp"];Record(glass);
                m.pivot.position+=g.transform.position+Vector3.up*.83f-glass.bounds.center;Record(m.pivot);
                var plane=Obj("Reflect",m.pivot,m.pivot.InverseTransformPoint(glass.bounds.center));plane.layer=3;
                Collider(plane,new(.73f,.027f,.91f));
            }
            var prism=Obj("Prism trolley",room,new(2.8f,.01f,-2.12f));
            var stand=Obj("Crystal",prism.transform,new(0,.51f,0));Model("Chamber05/Prism",stand.transform);
            var crystal=Find(stand,"PrismGlass").GetComponent<Renderer>();crystal.sharedMaterial=palette["Glass"];Record(crystal);
            Box("Stand",new(0,.26f,0),new(.82f,.51f,.64f),"Naval",prism.transform);
            Box("Rim",new(0,.49f,0),new(.84f,.048f,.65f),"CyanGlow",prism.transform);
            l.optics[3]=Mobile(prism);
            Collider(prism,new(.82f,.38f,.64f),new(0,.32f,0));
            l.prism=Collider(prism,new(.8f,.49f,.5f),new(0,.83f,0));
            l.relay=ModelAt("Chamber05/LaserReceiver",new(-3,.035f,-2),180).transform;
            l.photocell=Collider(l.relay.gameObject,new(.42f,.64f,.21f),Vector3.up*.8f,true);
            l.relayLamp=Find(l.relay.gameObject,"IndicatorLights").GetComponent<Renderer>();
            l.relayLamp.sharedMaterial=palette["Lamp"];Record(l.relayLamp);
            var rec=ModelAt("Chamber05/LaserReceiver",new(-3.36f,.035f,9.41f),180);
            l.receiver=Collider(rec,new(.53f,.57f,.22f),Vector3.up*.8f,true);
            l.lamps=Find(rec,"IndicatorLights").GetComponent<Renderer>();l.lamps.sharedMaterial=palette["Red"];Record(l.lamps);
            Glow(new(-3.35f,1.4f,9.23f),"Red",4,3.8f);Glow(new(-3,2,-2),"Lamp",7,4);
            Reservoir(l);OpticalRoom(l);End();
        }
        OpticMirror Mobile(GameObject g){
            var body=g.AddComponent<Rigidbody>();body.constraints=RigidbodyConstraints.FreezeRotation;body.mass=6;
            body.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
            g.AddComponent<Grabbable>();Collider(g,new(.67f,.135f,.63f),Vector3.up*.0675f);
            var m=g.AddComponent<OpticMirror>();m.hand=player.hand;return m;
        }
        void Reservoir(LaserBeam l){
            var tank=ModelAt("Chamber05/WaterTank",new(-1.1f,0,4),-52);
            l.carriage=tank.transform;l.liquid=Find(tank,"Water_Level");l.wheel=Find(tank,"Tap_Wheel");
            var waterMat=Mat("Fluid05","1CBFEA68");waterMat.CopyPropertiesFromMaterial(palette["Glass"]);waterMat.color=new(.1f,.68f,.94f,.42f);
            l.liquid.GetComponent<Renderer>().sharedMaterial=waterMat;Record(l.liquid.GetComponent<Renderer>());
            var fluid=Obj("Water",tank.transform,Vector3.zero);fluid.layer=4;
            l.water=Collider(fluid,new(1.86f,.5f,.86f),new(0,.44f,0),true);
            Collider(tank,new(2,1.53f,1),new(0,.765f,0));
            foreach(bool drain in new[]{false,true}){
                var t=Obj("Valve",tank.transform,drain?new(-1.19f,.32f,0):l.carriage.InverseTransformPoint(l.wheel.position));
                Collider(t,new(.46f,.36f,.49f));
                var tap=t.AddComponent<OpticTap>();tap.drain=drain;tap.beam=l;
                if(!drain){
                    var wheel=l.wheel.GetComponent<Renderer>();wheel.sharedMaterial=palette["Orange"];Record(wheel);
                }
                if(drain)Box("Handle",Vector3.zero,new(.27f,.075f,.22f),"Orange",t.transform);
            }
            for(int s=-1;s<=1;s+=2){
                Box("Rail",new(-2.14f,.025f,4+s*.63f),new(4.92f,.05f,.099f),"Steel",room);
                Box("Buffer",new(-2.14f+2.42f*s,.092f,4),new(.13f,.18f,1.45f),"Amber",room,true);
            }
            Box("Post",new(.98f,.56f,3.45f),new(.46f,1.1f,.42f),"Dark",room,true);
            var move=Box("Traverse",new(.98f,1.18f,3.45f),new(.64f,.35f,.47f),"Amber",room,true);
            var sw=move.AddComponent<OpticTap>();sw.rail=true;sw.beam=l;
            Label(room,"<  >",new(.98f,1.18f,3.2f),.16f,Color.black);
            l.meter=Label(room,"0.25 м",new(.98f,.86f,3.23f),.102f,Color.cyan);
            Glow(new(-1.5f,2.57f,4),"CyanGlow",5,5);
        }
        void OpticalRoom(LaserBeam l){
            Box("Cabinet back",new(2.8f,1.34f,-1.34f),new(2.65f,2.75f,.19f),"Naval",room,true);
            foreach(int s in new[]{-1,1}){
                Box("Cabinet",new(2.8f+1.23f*s,1.35f,-2.15f),new(.22f,2.72f,1.58f),"Steel",room,true);
                Box("Frame",new(2.8f+s*1.1f,1.25f,-3),new(.052f,2.49f,.05f),"Lamp",room);
            }
            for(int j=0;j<3;j++)Box("Cable",new(1.21f+j*.14f,2.58f,-1.68f),new(.1f,5.15f,.12f),"Steel",room);
            Box("Crown",new(2.8f,2.73f,-2.14f),new(2.81f,.24f,1.76f),"Dark",room,true);
            l.locker=Box("Glass door",new(2.8f,1.31f,-2.92f),new(2.24f,2.61f,.07f),"Glass",room,true).transform;
            l.lockLight=Box("Pilot",new(2.8f,2.71f,-3.045f),new(1.4f,.067f,.052f),"Red",room).GetComponent<Renderer>();
            Glow(new(2.8f,1.95f,-2.25f),"Lamp",5,3);
            for(int i=0;i<16;i++)Box("Bus",new(-2.76f+.34f*i,.012f,-1.57f),new(.295f,.022f,.046f),"Steel",room);
            Box("Partition",new(-.31f,1.83f,-5.11f),new(.13f,3.67f,4.02f),"Glass",room,true);
            foreach(int i in new[]{0,1,2})Box("Post",new(-.31f,1.89f,-7.12f+i*2),new(.18f,3.78f,.13f),"Steel",room,true);
            Box("Mullion",new(-.31f,3.74f,-5.11f),new(.26f,.21f,4.16f),"Naval",room);
            Label(room,"05",new(2.86f,5.01f,-1.54f),1.52f,Color.white);
            Box("Hood",new(2.86f,4.75f,-1.41f),new(3.76f,4.11f,.2f),"Naval",room);
            Label(room,"n = 1.33",new(2.86f,3.55f,-1.54f),.25f,Color.cyan);
            // Off-axis optical bench. The dry path through the first slit misses the second.
            for(int side=-1;side<=1;side+=2){
                Box("Collimator jaw",new(-3.01f+.497f*side,.82f,2.08f),new(.704f,.69f,.18f),"Naval",room,true);
                Box("First slit",new(-3.01f+.163f*side,.83f,1.978f),new(.031f,.53f,.028f),"CyanGlow",room);
                Box("Guide foot",new(-3.01f+.65f*side,.24f,2.08f),new(.15f,.48f,.27f),"Steel",room,true);
                Box("Guide rail",new(-3.16f+side*.76f,.017f,4.68f),new(.038f,.028f,5.26f),"Amber",room);
            }
            Box("Collimator crossbar",new(-3.01f,1.18f,2.08f),new(1.77f,.092f,.21f),"Steel",room,true);
            Box("Collimator base",new(-3.01f,.466f,2.08f),new(1.76f,.09f,.21f),"Steel",room,true);
            Glow(new(-3,2.48f,1.92f),"Lamp",3,4);
            Box("Port left",new(-4.72f,1.02f,7.4f),new(2.3f,2.05f,.29f),"Naval",room,true);
            Box("Port right",new(-2.02f,1.02f,7.4f),new(2.28f,2.05f,.29f),"Naval",room,true);
            Box("Port sill",new(-3.36f,.28f,7.4f),new(.43f,.56f,.29f),"Steel",room,true);
            Box("Port hood",new(-3.36f,1.56f,7.4f),new(.43f,.97f,.29f),"Steel",room,true);
            Box("Inspection glass",new(-3.36f,2.89f,7.4f),new(5,1.69f,.16f),"Glass",room,true);
            for(int s=-1;s<=1;s+=2){
                Box("Filter",new(-3.365f+s*.233f,.82f,7.247f),new(.036f,.51f,.033f),"Red",room);
                Box("Frame",new(-3.36f+2.52f*s,1.91f,7.4f),new(.16f,3.82f,.36f),"Steel",room,true);
            }
            Box("Fascia",new(-3.36f,3.78f,7.4f),new(5.2f,.19f,.33f),"Steel",room,true);
            l.port=Glow(new(-3.35f,1.43f,6.96f),"Red",1.15f,2);
            for(int i=0;i<5;i++){
                Box("Louvre",new(-4.8f,.53f+.15f*i,7.226f),new(1.38f,.077f,.074f),"Dark",room);
                Box("Louvre",new(-1.91f,.53f+.15f*i,7.226f),new(1.38f,.077f,.074f),"Dark",room);
            }
            for(int j=0;j<3;j++)Box("Coolant line",new(-7.42f,.53f+j*.29f,2.15f),new(.22f,.205f,10.8f),"Steel",room);
            Glow(new(-6,3.66f,1),"Lamp",7,6);
            Box("Bench",new(6,1.08f,6.99f),new(3.94f,2.15f,3.68f),"Naval",room,true);
            for(int j=0;j<4;j++)Box("Pump",new(4.02f,1.26f,5.69f+j*.84f),new(.17f,1.61f,.79f),"Steel",room);
            Glow(new(3,2,7.6f),"Lamp",6,5);
            Deck02("Gallery",6,2.4f,4.4f,3.85f,8.8f);
            Rail02(new(4.16f,2.4f,0),new(4.16f,2.4f,8.78f));
            Rail02(new(4.16f,2.4f,8.78f),new(7.78f,2.4f,8.78f));
            for(int i=0;i<15;i++)
                Box("Step",new(6.21f,.16f*i+.08f,-4.35f+.30f*i),new(2.34f,.16f,.301f),"Steel",room);
            var ramp=Obj("Gallery ramp",room,new(6.21f,1.2f,-2.25f));
            ramp.transform.Rotate(-28.07f,0,0);Collider(ramp,new(2.34f,.2f,5.1f),new(0,-.1f,0));
            foreach(int s in new[]{-1,1}){
                Box("Stringer",new(s*1.16f,.05f,0),new(.095f,.22f,5.1f),"Amber",ramp.transform,true);
                Box("Handrail",new(s*1.16f,1,0),new(.075f,.078f,5.1f),"Steel",ramp.transform);
                for(int j=-2;j<=2;j++)Box("Post",new(s*1.16f,.54f,j*1.21f),new(.07f,.92f,.069f),"Dark",ramp.transform);
            }
            Box("Booth",new(6.09f,3.99f,5.86f),new(3.62f,3.2f,.12f),"Glass",room,true);
            Box("Sill",new(6.09f,2.89f,5.86f),new(3.68f,1,.21f),"Naval",room,true);
            Box("Ceiling",new(6.02f,5.64f,7.4f),new(3.88f,.28f,3.51f),"Dark",room);
            foreach(float x in new[]{4.31f,6.05f,7.8f})Box("Frame",new(x,4,5.86f),new(.1f,3.3f,.21f),"Steel",room);
            Box("Writing ledge",new(6.05f,3.345f,5.535f),new(3.43f,.112f,.48f),"WallPanel",room,true);
            Box("Desk",new(6,3.17f,6.5f),new(3.26f,.12f,.87f),"WallPanel",room);
            foreach(float x in new[]{5.17f,6.85f}){
                Box("Pedestal",new(x,2.81f,6.5f),new(.44f,.77f,.64f),"Steel",room);
                Box("Seat",new(x,2.95f,7.51f),new(.67f,.18f,.69f),"Dark",room);
                Box("Back",new(x,3.33f,7.79f),new(.68f,.93f,.16f),"Steel",room);
                Box("Foot",new(x,2.63f,7.51f),new(.22f,.51f,.22f),"Steel",room);
                Box("Scope",new(x,3.46f,6.47f),new(.76f,.45f,.48f),"Naval",room);
            }
            Glow(new(6,4.91f,7.4f),"Lamp",7,4);Glow(new(5.9f,4.8f,3.4f),"Lamp",7,5);
            Glow(new(-4.7f,2.6f,-6.8f),"Lamp",8,7);
            Glow(new(3.5f,4,-6.3f),"Lamp",12,8);
            Glow(new(1,5.6f,-4),"Lamp",8,7);
            for(int i=0;i<4;i++)Fx("Dust",room,new(-3,1.72f,-7+4*i));
            Prop("Papers",new(5.3f,2.42f,3.92f));Prop("Papers",new(-5.18f,.02f,-4.8f));
            Print(room,"Drip",new(-2.1f,.014f,4),new(4.42f,2.9f),new(90,8,0),Ink("Slide"));
        }
    }
}
