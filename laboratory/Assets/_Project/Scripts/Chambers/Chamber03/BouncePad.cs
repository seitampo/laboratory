using UnityEngine;
namespace Lab
{
    public sealed class BouncePad : MonoBehaviour
    {
        public Transform plate;
        public float halfWidth=1.56f,halfDepth=1.09f;
        public bool angled;
        public Light pulse;
        float impact=-10,home;
        void Awake()=>home=plate.localPosition.y;
        public Vector3 Rebound(Vector3 incoming)
        {
            impact=Time.time;
            LabAudio.PlayAt("bounce",plate.position);
            if(angled)return new Vector3(incoming.x,6.15f,-5.9f);
            incoming.y=Mathf.Clamp(-incoming.y*.965f,5.88f,6.35f);
            return incoming;
        }
        void Update()
        {
            float t=Time.time-impact;
            var local=plate.localPosition;
            local.y=home-.12f*Mathf.Sin(Mathf.Clamp01(t/.26f)*Mathf.PI);
            plate.localPosition=local;
            pulse.intensity=2.4f+7*Mathf.Exp(-8*t);
        }
    }
}
