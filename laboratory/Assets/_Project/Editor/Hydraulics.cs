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
            // Keep the liner caps beneath the floor tiles, including the grates.
            var well=Obj("Transfer well",room,new(0,-.08f,2)).transform;
            for(int i=0;i<4;i++){
                var side=Obj("Liner",well,Vector3.zero).transform;
                side.Rotate(0,i*90,0);
                Box("Throat",new(0,-.78f,1.12f),new(2.15f,1.56f,.24f),"Dark",side,true);
                Box("Lip",new(0,-.15f,.99f),new(1.83f,.05f,.025f),"Orange",side);
                Box("Shear wall",new(0,-22.22f,3.24f),new(6.7f,44,.45f),"Well",side,true);
                for(int k=0;k<2;k++)Drum("Riser",side,new(k==0?-1.82f:1.82f,-20.22f,2.69f),k==0?.23f:.12f,40,"DeepSteel");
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
    }
}
