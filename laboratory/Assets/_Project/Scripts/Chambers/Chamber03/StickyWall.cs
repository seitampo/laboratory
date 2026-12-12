using UnityEngine;
using UnityEngine.InputSystem;
namespace Lab
{
    public class StickyWall : MonoBehaviour
    {
        public bool touched;
        void OnTriggerEnter(Collider other){if(other.TryGetComponent<SurfaceDetector>(out var s)){s.maxFall=2;touched=true;Sfx.Play("stick");}}
        void OnTriggerExit(Collider other){if(other.TryGetComponent<SurfaceDetector>(out var s))s.maxFall=100;}
    }
}
