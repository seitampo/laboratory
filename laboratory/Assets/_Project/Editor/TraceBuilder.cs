using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Linq;

namespace Lab.Editor
{
    public sealed partial class Chamber01Builder
    {
        Material Ink(string name)=>AssetDatabase.LoadAssetAtPath<Material>(SurfaceFolder+name+".mat");
        static void Mark(Transform target,string id,Vector2? size=null)
        {
            if(!target.TryGetComponent<Inscription>(out var mark))mark=target.gameObject.AddComponent<Inscription>();
            mark.cue="inspect."+id;
            mark.size=size??Vector2.one;
        }
        Material CutLayer(int atlas,int cell,bool rim,float opacity)
        {
            string file=Root+"Art/Traces/Cuts"+atlas;
            string path=file+"_"+cell+(rim?"_Lip":"_Cut")+".mat";
            var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!mat){
                mat=new Material(Ink("RedOxide"));
                AssetDatabase.CreateAsset(mat,path);
            }
            var tex=AssetDatabase.LoadAssetAtPath<Texture2D>(file+".png");
            if(!tex)throw new System.Exception(file);
            mat.SetTexture("_BaseMap",tex);
            mat.SetTextureScale("_BaseMap",new(.497f,.497f));
            mat.SetTextureOffset("_BaseMap",new(cell%2==0?.001f:.501f,cell<2?.501f:.001f));
            mat.SetColor("_BaseColor",rim?new Color(1.45f,1.38f,1.28f,.88f):new Color(.009f,.015f,.022f,opacity));
            if(atlas==1&&cell==2)mat.SetColor("_BaseColor",rim?new Color(1.2f,1.56f,1.75f,.84f):new Color(.008f,.14f,.22f,.32f));
            if(rim&&atlas==2&&(cell==1||cell==2))mat.SetColor("_BaseColor",new Color(3.7f,3.65f,3.55f,.93f));
            mat.SetFloat("_QueueOffset",rim?1:2);
            mat.renderQueue=rim?3001:3002;
            EditorUtility.SetDirty(mat);
            AssetDatabase.SaveAssetIfDirty(mat);
            return mat;
        }

        void BreakerWear(Transform root,Lidar lidar)
        {
            var wear=Obj("Worn lever guide",root,lidar.transform.position+new Vector3(-.32f,-.09f,-.264f)).transform;
            Mark(wear,"06.wear",new(.247f,.51f));
            var dark=AssetDatabase.LoadAssetAtPath<Material>(Root+"Materials/M_Ink.mat");
            var steel=Ink("Used_WallPanel");
            // Several interrupted cuts with a fine highlight along the exposed metal.
            var random=new System.Random(603);
            for(int i=0;i<8;i++){
                float start=-.253f+.19f*(float)random.NextDouble();
                float end=.225f-.18f*(float)random.NextDouble();
                float x=(float)random.NextDouble()*.103f-.047f;
                float slope=(float)random.NextDouble()*.11f-.055f;
                Vector3[] path=new Vector3[11];
                for(int k=0;k<path.Length;k++){
                    float y=Mathf.Lerp(start,end,k*.1f);
                    path[k]=new(x+slope*y+.62f*y*y+.003f*(float)random.NextDouble(),y,0);
                }
                for(int edge=0;edge<=1;edge++){
                    var line=Obj(edge==0?"Score":"Bare steel",wear,new(-.0021f*edge,0,-.0008f*edge)).AddComponent<LineRenderer>();
                    line.useWorldSpace=false;line.alignment=LineAlignment.TransformZ;
                    line.sharedMaterial=edge==0?dark:steel;
                    line.widthCurve=new AnimationCurve(new Keyframe(0,.08f),new Keyframe(.34f,1),new Keyframe(.74f,.67f),new Keyframe(1,.04f));
                    line.widthMultiplier=(edge==0?.0062f:.0026f)*(i%3==0?1.25f:.84f);
                    line.positionCount=path.Length;line.SetPositions(path);
                    line.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                }
            }
        }

        void HistoryMarks(int index)
        {
            if(index<1||index==7||index>8)return;
            var all=SceneManager.GetActiveScene().GetRootGameObjects()
                .SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToArray();
            string[] retired={"Cycle traces","Under the container","Faded warning","Behind the landing",
                "Former test subject","Reverse side","Behind the lift","First traces","Attempts","Once more",
                "Trace of a previous cycle","Recorded attempts","Tally"};
            foreach(var t in all)if(t&&retired.Contains(t.name))Object.DestroyImmediate(t.gameObject);
            var root=new GameObject("Cycle traces").transform;
            void Layers(Transform at,int atlas,int cell,Vector2 size,float alpha){
                Print(at,"Exposed edge",new(.0035f,-.008f,0),size,Vector3.zero,CutLayer(atlas,cell,true,alpha));
                Print(at,"Grooves",Vector3.zero,size,Vector3.zero,CutLayer(atlas,cell,false,alpha));
            }
            Transform Cut(string id,int atlas,int cell,Vector3 pos,Vector3 rot,float w,float h,float alpha=1){
                var t=Obj(id,root,pos).transform;
                t.localRotation=Quaternion.Euler(rot);
                Layers(t,atlas,cell,new(w,h),alpha);
                Mark(t,id,new(w,atlas==1?h:Mathf.Max(.34f,h*.42f)));
                return t;
            }
            switch(index){
                case 1:
                    Mark(all.First(t=>t&&t.name=="Not the first time"),"01.tally");
                    Cut("01.here",0,0,new(-8.942f,1.27f,-8.17f),new(0,-90,3),1.46f,1);
                    break;
                case 2:
                    Cut("02.eye",1,0,new(-8.84f,1.42f,-10.43f),new(0,-90,-6),.86f,.82f);
                    Cut("02.again",3,3,new(-4.79f,11.584f,1.57f),new(-90,0,180),1.04f,.84f,.36f);
                    break;
                case 3:
                    var ice=all.Where(t=>t&&t.name=="Ice channel").OrderByDescending(t=>t.position.y).First();
                    var boots=Obj("03.frost",root,ice.TransformPoint(new(.56f,.008f,1.06f))).transform;
                    boots.rotation=ice.rotation*Quaternion.Euler(90,0,0);
                    Mark(boots,"03.frost",new(.64f,1.58f));
                    for(int i=-1;i<=1;i++){
                        var foot=Obj("Imprint",boots,new(i==0?.12f:-.12f,.54f*i,0)).transform;
                        foot.localRotation=Quaternion.Euler(0,0,i==0?-9:6);
                        if(i==0)foot.localScale=new(-1,1,1);
                        Layers(foot,1,2,new(.42f,.40f),1);
                    }
                    Cut("03.flee",0,3,new(-2.16f,8.29f,19.69f),new(0,0,4),1.38f,1.03f,.43f);
                    break;
                case 4:
                    Cut("04.count",2,0,new(-2,1.14f,-17.867f),new(0,180,-3),1.37f,1.12f);
                    Cut("04.loop",1,1,new(6.867f,.93f,9),new(0,90,8),.76f,.78f);
                    break;
                case 5:
                    Cut("05.glass",2,1,new(5.36f,3.408f,5.52f),new(90,0,2),1.12f,.84f,.94f);
                    Cut("05.watched",2,2,new(2.83f,1.39f,-1.23f),new(0,180,5),1.53f,1.14f,.36f);
                    break;
                case 6:
                    var lidar=all.First(t=>t&&t.GetComponent<Lidar>()).GetComponent<Lidar>();
                    if(lidar.writing)Object.DestroyImmediate(lidar.writing);
                    lidar.writing=root.gameObject;
                    BreakerWear(root,lidar);
                    Cut("06.hand",3,0,new(-6.352f,1.27f,9.89f),new(0,-90,-2),1.53f,1.22f);
                    break;
                case 8:
                    var message=Finish("Believed",FinishMap("Believed",640,158,
                        m=>m.Message("Я ТОЖЕ ПОВЕРИЛ",new(.062f,.042f,.029f,.92f))),null,true);
                    var note=Print(root,"Seat carving",new(-3.85f,.516f,-.84f),new(1.1f,.257f),new(90,-90,0),message);
                    note.gameObject.AddComponent<Inscription>();
                    break;
            }
        }
        [MenuItem("Lab/Apply inscription interactions")]
        public static void ApplyMarks()
        {
            var original=SceneManager.GetActiveScene();var originalPath=original.path;
            if(original.isDirty||SceneManager.sceneCount!=1||Application.isPlaying)throw new System.Exception("Save current changes first");
            foreach(int i in new[]{1,2,3,4,5,6,8}){
                var path=Root+"Scenes/"+(i==8?"Finale":"Chamber0"+i)+".unity";
                var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
                new Chamber01Builder().HistoryMarks(i);
                if(!EditorSceneManager.SaveScene(scene))throw new System.Exception(path);
            }
            if(!string.IsNullOrEmpty(originalPath))EditorSceneManager.OpenScene(originalPath);
        }
    }
}
