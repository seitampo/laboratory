using UnityEngine;

namespace Lab
{
    [RequireComponent(typeof(Rigidbody))]
    public class Grabbable : MonoBehaviour
    {
        public float maxLiftMass = 80;
    }
}
