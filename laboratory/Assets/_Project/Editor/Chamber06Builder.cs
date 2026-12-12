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
        [MenuItem("Lab/Build Chamber06")] public static void Build06()=>new Chamber01Builder().Room06();
        void Room06()
        {
            Begin(6,"ЭХО","d = c·t / 2","Удерживайте ЛКМ. Направьте сканер чуть ниже горизонта.",8,10,6,new(0,.05f,-9),(x,z)=>!(x==-5&&z==-3||x==3&&z==1));
            void Partition(float x,float z,bool side=false){
                Kit("Wall_2x3_Plain",new(x,0,z),side?90:0);
                Kit("Wall_2x3_Plain",new(x,0,z),side?-90:180);
                Collider(room.gameObject,side?new(.2f,3,2):new(2,3,.2f),new(x,1.5f,z));
                Box("Trim",new(x,3,z),side?new(.32f,.14f,2):new(2,.14f,.32f),"Steel",room);}
            for(int x=-7;x<8;x+=2){
                if(x<5)Partition(x,-6);
                if(x> -5)Partition(x,-2);
                if(x<3)Partition(x,2);
                if(x> -3&&x!=1)Partition(x,6);}
            Partition(2,-5,true);Partition(-2,-3,true);Partition(0,1,true);Partition(6,3,true);Partition(-4,3,true);
            foreach(var pos in new[]{new Vector3(-5,-1.2f,-3),new Vector3(3,-1.2f,1)})
                Trigger("Drop",pos,new(2,.5f,2)).AddComponent<KillZone>();
            Check(new(5,0,-5));Check(new(-6,0,0));Check(new(4,0,3));
            var lever=Box("Switch",new(2.45f,1.28f,8.23f),new(.45f,.74f,.33f),"Steel",room,true);
            var l=lever.AddComponent<Lidar>();l.player=player;l.gate=gate;l.hud=Status();l.door=door;
            l.indicator=Box("Indicator",new(2.45f,1.49f,8),new(.19f,.065f,.08f),"Red",room);
            Box("Lever",new(2.45f,1.25f,7.91f),new(.12f,.14f,.44f),"Orange",room).transform.Rotate(30,0,0);
            l.black=Mat("Blackout","010205");l.black.shader=Shader.Find("Universal Render Pipeline/Unlit");l.black.SetColor("_BaseColor",new Color(.0002f,.0004f,.0008f));
            var ps=Obj("Cloud",room,Vector3.zero).AddComponent<ParticleSystem>();l.points=ps;
            ps.Stop();var main=ps.main;main.simulationSpace=ParticleSystemSimulationSpace.World;main.maxParticles=20000;main.startSpeed=0;main.startLifetime=7;
            main.cullingMode=ParticleSystemCullingMode.AlwaysSimulate;
            var emission=ps.emission;emission.enabled=false;var shape=ps.shape;shape.enabled=false;
            var fade=ps.colorOverLifetime;fade.enabled=true;
            Gradient gradient=new();gradient.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,.64f),new GradientColorKey(Color.black,1)},new[]{new GradientAlphaKey(1,0),new GradientAlphaKey(1,1)});fade.color=gradient;
            var cloud=Mat("Cloud","FFFFFF");cloud.shader=Shader.Find("Universal Render Pipeline/Particles/Unlit");
            ps.GetComponent<ParticleSystemRenderer>().sharedMaterial=cloud;
            var sign=Obj("Hidden",room,new(0,1.6f,-6.2f));l.secret=sign.transform;sign.layer=6;
            Collider(sign,new(4.6f,.74f,.04f));
            l.writing=Label(room,"НЕ ВЕРЬ ЕМУ   /////",new(0,1.6f,-6.26f),.33f,Color.red).gameObject;
            int[][] letters={new[]{17,17,17,31,17,17,17},new[]{31,16,16,30,16,16,31},null,
                new[]{30,17,17,30,17,17,30},new[]{31,16,16,30,16,16,31},new[]{30,17,17,30,16,16,16},new[]{16,16,16,30,17,17,30},null,
                new[]{31,16,16,30,16,16,31},new[]{17,27,21,21,17,17,17},new[]{17,17,17,15,1,1,30}};
            var dots=new System.Collections.Generic.List<Vector3>();
            for(int i=0;i<letters.Length;i++)if(letters[i]!=null)
                for(int y=0;y<7;y++)for(int x=0;x<5;x++)if((letters[i][y]&(16>>x))!=0)dots.Add(new((6*i+x-35)*.056f,(3-y)*.06f,-.05f));
            for(int i=0;i<5;i++)for(int y=0;y<7;y++)dots.Add(new(1.8f+i*.095f+(i==4?-.056f*y:0),(3-y)*.06f,-.05f));
            l.glyph=dots.ToArray();
            End();
        }
    }
}
