using UnityEngine;

namespace Lab
{
    public class AIVoice : MonoBehaviour
    {
        public float seconds = 5;
        string line;
        float until;

        public void Say(string id, string subtitle)
        {
            line = subtitle;
            until = Time.time + seconds;
        }

        void OnGUI()
        {
            if (Time.time >= until) return;
            var style = new GUIStyle(GUI.skin.box) { fontSize = Mathf.Clamp(Screen.width / 58, 12, 23),
                alignment = TextAnchor.MiddleCenter, wordWrap = true };
            GUI.Box(new Rect(Screen.width*.06f, Screen.height*.81f, Screen.width*.88f, 60),line,style);
        }
    }
}
