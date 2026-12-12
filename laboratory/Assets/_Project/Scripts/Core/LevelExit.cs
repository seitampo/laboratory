using UnityEngine;
namespace Lab
{
    public class LevelExit : MonoBehaviour
    {
        void OnTriggerEnter(Collider other)
        {
            if(other.TryGetComponent<LevelLoader>(out var loader))loader.LoadNext();
        }
    }
}
