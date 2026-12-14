using UnityEngine;
namespace Lab
{
    public class IdleHint : MonoBehaviour
    {
        [TextArea] public string message;
        public float delay=75;
        float last;
        public void Progress() => last=Time.time;
        void OnEnable()=>Progress();
        public float Since => Time.time-last;
        public string Current => Time.time-last>delay?message:"";
    }
}
