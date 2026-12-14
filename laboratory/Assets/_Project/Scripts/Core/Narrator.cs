using UnityEngine;
namespace Lab
{
    public static class Narrator { public static event System.Action<string> Requested;
        public static void Say(string id) => Requested?.Invoke(id); }
    public static class Sfx { public static void Play(string id) => LabAudio.Play(id); }
}
