using UnityEngine;
using System.Collections.Generic;

namespace Lab
{
    // Match the actual ink plane without adding a collider to a floor or wall.
    public sealed class Inscription : MonoBehaviour
    {
        public string cue;
        public Vector2 size=Vector2.one;
        static readonly List<Inscription> marks=new();
        void OnEnable()=>marks.Add(this);
        void OnDisable()=>marks.Remove(this);

        public static Inscription Aim(Transform eye)
        {
            var ray=new Ray(eye.position,eye.forward);
            foreach(var mark in marks)
            {
                var t=mark.transform;
                if(Vector3.Dot(t.forward,eye.forward)<.14f)continue;
                var plane=new Plane(-t.forward,t.position);
                if(!plane.Raycast(ray,out var distance)||distance>3.25f)continue;
                var local=t.InverseTransformPoint(ray.GetPoint(distance));
                if(Mathf.Abs(local.x)>.54f*mark.size.x || Mathf.Abs(local.y)>.62f*mark.size.y)continue;
                if(Physics.Raycast(ray,distance-.13f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))continue;
                return mark;
            }
            return null;
        }

        const string History="inspectedMarks";
        public static void ClearHistory()=>PlayerPrefs.DeleteKey(History);
        public void Inspect()
        {
            var seen=PlayerPrefs.GetString(History,"|");
            if(string.IsNullOrEmpty(cue)||seen.Contains("|"+cue+"|"))return;
            PlayerPrefs.SetString(History,seen+cue+"|");
            PlayerPrefs.Save();
            Narrator.Say(cue);
        }
    }
}
