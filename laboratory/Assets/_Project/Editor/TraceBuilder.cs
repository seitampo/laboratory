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
        void HistoryMarks(int index)
        {
            var roots=SceneManager.GetActiveScene().GetRootGameObjects();
            var all=roots.SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToArray();
            if(index==1){
                foreach(var pair in new[]{("Under the container","again"),("Faded warning","flee"),
                    ("Behind the landing","doubt"),("Not the first time","tally")})
                    Mark(all.First(t=>t.name==pair.Item1),"01."+pair.Item2);
                return;
            }
            if(index==6){
                var l=all.Select(t=>t.GetComponent<Lidar>()).First(t=>t);
                Mark(l.writing.transform,"06.warning",new(9,1.45f));
            }
            if(index==2)return;
            var parent=roots.First(g=>g.name.Contains("Architecture")).transform;
            var tape=parent.GetComponentInChildren<Cassette>(true);
            if(tape)Object.DestroyImmediate(tape.gameObject);
            var cuts=all.Where(t=>t && t.name=="Tally").ToArray();
            if(cuts.Length>=3 && !parent.Find("Recorded attempts")){
                var old=cuts[2].GetComponent<Inscription>();
                if(old)Object.DestroyImmediate(old);
                var group=Obj("Recorded attempts",parent,cuts[2].localPosition).transform;
                group.localRotation=Quaternion.Euler(0,-90,0);
                Mark(group,"0"+index+".tally",new(.52f,.48f));
            }
            if(parent.Find("Trace of a previous cycle"))return;
            // The backs of the entry bays are visible only when the player turns around.
            float depth=index==3?18:index==4?14:index==5?12:index==6?10:6;
            float x=index==4?-2.3f:index==8?2.87f:2.43f;
            var ink=index==3?"RedOxide":index==4?"WasHere":index==5?"CutMarks":index==6?"RedOxide":"WasHere";
            var decal=Print(parent,"Trace of a previous cycle",new(x,1.27f,-depth+.133f),
                new(1.15f,ink=="WasHere" ? .39f :.61f),new(0,180,3),Ink(ink));
            Mark(decal,index==8?"finale.return":"0"+index+".return");
        }

        [MenuItem("Lab/Apply inscription interactions")]
        public static void ApplyMarks()
        {
            var original=SceneManager.GetActiveScene();var originalPath=original.path;
            if(original.isDirty||SceneManager.sceneCount!=1||Application.isPlaying)throw new System.Exception("Save current changes first");
            foreach(int i in new[]{1,3,4,5,6,8}){
                var path=Root+"Scenes/"+(i==8?"Finale":"Chamber0"+i)+".unity";
                var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
                new Chamber01Builder().HistoryMarks(i);
                if(!EditorSceneManager.SaveScene(scene))throw new System.Exception(path);
            }
            if(!string.IsNullOrEmpty(originalPath))EditorSceneManager.OpenScene(originalPath);
        }
    }
}
