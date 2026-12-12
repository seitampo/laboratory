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
        PlayerController player;
        Door door;
        GameObject gate;
        int width,depth,number;
        string sceneName;
        GameObject Prop(string n,Vector3 at,float yaw=0)
        {
            var g=Spawn("Props/"+n,room,at);
            g.transform.rotation=Quaternion.Euler(0,yaw,0);Record(g.transform);return g;
        }
        void Record(params Component[] items)
        {
            foreach(var c in items)if(PrefabUtility.IsPartOfPrefabInstance(c)) PrefabUtility.RecordPrefabInstancePropertyModifications(c);
        }
        GameObject Piece(string name,Vector3 at,Vector3 rotation=default)
        {
            var g=Spawn("Kit/SM_"+name,room,at);
            g.transform.rotation=Quaternion.Euler(rotation);
            foreach(var c in g.GetComponentsInChildren<Collider>()){c.enabled=false;Record(c);}
            Record(g.transform);
            return g;
        }
        GameObject Pad(Vector3 pos,float w=2,float d=2,bool upside=false)
        {
            var g=Piece("Platform_2x2",pos,new(0,0,upside?180:0));
            g.transform.localScale=new(w/2,1,d/2);Record(g.transform);
            Collider(g,new(2,.24f,2),new(0,-.12f,0));return g;
        }
        GameObject Trigger(string n,Vector3 p,Vector3 size)
        {
            var g=Obj(n,room,p);Collider(g,size,default,true);return g;
        }
        void Check(Vector3 pos)
        {
            var g=Trigger("Checkpoint",pos,new(2,2,2));
            g.GetComponent<BoxCollider>().center=Vector3.up*.9f;
            g.AddComponent<Checkpoint>();
        }
        Light Glow(Vector3 pos,string mat,float power=4,float range=5)
        {
            var l=Obj("Guide light",room,pos).AddComponent<Light>();
            l.range=range;l.intensity=power;l.color=palette[mat].color;return l;
        }
        TMPro.TMP_Text Status()
        {
            var t=UI(Plate(player.hand.hud.transform,"Module",.92f,710,72),"Status",new(690,66),.5f,mono,19);
            t.transform.parent.SetAsFirstSibling();return t;
        }
        GameObject ModelAt(string name,Vector3 pos,float yaw=0)
        {
            var g=Obj(name,room,pos);
            Model(name,g.transform);g.transform.rotation=Quaternion.Euler(0,yaw,0);return g;
        }
        void Begin(int id,string title,string formula,string hint,int w,int d,int height,Vector3 spawn,
            System.Func<int,int,bool> floor=null,bool open=false)
        {
            sceneName=id==8?"Finale":"Chamber"+id.ToString("00");
            if(SceneManager.GetActiveScene().isDirty)throw new System.Exception("Unsaved scene, save before building");
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            width=w;depth=d;number=id;
            Materials();Style();Mat("Gold","FFBD20",.16f,.42f);
            room=new GameObject(sceneName+" | Architecture").transform;
            player=Place(AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Prefabs/Player.prefab"),spawn).GetComponent<PlayerController>();
            Dress(player,id,title,hint);
            for(int x=1-w;x<w;x+=2)
            for(int z=1-d;z<d;z+=2)
            {
                if(floor==null||floor(x,z))
                {
                    var tile=Piece(Mathf.Abs(x)==w-1?"FloorGrate_2x2":"Floor_2x2",new(x,-.012f,z));
                    Collider(tile,new(2,.2f,2),new(0,-.088f,0));
                }
                Piece("Ceiling_2x2",new(x,height,z));
            }
            Collider(room.gameObject,new(2*w,.24f,2*d),new(0,height+.12f,0));
            foreach(int side in new[]{-1,1})
            {
                Collider(room.gameObject,new(.2f,height,2*d),new(w*side,height*.5f,0));
                Collider(room.gameObject,new(2*w,height,.2f),new(0,height*.5f,d*side));
                for(int y=0;y<height;y+=3)
                {
                    string wall=y==0?"Wall_2x3":"Wall_2x3_Plain";
                    for(int x=1-w;x<w;x+=2)Kit(wall,new(x,y,side*d),side>0?0:180,"Panel");
                    for(int z=1-d;z<d;z+=2)Kit(wall,new(side*w,y,z),side*90,"Panel");
                    foreach(int j in new[]{-1,1})Piece("Pillar_3m",new((w-.25f)*side,y,(d-.25f)*j));
                }
                for(int z=1-d;z<d;z+=2)Piece("Pipe_2m",new((w-.4f)*side,height-1.2f,z),new(0,90,0));
                Box("Wear",new((w-.09f)*side,.25f,1),new(.01f,.49f,4),"Grime",room);
            }
            if(id!=8)
            {
                door=Place(AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Prefabs/Door.prefab"),new(0,0,d-1.4f),180).GetComponent<Door>();
                gate=Trigger("Exit",new(0,1,d-.53f),new(2.22f,2,.66f));
                gate.AddComponent<LevelExit>();gate.SetActive(open);
                foreach(int side in new[]{-1,1})
                    Box("Door jamb",new(side*(w+1.75f)*.5f,1.6f,d-1.4f),new(w-1.75f,3.2f,.28f),"Dark",room,true);
                var sign=Prop("WallSign",new(0,height-1.55f,d-.22f));
                sign.transform.localScale=Vector3.one*1.75f;Record(sign.transform);
                foreach(var t in sign.GetComponentsInChildren<TMPro.TMP_Text>()){
                    bool num=t.text=="01";t.text=num?id.ToString("00"):formula;
                    if(!num)t.fontSize=Mathf.Min(10,132f/formula.Length);
                    Record(t);
                }
                var eyePos=new Vector3(-w+1.35f,4.9f,d-2.65f);
                Box("Observation",eyePos+Vector3.up*.15f,new(2.55f,.3f,2.2f),"Dark",room);
                Box("Observation deck",eyePos-Vector3.up*1.8f,new(2.55f,.18f,2.2f),"Dark",room);
                Box("Glass",eyePos+new Vector3(0,-.88f,-1),new(2.49f,1.75f,.035f),"Glass",room);
                Place(AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Prefabs/AIEye.prefab"),eyePos);
                Glow(eyePos-Vector3.up,"CyanGlow",1,3);
                Prop("Crate",new(-w+1,0,-d+1));Prop("Monitor",new(-w+1,.7f,-d+1),155);
                Prop("Cable",new(-w+.5f,.03f,-d+1.7f));
                Prop("Ball",new(w-1,.26f,-d+1));
                var tape=Box("Cassette",new(-w+.93f,.76f,-d+1.26f),new(.27f,.13f,.055f),"Ink",room,true);
                Box("Sticker",new(0,0,.51f),new(.74f,.51f,.03f),"Orange",tape.transform);
                tape.AddComponent<Cassette>().id="tape"+id;
                for(int j=0;j<5;j++)Box("Tally",new(-w+.12f,1.5f,-d+2+j*.07f),new(.02f,.32f,.02f),"Ink",room).transform.Rotate(j==4?-65:6,0,0);
            }
            RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new(.43f,.51f,.62f);
            RenderSettings.fog=true;RenderSettings.fogMode=FogMode.Exponential;
            RenderSettings.fogDensity=.014f;RenderSettings.fogColor=new(.55f,.63f,.71f);
            var sun=Obj("Cold key",room,new(0,height,0)).AddComponent<Light>();
            sun.type=LightType.Directional;sun.intensity=.42f;sun.shadows=LightShadows.Soft;
            sun.transform.rotation=Quaternion.Euler(48,-32,0);
            var vol=room.gameObject.AddComponent<Volume>();vol.isGlobal=true;
            vol.sharedProfile=AssetDatabase.LoadAssetAtPath<VolumeProfile>(Root+"Settings/LabVolume.asset");
            foreach(int x in new[]{-1,1})foreach(int z in new[]{-1,1})
            {
                var pos=new Vector3(x*w*.5f,height,z*d*.52f);
                Spawn("Kit/Lamp"+(x>0?"Normal":z>0?"Flicker":"Broken"),room,pos);
                if(x>0)Fx("Dust",room,pos-Vector3.up*1.4f);
            }
        }
        void End()
        {
            var path=Root+"Scenes/"+sceneName+".unity";
            if(!EditorSceneManager.SaveScene(SceneManager.GetActiveScene(),path))throw new System.Exception(path);
            var scenes=EditorBuildSettings.scenes.ToList();
            if(!scenes.Any(s=>s.path==path))scenes.Add(new EditorBuildSettingsScene(path,true));
            EditorBuildSettings.scenes=scenes.ToArray();AssetDatabase.SaveAssets();
        }
    }
}
