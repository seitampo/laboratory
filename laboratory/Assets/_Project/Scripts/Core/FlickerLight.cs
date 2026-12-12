using UnityEngine;
namespace Lab
{
    public class FlickerLight : MonoBehaviour
    {
        public Light lamp;
        float power;
        void Awake() => power=lamp.intensity;
        void Update() => lamp.intensity=power*Mathf.Lerp(.32f,1,Mathf.SmoothStep(0,1,Mathf.PerlinNoise(Time.time*.65f,2)*1.6f));
    }
}
