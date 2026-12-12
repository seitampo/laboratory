using UnityEngine;
using UnityEngine.InputSystem;
namespace Lab
{
    public class SurfaceDetector : MonoBehaviour
    {
        public PhysicsMaterial ice;
        public bool icy;
        public float maxFall=100;
        public bool OnIce(Vector3 foot)=>icy=Physics.Raycast(foot+Vector3.up*.15f,Vector3.down,out var hit,.32f,~0,QueryTriggerInteraction.Ignore)&&hit.collider.sharedMaterial==ice;
    }
}
