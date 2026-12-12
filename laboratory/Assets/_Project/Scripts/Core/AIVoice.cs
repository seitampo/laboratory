using UnityEngine;
using UnityEngine.UI;
namespace Lab
{
    public class AIVoice : MonoBehaviour
    {
        public Text subtitle;
        public float seconds = 5;
        public void Say(string id, string line)
        {
            if (string.IsNullOrEmpty(line)) return;
            CancelInvoke(nameof(Hide));
            subtitle.text = line;
            subtitle.transform.parent.gameObject.SetActive(true);
            Invoke(nameof(Hide),seconds);
        }
        void Hide() => subtitle.transform.parent.gameObject.SetActive(false);
    }
}
