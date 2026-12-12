using UnityEngine;
namespace Lab
{
    public class Observer : MonoBehaviour
    {
        public Transform head,lens;
        Transform focus;
        float until;
        Material glass;
        void Start() => glass=lens.GetComponent<Renderer>().material;
        public void Focus(Transform t) { focus=t; until=Time.time+1; }
        void LateUpdate()
        {
            var t=focus && Time.time<until?focus:Camera.main?Camera.main.transform:null;
            if(!t)return;
            var turn=Quaternion.FromToRotation(lens.position-head.position,t.position-head.position);
            head.rotation=Quaternion.Slerp(head.rotation,turn*head.rotation,Time.deltaTime*3);
            glass.SetColor("_EmissionColor",Color.cyan*(2+.45f*Mathf.Sin(Time.time*2)));
        }
        void OnDestroy(){if(glass)Destroy(glass);}
    }
}
