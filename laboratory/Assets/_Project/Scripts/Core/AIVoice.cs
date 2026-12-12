using UnityEngine;
namespace Lab
{
    public class AIVoice : MonoBehaviour
    {
        public void Say(string id,string unused) => Narrator.Say(id);
    }
}
