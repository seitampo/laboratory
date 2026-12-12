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
        [MenuItem("Lab/Build Chamber02")] public static void Build02()=>new Chamber01Builder().Room02();
        void Room02()
        {
            Begin(2,"ПРИТЯЖЕНИЕ","F = G·m1·m2 / r²","Генератор можно выбрать в полёте.",7,10,10,new(0,4,-8),(x,z)=>x<4||z<0||z>5);
            var m=room.gameObject.AddComponent<GravityManager>();
            m.player=player;m.status=Status();m.door=door;m.exit=gate;
            m.dust=Fx("Dust",room,Vector3.zero);
            var force=m.dust.forceOverLifetime;force.enabled=true;force.y=5;
            player.preserveAir=true;Record(player);
            foreach(var body in room.GetComponentsInChildren<Rigidbody>())body.gameObject.AddComponent<GravityBody>().manager=m;
            Box("Landing",new(0,.03f,-8),new(3,.06f,3),"Ink",room,true);
            void Node(Vector3 at,Vector3 normal)
            {
                var g=ModelAt("Chamber02/GravityGenerator",at);
                g.transform.up=normal;
                Box("Mount",Vector3.zero,new(2.3f,.14f,2),"Dark",g.transform);
                Collider(g,new(2,1.45f,1.3f),Vector3.up*.72f);
                var n=g.AddComponent<GravityNode>();n.manager=m;
                n.a=Find(g,"Ring_A");n.b=Find(g,"Ring_B");
                n.core=Find(g,"Core").GetComponent<Renderer>();n.core.sharedMaterial=palette["Violet"];Record(n.core);
                Glow(at+normal*1.65f,"Violet",6);
            }
            void Cell(Vector3 pos,bool socket=false)
            {
                var g=ModelAt("Chamber02/Battery"+(socket?"Socket":""),pos,180);
                Collider(g,new(.8f,.7f,.52f));
                var c=g.AddComponent<PowerCell>();c.manager=m;c.socket=socket;
                var cell=g;
                if(socket){
                    cell=Obj("Inserted",g.transform,new(0,0,.3f));Model("Chamber02/Battery",cell.transform);
                    cell.transform.localRotation=Quaternion.Euler(0,90,0);c.installed=cell;
                }
                foreach(var r in cell.GetComponentsInChildren<Renderer>())
                    if(r.name.Contains("Band")||r.name.Contains("Battery")||r.name.Contains("Glow")){
                        r.sharedMaterial=palette["Gold"];Record(r);}
                if(socket)cell.SetActive(false);
                Glow(pos-Vector3.forward*.35f,"Gold",2,2);
            }
            for(int i=0;i<3;i++)Cell(new(2.45f+i,1.35f,8.32f),true);
            Node(new(-6.85f,3,-5),Vector3.right);
            Cell(new(-6.5f,4,-1));
            Node(new(-2,9.92f,-6),Vector3.down);
            Node(new(5,9.9f,3),Vector3.down);
            Node(new(6.88f,-1.12f,1.65f),Vector3.left);
            Cell(new(6.45f,-1.45f,4.4f));
            for(int i=0;i<4;i++){
                float z=-5+i*3.2f;
                Pad(new(0,8.7f,z),2,2,true);
                foreach(int side in new[]{-1,1})
                    Box("Rim",new(side*.94f,8.68f,z),new(.1f,.05f,2),"Gold",room);
                if(i<3)Trigger("Ceiling gap",new(0,9.58f,z+1.6f),new(2,.45f,1.14f)).AddComponent<KillZone>();
            }
            Cell(new(0,8.36f,4.6f));
            for(int j=0;j<3;j++){
                Kit("Wall_2x3",new(7,-3,1+2*j),90);
                Kit("Wall_2x3",new(3,-3,1+2*j),-90);
            }
            foreach(int x in new[]{4,6})foreach(int z in new[]{0,6})Kit("Wall_2x3",new(x,-3,z),z==0?180:0);
            foreach(int x in new[]{3,7})Collider(room.gameObject,new(.2f,4,6),new(x,-2,3));
            foreach(int z in new[]{0,6})Collider(room.gameObject,new(4,4,.2f),new(5,-2,z));
            Trigger("Pit",new(5,-3.45f,3),new(6,1,8)).AddComponent<KillZone>();
            Glow(new(5,-2,3),"Violet",3);
            for(int i=0;i<14;i++){
                Box("Caution",new(2.8f,.03f,.22f+i*.42f),new(.38f,.04f,.18f),"Gold",room).transform.Rotate(0,25,0);
                Box("Guide",new(-6.87f,3.58f,-5+i*.38f),new(.04f,.16f,.22f),"Gold",room).transform.Rotate(25,0,0);}
            Check(new(-4,0,-5));Check(new(0,0,-4));Check(new(1.8f,0,3));
            End();
        }
    }
}
