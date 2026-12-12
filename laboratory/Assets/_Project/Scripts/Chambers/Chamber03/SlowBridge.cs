using UnityEngine;
using UnityEngine.InputSystem;
namespace Lab
{
    public class SlowBridge : MonoBehaviour
    {
        public bool extending;
        public float progress;
        void Update(){
            progress=Mathf.MoveTowards(progress,extending?1:0,Time.deltaTime/(extending?12:2));
            transform.localScale=new(1,1,Mathf.Max(progress,.001f));}
    }
}
