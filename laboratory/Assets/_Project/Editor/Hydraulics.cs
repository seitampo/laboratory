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
        GameObject Drum(string n,Transform parent,Vector3 p,float radius,float length,string key,bool front=false)
        {
            var g=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Object.DestroyImmediate(g.GetComponent<Collider>());
            g.name=n;g.transform.SetParent(parent,false);g.transform.localPosition=p;
            g.transform.localScale=new(radius*2,length*.5f,radius*2);
            if(front)g.transform.localRotation=Quaternion.Euler(90,0,0);
            g.GetComponent<Renderer>().sharedMaterial=palette[key];return g;
        }

        Transform Handwheel(GameObject station,GameObject model)
        {
            var old=Find(model,"ValveWheel").GetComponent<Renderer>();
            old.enabled=false;Record(old);
            var frame=station.transform;
            var wheel=Obj("Flow regulator",frame,new(0,1.74f,.255f)).transform;
            Drum("Telescoping sleeve",frame,new(0,1.29f,0),.083f,.21f,"Steel");
            Drum("Spindle",frame,new(0,1.74f,.154f),.046f,.22f,"Steel",true);
            Drum("Boss",wheel,Vector3.zero,.073f,.1f,"Dark",true);
            Drum("Hex",wheel,new(0,0,.065f),.036f,.045f,"WallPanel",true);
            for(int i=0;i<24;i++){
                var q=Quaternion.Euler(0,0,15*i);
                Box("Enamel rim",q*Vector3.up*.225f,new(.062f,.039f,.052f),"Orange",wheel).transform.localRotation=q;
                if(i%8==0)Box("Spoke",q*Vector3.up*.133f,new(.032f,.18f,.029f),"Steel",wheel).transform.localRotation=q;}
            Drum("Grip",wheel,new(0,.222f,.074f),.028f,.145f,"Ink",true);
            Drum("Cap",wheel,new(0,.222f,.15f),.029f,.016f,"WallPanel",true);
            Box("Gauge column",new(.97f,.8f,-.785f),new(.11f,1.6f,.12f),"Steel",frame);
            Box("Base",new(.97f,.07f,-.785f),new(.36f,.14f,.32f),"Dark",frame);
            Box("Instrument casing",new(.97f,1.61f,-.84f),new(1.39f,.37f,.18f),"Steel",frame);
            Box("Power",new(.97f,1.78f,-.74f),new(1.15f,.019f,.04f),"CyanGlow",frame);
            return wheel;
        }

        void DeepShaft()
        {
            var voidMat=Mat("Well","02060C");
            voidMat.shader=Shader.Find("Universal Render Pipeline/Unlit");voidMat.SetColor("_BaseColor",new Color(.001f,.002f,.003f));
            Mat("DeepSteel","0E1D26",.65f);Mat("ServiceRed","FF371E",0,1.1f);
            var well=Obj("Transfer well",room,new(0,0,2)).transform;
            for(int i=0;i<4;i++){
                var side=Obj("Liner",well,Vector3.zero).transform;
                side.Rotate(0,i*90,0);
                Box("Throat",new(0,-.78f,1.12f),new(2.15f,1.56f,.24f),"Dark",side,true);
                Box("Lip",new(0,-.15f,.99f),new(1.83f,.05f,.025f),"Orange",side);
                Box("Shear wall",new(0,-22,3.24f),new(6.7f,44,.45f),"Well",side,true);
                for(int k=0;k<2;k++)Drum("Riser",side,new(k==0?-1.82f:1.82f,-20,2.69f),k==0?.23f:.12f,40,"DeepSteel");
                for(int h=2;h<=29;h+=3){
                    Box("Ring",new(0,-h,2.64f),new(5.64f,.21f,.37f),h<8?"Steel":"DeepSteel",side);
                    Box("Rail",new(0,-h-.27f,2.63f),new(5.64f,.09f,.32f),"DeepSteel",side);
                    Box("Beacon",new(.78f,-h,2.43f),new(.62f,.06f,.035f),h<6?"CyanGlow":"ServiceRed",side);
                    Box("Diagonal",new(0,-h-1.5f,2.76f),new(.14f,4.14f,.17f),h<8?"Dark":"DeepSteel",side).transform.Rotate(0,0,45);
                }
            }
            Glow(new(0,-2.5f,2),"CyanGlow",3,4);Glow(new(0,-8,2),"ServiceRed",5,5);
            // Black light trap has no collider. The transition happens in free fall.
            Box("Light trap",new(0,-38,0),new(8,.08f,8),"Well",well);
        }
        void ProcessHall()
        {
            Mat("Naval","163547",.37f);Mat("Amber","D67A2C",.28f);
            var hall=Obj("01 / Headworks",room,Vector3.zero).transform;
            GameObject B(string n,Vector3 p,Vector3 s,string m,bool solid=false)=>Box(n,p,s,m,hall,solid);
            B("North fascia",new(0,6.27f,6.81f),new(9.9f,2.42f,.2f),"Naval");
            B("Service raceway",new(0,5.1f,6.66f),new(9.9f,.17f,.24f),"Steel");
            B("Wash",new(0,5.22f,6.62f),new(9.7f,.036f,.028f),"Lamp");
            Label(hall,"01",new(-3.34f,6.32f,6.64f),1.35f,Color.white);
            Label(hall,"ГИДРАВЛИКА",new(.72f,6.64f,6.65f),.34f,Color.white);
            Label(hall,"E = m · g · h",new(.72f,5.97f,6.65f),.29f,Color.cyan);
            for(int x=0;x<7;x++)B("Exhaust",new(3.15f+x*.199f,6.33f,6.64f),new(.102f,1.3f,.1f),"Ink");
            B("Calibration bay",new(0,4.24f,6.77f),new(3.1f,2.48f,.16f),"Steel");
            for(int i=-1;i<=1;i+=2){
                B("Socket",new(i*.96f,4.25f,6.59f),new(.26f,2.54f,.27f),"Dark");
                B("Water feed",new(i*.96f,4.25f,6.44f),new(.046f,2.14f,.032f),"CyanGlow");
                B("Rail",new(1.5f*i,2.76f,3.04f),new(2.98f,.27f,.18f),"Naval");
                B("Safety edge",new(1.5f*i,2.89f,2.93f),new(2.9f,.055f,.06f),"Amber");
            }
            B("Load rating",new(0,2.49f,2.88f),new(1.96f,.57f,.09f),"Ink");
            Label(hall,"≥ 18 кДж",new(0,2.5f,2.823f),.24f,new(1,.69f,.26f));
            for(int i=0;i<9;i++)B("Grate",new(-.82f+.205f*i,1.1f,6.55f),new(.07f,2.19f,.18f),"Dark");
            B("Shaft bulkhead",new(0,1.25f,6.76f),new(5.96f,2.5f,.14f),"Naval");
            for(int i=0;i<3;i++)B("Cable tray",new(-3.56f+i*.22f,7.62f,0),new(.14f,.16f,13.5f),i==1?"Amber":"Steel");
            foreach(int z in new[]{-5,0,5}){
                B("Rafter",new(0,8.08f,z),new(9.88f,.45f,.26f),"Steel");
                B("Flange",new(0,7.86f,z),new(9.88f,.07f,.4f),"Dark");}
            // Glass-sided reservoir gallery. Sight lines to the dock and staircase remain clear.
            B("Pump housing",new(4.78f,1.99f,-2.44f),new(.22f,3.98f,5.8f),"Dark",true);
            B("Service hatch",new(3.78f,1.74f,-5.37f),new(1.76f,2.93f,.08f),"Naval");
            B("Access lamp",new(3.78f,3.33f,-5.43f),new(1.28f,.06f,.05f),"Lamp");
            B("Reservoir glass",new(2.53f,1.99f,-2.42f),new(.04f,2.76f,5.68f),"Glass");
            Collider(hall.gameObject,new(2.38f,4,5.78f),new(3.74f,2,-2.46f));
            foreach(float y in new[]{.33f,3.76f})B("Duct",new(3.7f,y,-2.44f),new(2.47f,.68f,5.8f),"Naval");
            foreach(float z in new[]{-5.32f,-3.41f,-1.5f,.41f})B("Mullion",new(2.5f,2,z),new(.14f,3.94f,.13f),"Steel");
            foreach(float z in new[]{-4.36f,-2.46f,-.56f}){
                Drum("Reservoir",hall,new(3.72f,2,z),.64f,3.35f,"Steel");
                foreach(float h in new[]{.94f,2.97f})Drum("Collar",hall,new(3.72f,h,z),.67f,.18f,"Dark");
                B("Level",new(3.05f,2,z),new(.054f,1.71f,.16f),"CyanGlow");
                for(int j=0;j<6;j++)B("Gauge",new(3.035f,1.36f+j*.24f,z+.19f),new(.04f,.025f,.16f),"WallPanel");}
            B("Gallery end",new(3.76f,2,.44f),new(2.47f,3.95f,.12f),"Dark");
            B("Mezzanine",new(3.71f,4.03f,-2.42f),new(2.51f,.15f,6.1f),"Steel",true);
            for(int i=0;i<3;i++)Kit("Railing_2m",new(2.54f,4.1f,-4.41f+i*2),90);
            B("Observation arm",new(3.74f,6.13f,.78f),new(2.37f,.47f,1.19f),"Naval");
            Glow(new(2.08f,2,-2.3f),"CyanGlow",1.65f,4);
            B("Left column",new(-4.74f,4.25f,-1.38f),new(.48f,8.5f,.55f),"Dark",true);
            B("Depth rule",new(-4.43f,1.55f,-1.38f),new(.14f,3.1f,.61f),"Naval");
            for(int i=0;i<16;i++)B("Rule",new(-4.33f,.08f+.19f*i,-1.38f),new(.03f,.03f,i%5==0?.48f:.2f),"WallPanel");
            Label(hall,"3 м",new(-4.39f,3.44f,-1.38f),.26f,Color.white,-90);
            for(int i=0;i<8;i++)B("Caution",new(1.18f,.017f,1.14f+i*.24f),new(.23f,.026f,.086f),"Amber").transform.Rotate(0,30,0);
            for(int i=0;i<4;i++)B("Path",new(-2.96f,.018f,-5.5f+i*1.1f),new(.062f,.023f,.86f),"CyanGlow");
            Glow(new(-2,1.86f,-2.84f),"Lamp",1.6f,3);
            Glow(new(.1f,4.97f,4.07f),"Lamp",1.25f,3);
        }
    }
}
