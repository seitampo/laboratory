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
        [MenuItem("Lab/Build Chamber03")] public static void Build03()=>new Chamber01Builder().Room03();
        void Room03()
        {
            Begin(3,"ТРЕНИЕ И УПРУГОСТЬ","F = μ·N","Разбегитесь с Shift и прыгните у оранжевой черты.",6,18,9,new(0,.1f,-17),(x,z)=>z<-4||z>=12);
            PhysicsMaterial Phys(string n,float f,float b=0){
                string path=Root+"Materials/"+n+".physicMaterial";
                var mat=AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(path);
                if(!mat){mat=new PhysicsMaterial(n);AssetDatabase.CreateAsset(mat,path);}
                mat.dynamicFriction=mat.staticFriction=f;mat.bounciness=b;
                mat.frictionCombine=n=="Ice"?PhysicsMaterialCombine.Minimum:PhysicsMaterialCombine.Maximum;
                mat.bounceCombine=PhysicsMaterialCombine.Maximum;EditorUtility.SetDirty(mat);return mat;}
            var ice=Phys("Ice",.02f);var metal=Phys("Metal",.4f);
            var gloss=Mat("IceBlue","64CAFF",.4f,.38f);gloss.SetFloat("_Smoothness",.96f);
            Mat("Cushion","328258",.05f,.32f);
            var detector=player.gameObject.AddComponent<SurfaceDetector>();detector.ice=ice;
            foreach(var tile in room.GetComponentsInChildren<BoxCollider>()){
                var v=tile.transform.position;
                if(!tile.name.Contains("Floor"))continue;
                tile.sharedMaterial=metal;
                if(Mathf.Abs(v.x)>2||v.z<-12||v.z>-4)continue;
                tile.sharedMaterial=ice;
                foreach(var r in tile.GetComponentsInChildren<Renderer>()){r.sharedMaterial=gloss;Record(r);}
            }
            for(int x=-5;x<6;x+=2)for(int z=-3;z<12;z+=2)Pad(new(x,-4,z));
            foreach(int s in new[]{-1,1}){
                for(int z=-3;z<12;z+=2)for(int y=-4;y<0;y+=2)Kit("Wall_2x3",new(s*6,y,z),90*s);
                Collider(room.gameObject,new(.25f,4,16),new(6*s,-2,4));
                Box("Runway",new(1.96f*s,.016f,-8),new(.07f,.035f,8),"CyanGlow",room);
                for(int z=-11;z<-4;z+=2)Piece("Railing_2m",new(2.05f*s,0,z),new(0,90,0));
            }
            foreach(int z in new[]{-4,12}){
                for(int x=-5;x<6;x+=2)foreach(int y in new[]{-4,-3})Kit("Wall_2x3",new(x,y,z),z<0?180:0);
                Collider(room.gameObject,new(12,4,.2f),new(0,-2,z));}
            Box("Takeoff",new(0,.025f,-4.45f),new(4,.04f,.22f),"Orange",room);
            var key=Trigger("Pressure",new(0,.12f,-15),new(3,.38f,1.2f)).AddComponent<TimedButton>();
            Box("Button",new(0,.04f,-15),new(3,.08f,1.2f),"Orange",room);
            key.surface=detector;key.door=door;key.gate=gate;key.hud=Status();gate.AddComponent<RaceFinish>();
            Box("Clock",new(0,4,16.6f),new(5,1.5f,.15f),"Ink",room);
            key.display=Label(room,"06.00",new(0,4,16.45f),.92f,Color.cyan);
            key.bridge=Obj("Telescopic",room,new(4,-.06f,-4)).AddComponent<SlowBridge>();
            for(int j=0;j<8;j++){var g=Pad(new(4,-.06f,-3+2*j));g.transform.SetParent(key.bridge.transform,true);Record(g.transform);}
            key.bridge.transform.localScale=new(1,1,.001f);
            GameObject Raw(string n,Vector3 pos){
                var g=Obj(n,room,pos);
                var model=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Art/Models/Chamber03/"+n+".fbx"),g.transform);
                foreach(var r in model.GetComponentsInChildren<Renderer>()){
                    r.sharedMaterials=r.sharedMaterials.Select(v=>palette[r.name.Contains("Cushion")?"Cushion":Surface(v.name,n)]).ToArray();Record(r);}
                return g;}
            var pad=Raw("bounce_pad",new(0,-.86f,3));
            Collider(pad,new(2,.34f,2),Vector3.up*.17f).sharedMaterial=Phys("Rubber",.4f,.9f);
            var spring=Trigger("Bounce",new(0,-.42f,3),new(2,.21f,2)).AddComponent<BouncePad>();
            spring.trail=Fx("Sparks",room,new(0,-.4f,3));Glow(new(0,.5f,3),"Orange",6,4);
            Piece("Pillar_3m",new(0,-3.86f,3));
            for(int j=0;j<2;j++){
                var wall=Raw("friction_wall",new(-1.01f,0,10.5f+2*j));wall.transform.Rotate(0,90,0);
                Collider(wall,new(2,4,.16f),Vector3.up*2).sharedMaterial=Phys("Sticky",2);}
            Trigger("Sticky zone",new(-.48f,2,11.5f),new(1.52f,4,4)).AddComponent<StickyWall>();
            Glow(new(-.3f,2,11),"Green",2,4);
            var ladder=Trigger("Return",new(0,-1.8f,-3.42f),new(2,4.5f,1.12f));
            ladder.transform.Rotate(0,180,0);ladder.AddComponent<Ladder>();ladder.AddComponent<LadderStep>();
            for(int j=0;j<13;j++)Box("Step",new(0,-3.85f+.32f*j,-3.82f),new(1.6f,.08f,.08f),"Gold",room);
            foreach(int i in new[]{-1,1})Box("Rail",new(i*.78f,-2,-3.82f),new(.08f,4,.08f),"Steel",room);
            Glow(new(0,-2,-3),"Gold",3);
            Fx("Dust",room,new(0,.3f,-7));
            End();
        }
    }
}
