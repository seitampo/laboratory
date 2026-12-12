using UnityEngine;

namespace Lab
{
    public abstract class Interactable : MonoBehaviour
    {
        public abstract string Hint { get; }
        public abstract void Use(bool pressed);
    }
}
