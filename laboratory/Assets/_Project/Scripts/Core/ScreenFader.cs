using UnityEngine;
using System.Collections;
namespace Lab
{
    public class ScreenFader : MonoBehaviour
    {
        public CanvasGroup cover;
        bool busy;
        IEnumerator Start(){cover.alpha=1;yield return Fade(0);}
        public void Transition(System.Action action){if(!busy)StartCoroutine(Change(action));}
        IEnumerator Change(System.Action action)
        {
            busy=true;
            yield return Fade(1);
            action();
            yield return Fade(0);
            busy=false;
        }
        IEnumerator Fade(float target)
        {
            while(cover.alpha!=target){
                cover.alpha=Mathf.MoveTowards(cover.alpha,target,Time.unscaledDeltaTime/.3f);
                yield return null;
            }
        }
    }
}
