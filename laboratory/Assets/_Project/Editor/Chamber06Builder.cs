using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;
using System.Collections.Generic;
using System.Linq;

namespace Lab.Editor
{
    public sealed partial class Chamber01Builder
    {
        [MenuItem("Lab/Build Chamber06")] public static void Build06()=>new Chamber01Builder().Room06();
        readonly List<Collider> steel06=new(),glass06=new();
        readonly List<Renderer> emergency06=new();
        GameObject Beam06(Vector3 a,Vector3 b,float width,float height,string mat="Steel"){
            var g=Box("Gantry",.5f*(a+b),new(width,height,(b-a).magnitude),mat,room,true);
            g.transform.rotation=Quaternion.LookRotation(b-a);
            steel06.Add(g.GetComponent<Collider>());
            return g;
        }
        void Rail06(Vector3 a,Vector3 b){
            var axis=b-a;
            int n=Mathf.CeilToInt(axis.magnitude/1.86f);
            for(int j=0;j<=n;j++){
                var post=Box("Rail post",a+axis*j/n+Vector3.up*.54f,new(.092f,1.08f,.092f),"Steel",room,true);
                steel06.Add(post.GetComponent<Collider>());
            }
            Beam06(a+Vector3.up*1.07f,b+Vector3.up*1.07f,.096f,.084f,"Amber");
            Beam06(a+Vector3.up*.49f,b+Vector3.up*.49f,.069f,.069f);
            Beam06(a+Vector3.up*.088f,b+Vector3.up*.088f,.075f,.15f);
        }
        void Stairs06(float x,float z,float y,float endZ,float endY,float w){
            Vector3 a=new(x,y,z),b=new(x,endY,endZ);
            var delta=b-a;var ramp=Obj("Stair flight",room,(a+b)/2);
            ramp.transform.rotation=Quaternion.LookRotation(delta);
            Collider(ramp,new(w,.2f,delta.magnitude),new(0,-.1f,0));
            int n=Mathf.RoundToInt(Mathf.Abs(delta.y)/.16f);
            for(int j=0;j<n;j++){
                Vector3 c=a+delta*((j+.5f)/n);
                Box("Tread",c-Vector3.up*.063f,new(w,.125f,delta.z/n),"Steel",room);
                Box("Nosing",c+new Vector3(0,.004f,-Mathf.Sign(delta.y)*(.5f*delta.z/n-.03f)),
                    new(w-.17f,.014f,.042f),j%4==0?"Amber":"Floor",room);
            }
            for(int s=-1;s<=1;s+=2){
                Vector3 side=new(s*(w*.5f-.06f),0,0);
                Rail06(a+side,b+side);
                Beam06(a+side-Vector3.up*.23f,b+side-Vector3.up*.23f,.21f,.46f,"Naval");
            }
            Glow((a+b)*.5f+Vector3.up*2.43f,"Lamp",7,5);
        }
        void Beacon06(Vector3 at){
            emergency06.Add(Box("Emergency diode",at,new(.085f,.036f,.086f),"EchoPilot",room).GetComponent<Renderer>());
        }
        void Room06(){
            var eye=Hall(6,10,18,new(0,.06f,-15.9f),"ЭХО","Удерживайте ЛКМ и ведите лучом вдоль перил.");
            eye.transform.position=new(0,5.1f,-3.9f);eye.head.localScale*=1.38f;Record(eye.transform,eye.head);
            foreach(var post in room.Cast<Transform>().Where(t=>t.name=="Drop rail"))
                post.position=new(2.16f*Mathf.Sign(post.position.x-3.65f),9.35f,-3.9f);
            var signal=Mat("EchoPilot","FF321C");
            signal.shader=Shader.Find("Universal Render Pipeline/Unlit");
            signal.SetColor("_BaseColor",new Color(3.25f,.048f,.012f));
            Deck02("Access",0,0,-14,20,8);
            Deck02("Control deck",0,0,10.625f,20,6.75f);
            Deck02("Sheared end",0,0,-8.46f,3.54f,3.08f);
            Deck02("Far end",0,0,5.15f,3.54f,4.2f);
            for(int s=-1;s<=1;s+=2){
                Rail06(new(1.73f*s,0,-9.94f),new(1.73f*s,0,-7.16f));
                Rail06(new(1.73f*s,0,3.19f),new(1.73f*s,0,7.16f));
                Rail06(new(1.8f*s,0,-10.08f),new(5.68f*s,0,-10.08f));
                Rail06(new(8.34f*s,0,-10.08f),new(9.64f*s,0,-10.08f));
                Beam06(new(1.46f*s,-.35f,-6.94f),new(1.45f*s,-1.43f,-5.92f+s*.29f),.31f,.36f);
                Beam06(new(1.47f*s,-.36f,3.09f),new(1.35f*s,-.89f,2.34f+s*.19f),.28f,.32f);
                Beacon06(new(s*1.73f,1.14f,-7.16f));
                Beacon06(new(s*7,0.07f,-10.02f));
                Box("Door return",new(s*5.9f,1.72f,-17.61f),new(8.18f,3.46f,.59f),"Naval",room,true);
            }
            Installed("Door",new(0,0,-17.55f));
            Box("Intake",new(0,3.69f,-17.59f),new(20,.68f,.67f),"Steel",room,true);
            Rail06(new(-9.68f,0,7.36f),new(-1.78f,0,7.36f));
            Rail06(new(1.78f,0,7.36f),new(4.57f,0,7.36f));
            Rail06(new(7.24f,0,7.36f),new(9.68f,0,7.36f));
            // West: enclosed inspection gallery. East: broken maintenance landing.
            Stairs06(-7,-10,0,-4,-3.2f,2.6f);
            Deck02("Pump gallery",-7.47f,-3.2f,-.5f,4.94f,7);
            Deck02("Crossing",.22f,-3.2f,0,10.44f,2.5f);
            Rail06(new(-5,-3.2f,1.17f),new(4.5f,-3.2f,1.17f));
            Rail06(new(-5,-3.2f,-1.17f),new(5.48f,-3.2f,-1.17f));
            Stairs06(7,-10,0,-7,-1.6f,2.6f);
            Deck02("Hoist foot",7,-1.6f,-6.45f,2.6f,1.1f);
            Deck02("Lower landing",7,-3.2f,-1.5f,3.12f,5.5f);
            Rail06(new(8.46f,-3.2f,-4.15f),new(8.46f,-3.2f,1.16f));
            Rail06(new(5.52f,-3.2f,-4.15f),new(5.52f,-3.2f,-1.27f));
            Rail06(new(7.24f,-3.2f,1.17f),new(8.44f,-3.2f,1.17f));
            Beacon06(new(8.46f,-2.05f,-4.15f));
            Stairs06(5.9f,1.25f,-3.2f,7.25f,0,2.6f);
            Check(new(-7,-3.16f,-2.58f));Check(new(6.44f,-3.16f,-.06f));Check(new(5.93f,.04f,8.5f));
            Trigger("Bottom return",new(0,-7.3f,-1),new(20,2.5f,20)).AddComponent<KillZone>();
            Shaft06();Stations06();
            var lever=Box("Main disconnect",new(-3.62f,1.27f,10.76f),new(.9f,1.25f,.52f),"Steel",room,true);
            var l=lever.AddComponent<Lidar>();l.player=player;l.gate=gate;l.door=door;l.observer=eye;
            Box("Switch slot",new(-3.62f,1.18f,10.488f),new(.178f,.637f,.022f),"Ink",room);
            foreach(int side in new[]{-1,1}){
                Box("Slot lip",new(-3.62f+side*.104f,1.18f,10.48f),new(.026f,.66f,.031f),"Dark",room);
                foreach(int end in new[]{-1,1})
                    Box("Anchor",new(-3.62f+side*.39f,1.27f+end*.56f,10.484f),new(.055f,.055f,.034f),"Dark",room).transform.Rotate(0,0,45);
            }
            Glow(new(-4.43f,1.65f,10.13f),"Lamp",.77f,1.55f);
            l.handle=Obj("Handle",room,new(-3.62f,1.18f,10.48f)).transform;
            Box("Lever",new(0,0,-.15f),new(.13f,.13f,.34f),"Dark",l.handle);
            Box("Grip",new(0,0,-.37f),new(.51f,.135f,.145f),"Orange",l.handle);
            l.handle.localRotation=Quaternion.Euler(-38,0,0);
            l.indicator=Box("Breaker lamp",new(-3.62f,1.68f,10.48f),new(.53f,.094f,.055f),"EchoPilot",room);
            emergency06.Add(l.indicator.GetComponent<Renderer>());
            Box("Power",new(-3.62f,1.68f,10.492f),new(.51f,.079f,.043f),"Green",room);
            Label(room,"ПИТАНИЕ",new(-3.62f,2.12f,11.04f),.21f,Color.white);
            l.nosings=room.Cast<Transform>().Where(t=>t.name=="Nosing").ToArray();
            l.steel=steel06.ToArray();l.glass=glass06.ToArray();l.beacons=emergency06.ToArray();
            l.hud=UI(Plate(player.hand.hud.transform,"Rangefinder",.925f,286,42),"Scan",new(270,39),.5f,mono,18);
            l.black=Mat("EchoBlack","000000");l.black.shader=Shader.Find("Universal Render Pipeline/Unlit");
            var echo=Mat("EchoReturn","FFFFFF");echo.shader=Shader.Find("Laboratory/Echo");
            l.dots=Obj("Fan",room,Vector3.zero).AddComponent<EchoCloud>();l.dots.echo=echo;
            var iris=Mat("Watching","FFFFFF");
            iris.shader=Shader.Find("Universal Render Pipeline/Unlit");
            iris.SetColor("_BaseColor",new Color(.04f,2.36f,3.65f));
            l.eyeLight=iris;
            var rim=Mat("OpticEdge","FFFFFF");
            rim.shader=Shader.Find("Universal Render Pipeline/Unlit");
            rim.SetColor("_BaseColor",new Color(.018f,.16f,.26f));
            l.edgeLight=rim;
            var scratch=Mat("Afterimage1","FFFFFF");
            scratch.shader=Shader.Find("Laboratory/EchoEtching");
            scratch.renderQueue=3050;
            scratch.SetTexture("_Cuts",AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"Art/Traces/Cuts3.png"));
            scratch.SetTextureScale("_Cuts",new(.497f,.497f));
            scratch.SetTextureOffset("_Cuts",new(.001f,.501f));
            l.handInk=scratch;
            End();
        }
        void Shaft06(){
            Box("Abyss",new(0,-22.3f,-1.37f),new(20,.35f,17.32f),"Ink",room,true);
            for(int s=-1;s<=1;s+=2){
                float z=s<0?-10.24f:7.49f;
                Box("Concrete",new(0,-11.22f,z),new(20,21.55f,.47f),"Naval",room,true);
                Box("Flank",new(9.88f*s,-11,-1.37f),new(.22f,22,17.32f),"Dark",room,true);
                for(int j=0;j<5;j++){
                    float y=-5.7f-3.61f*j;
                    Beam06(new(-9.66f,y,z-s*.43f),new(9.66f,y,z-s*.43f),.51f,.48f);
                    Beam06(new(9.43f*s,y,-9.6f),new(9.43f*s,y,6.86f),.49f,.46f);
                    Box("Depth gauge",new(0,y,z-s*.701f),new(6,.063f,.045f),"CyanGlow",room);
                    for(int k=0;k<3;k++)
                        Box("Power bus",new(s*(8.49f+k*.31f),y-.8f,-1.37f),new(.27f,.36f,17.28f),"Steel",room,true);
                }
                for(int i=0;i<5;i++){
                    float x=-7.74f+i*3.88f;
                    Box("Vertical",new(x,-11.36f,z-s*.32f),new(.54f,20,.52f),"Steel",room,true);
                }
                for(int k=0;k<3;k++){
                    float x=s*(3.12f+k*.48f);
                    Box("Feeder",new(x,-3.27f,-9.73f),new(.37f,5.72f,.38f),k==1?"Amber":"Steel",room,true);
                }
                Box("Bridge girder",new(.22f,-3.76f,s*1.04f),new(10.45f,.39f,.33f),"Steel",room,true);
                for(int j=0;j<3;j++){
                    float x=-4.36f+4.44f*j;
                    Box("Suspension",new(x,5.05f,1.33f*s),new(.099f,17.48f,.1f),"Dark",room,true);
                    Box("Collar",new(x,-2.58f,1.33f*s),new(.21f,.72f,.24f),"Steel",room,true);
                }
                Beam06(new(-7.18f,9.17f,s*1.33f),new(7.18f,9.17f,s*1.33f),.54f,.61f,"Naval");
            }
            for(int j=0;j<3;j++)Box("Overhead duct",new(-2.9f+j*.48f,7.65f,-1.38f),new(.41f,.4f,17.25f),"Steel",room,true);
            for(int i=0;i<4;i++){
                float x=-.99f+i*.55f;
                var hinge=Obj("Snapped link",room,new(x,-.31f,-7.12f));
                hinge.transform.Rotate(26+i*11,0,0);
                Box("Plate",new(0,0,.58f),new(.43f,.14f,1.19f),"Steel",hinge.transform,true);
            }
            Glow(new(-2,-4.4f,-5.65f),"CyanGlow",16,11);
            Glow(new(1,-4.5f,4),"Lamp",14,8);
            Fx("Dust",room,new(-2,-2.6f,0));
        }
        void Stations06(){
            Box("Pump enclosure",new(-7.43f,-1.6f,2.78f),new(4.91f,3.3f,.37f),"Naval",room,true);
            Box("Pump roof",new(-7.48f,.23f,-.47f),new(4.98f,.39f,6.97f),"Steel",room,true);
            foreach(int s in new[]{-1,1}){
                var pane=Box("Inspection pane",new(-5.13f,-1.46f,s*2.28f),new(.087f,2.92f,1.95f),"Glass",room,true);
                glass06.Add(pane.GetComponent<Collider>());
                Box("Sill",new(-5.13f,-2.94f,s*2.28f),new(.19f,.57f,1.96f),"Steel",room,true);
                Box("Frame",new(-5.13f,-1.61f,s*1.29f),new(.22f,3.22f,.12f),"Steel",room,true);
            }
            for(int j=0;j<4;j++){
                float z=-3.13f+j*1.39f;
                Box("Rack",new(-9.06f,-1.84f,z),new(1.23f,2.72f,1.32f),"Steel",room,true);
                for(int u=0;u<7;u++)
                    Box("Vent",new(-8.42f,-2.6f+u*.232f,z),new(.067f,.13f,1.1f),"Ink",room);
                Box("Fuse",new(-8.41f,-.73f,z),new(.087f,.055f,.39f),"Orange",room);
            }
            Glow(new(-6.8f,-.42f,-1),"Lamp",9,5);
            Box("Task light",new(-7.1f,-.08f,-1.1f),new(.17f,.115f,3.3f),"Lamp",room);
            Box("Exchange housing",new(-7.84f,1.89f,9.93f),new(2.72f,3.79f,2.22f),"Naval",room,true);
            Box("Access flap",new(-6.42f,1.55f,9.89f),new(.12f,2.46f,1.96f),"Steel",room,true);
            for(int j=0;j<9;j++)Box("Louvre",new(-7.84f,.6f+j*.31f,8.79f),new(2.21f,.146f,.12f),"Dark",room);
            Box("Cabinet",new(-3.62f,.97f,10.87f),new(1.13f,1.96f,.34f),"Naval",room,true);
            for(int j=0;j<3;j++){
                Box("Harness",new(-4.78f-j*.18f,1.78f,10.94f),new(.15f,3.54f,.15f),"Steel",room);
                Box("Cable",new(-4.18f,3.52f-.17f*j,10.94f),new(1.69f,.15f,.15f),"Steel",room);
            }
            Box("Destination",new(0,6.42f,11.45f),new(10.68f,4.85f,.49f),"Naval",room,true);
            Label(room,"06",new(0,6.71f,11.16f),2.41f,Color.white);
            Label(room,"d = c·t / 2",new(0,4.87f,11.16f),.38f,new(.53f,.87f,1));
            Box("Slot",new(0,8.46f,11.14f),new(8.9f,.067f,.1f),"Lamp",room);
            Glow(new(-3.84f,2.9f,9.06f),"Lamp",14,6);
            Glow(new(0,6.9f,8.5f),"Lamp",27,8);
            Glow(new(1,3.8f,-14),"Lamp",24,10);
            Glow(new(6,3,-11),"Orange",6,5);
            for(int s=-1;s<=1;s+=2){
                Box("Stair head",new(4.92f*s,1.16f,-11.42f),new(1.39f,2.34f,1.08f),"Naval",room,true);
                Box("Band",new(4.92f*s,2.23f,-11.42f),new(1.44f,.079f,1.12f),"Lamp",room);
                for(int j=0;j<8;j++)
                    Box("Intake fin",new(4.92f*s,.57f+j*.17f,-11.984f),new(1.09f,.089f,.096f),"Steel",room);
                for(int i=0;i<3;i++)
                    Box("Worn stripe",new(2.92f*s,.012f,-12.4f+i*.29f),new(1.15f,.018f,.079f),"Amber",room).transform.Rotate(0,s*13,0);
            }
            Prop("Papers",new(-4.67f,.026f,-12.9f));
            Print(room,"Drag",new(-.18f,.012f,-9.23f),new(1.93f,2.91f),new(90,0,0),Ink("Slide"));
            Print(room,"Scuff",new(-3.73f,.014f,9.64f),new(2.05f,1.22f),new(90,6,0),Ink("Slide"));
        }
    }
}
