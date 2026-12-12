using UnityEngine;
using UnityEngine.InputSystem;
namespace Lab
{
    public class RaceFinish : MonoBehaviour
    {
        public float spare;
        void OnTriggerEnter(Collider other){if(other.GetComponent<PlayerController>()){spare=FindFirstObjectByType<TimedButton>().remaining;Narrator.Say("success");}}
    }
}
