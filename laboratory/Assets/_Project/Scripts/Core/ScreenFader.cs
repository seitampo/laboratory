using UnityEngine;
using System.Collections;

namespace Lab
{
    public class ScreenFader : MonoBehaviour
    {
        float alpha = 1;
        bool busy;

        IEnumerator Start() { yield return Fade(0); }

        public void Transition(System.Action action)
        {
            if (!busy) StartCoroutine(Change(action));
        }

        IEnumerator Change(System.Action action)
        {
            busy = true;
            yield return Fade(1);
            action();
            yield return Fade(0);
            busy = false;
        }

        IEnumerator Fade(float target)
        {
            while (alpha != target)
            {
                alpha = Mathf.MoveTowards(alpha, target, Time.deltaTime * 2);
                yield return null;
            }
        }

        void OnGUI()
        {
            if (alpha == 0) return;
            GUI.depth = -5;
            GUI.color = new Color(0,0,0,alpha);
            GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);
            GUI.color = Color.white;
        }
    }
}
