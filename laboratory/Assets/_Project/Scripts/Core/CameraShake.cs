using UnityEngine;
namespace Lab
{
    public class CameraShake : MonoBehaviour
    {
        float power;
        public void Pulse(float strength=.05f)=>power=Mathf.Max(strength,power);
        public Vector3 Offset()
        {
            power=Mathf.MoveTowards(power,0,Time.deltaTime*.18f);
            return Random.insideUnitSphere*power;
        }
    }
}
