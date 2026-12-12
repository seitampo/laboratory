using UnityEngine;
using UnityEngine.InputSystem;
namespace Lab
{
    public static class GameState
    {
        public static bool loop;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()=>loop=false;
    }
}
