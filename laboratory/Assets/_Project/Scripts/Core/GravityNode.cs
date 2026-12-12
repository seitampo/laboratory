using UnityEngine;
using UnityEngine.InputSystem;
namespace Lab
{
    public class GravityNode : MonoBehaviour
    {
        public GravityManager manager;
        public Transform a,b;
        public Renderer core;
        void Update()
        {
            a.Rotate(0,65*Time.deltaTime,0);b.Rotate(0,0,-50*Time.deltaTime);
            core.material.SetColor("_EmissionColor",new Color(.4f,.065f,1)*(manager.active==this?4:.45f));
        }
    }
}
