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
        [MenuItem("Lab/Build Chamber05")] public static void Build05()=>new Chamber01Builder().Room05();
        void Room05()
        {
            Begin(5,"СВЕТ","n1 sin α = n2 sin β","Поставьте зеркала на метки. Преломление меняется, когда вода закрывает луч.",8,12,9,new(0,.1f,-10));
            foreach(var light in room.GetComponentsInChildren<Light>()){light.intensity*=.28f;Record(light);}
            RenderSettings.ambientLight=new(.2f,.25f,.35f);
            var l=room.gameObject.AddComponent<LaserBeam>();l.player=player;l.hud=Status();l.door=door;l.gate=gate;
            l.lines=new LineRenderer[4];
            Mat("BlueRay","2472FF",0,5);
            for(int i=0;i<4;i++){
                var line=Obj("Spectrum "+i,room,Vector3.zero).AddComponent<LineRenderer>();l.lines[i]=line;
                line.positionCount=0;line.widthMultiplier=.057f;
                var ray=Mat("Spectrum"+i,new[]{"FFFFFF","FF1423","19FF42","235EFF"}[i]);
                ray.shader=Shader.Find("Universal Render Pipeline/Unlit");
                ray.SetColor("_BaseColor",new[]{Color.white,Color.red,Color.green,Color.blue}[i]*4);
                line.sharedMaterial=ray;}
            var emitter=ModelAt("Chamber05/LaserEmitter",new(-7.88f,.83f,-6),90);
            l.source=Obj("Light",room,new(-7.3f,.83f,-6)).transform;l.source.Rotate(0,90,0);
            for(int i=0;i<3;i++){
                var at=new Vector3(i==2?1:-3,.01f,i==0?-6:-2);
                var g=ModelAt("Chamber05/Mirror",at+Vector3.right*(i==1?.75f:0));
                var body=g.AddComponent<Rigidbody>();body.constraints=RigidbodyConstraints.FreezeRotation;body.mass=6;
                g.AddComponent<Grabbable>();Collider(g,new(.6f,.13f,.6f),Vector3.up*.065f);
                var m=g.AddComponent<OpticMirror>();m.hand=player.hand;m.mark=at;
                m.pivot=Find(g,"Mirror_Pivot");m.pivot.localRotation=Quaternion.Euler(0,i==1?-75:-15,0)*Quaternion.Euler(-90,0,0);
                m.pivot.localPosition=Vector3.zero;Record(m.pivot);
                var plane=Obj("Reflect",m.pivot,new(0,0,.83f));plane.layer=3;Collider(plane,new(.76f,.012f,.94f));
                var glass=Find(g,"Mirror_Glass").GetComponent<Renderer>();glass.sharedMaterial=palette["Lamp"];Record(glass);
                for(int j=0;j<4;j++){var rot=Quaternion.Euler(0,90*j,0);
                    Box("Dock",at+rot*Vector3.forward*.52f,new(.98f,.016f,.045f),"Gold",room).transform.rotation=rot;}
            }
            var prism=ModelAt("Chamber05/Prism",new(1,.52f,1));
            var crystal=Find(prism,"PrismGlass").GetComponent<Renderer>();crystal.sharedMaterial=palette["Glass"];Record(crystal);
            Box("Stand",new(1,.26f,1),new(.92f,.52f,.8f),"Dark",room,true);
            l.prism=Trigger("Dispersion",new(1,.83f,1),new(.8f,.5f,.5f)).GetComponent<BoxCollider>();
            var tank=ModelAt("Chamber05/WaterTank",new(2.625f,0,4.13f),-25);
            l.liquid=Find(tank,"Water_Level");l.wheel=Find(tank,"Tap_Wheel");
            var waterMat=Mat("Fluid","1CBFEA68");waterMat.CopyPropertiesFromMaterial(palette["Glass"]);waterMat.color=new(.1f,.68f,.94f,.36f);l.liquid.GetComponent<Renderer>().sharedMaterial=waterMat;Record(l.liquid.GetComponent<Renderer>());
            var fluid=Obj("Water",tank.transform,Vector3.zero);fluid.layer=4;
            l.water=Collider(fluid,new(1.86f,.5f,.86f),new(0,.44f,0),true);
            Collider(tank,new(2,.18f,1),new(0,.09f,0));
            foreach(bool drain in new[]{false,true}){
                var t=Obj("Valve",tank.transform,drain?new(-1.1f,.26f,0):new(-.75f,1.73f,-.2f));
                Collider(t,new(.49f,.36f,.56f));
                var tap=t.AddComponent<OpticTap>();tap.drain=drain;tap.beam=l;
                Box("Grip",Vector3.zero,new(.23f,.05f,.2f),"Orange",t.transform);}
            var rec=ModelAt("Chamber05/LaserReceiver",new(5.14f,.03f,9.07f),210);
            l.receiver=Collider(rec,new(.48f,.48f,.21f),Vector3.up*.8f,true);
            l.lamps=Find(rec,"IndicatorLights").GetComponent<Renderer>();l.lamps.sharedMaterial=palette["Red"];Record(l.lamps);l.lit=palette["Green"];
            Glow(new(5,1,9),"Red",2);Glow(new(2.5f,1.7f,4),"CyanGlow",2);Fx("Dust",room,new(1,1,1));
            End();
        }
    }
}
