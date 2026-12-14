using UnityEngine;
using UnityEngine.InputSystem;
namespace Lab
{
    public class Credits : MonoBehaviour
    {
        public RectTransform roll;
        public UnityEngine.UI.RawImage logo;
        float elapsed;
        void Update(){
            elapsed+=Time.unscaledDeltaTime;
            float move=Mathf.SmoothStep(0,1,Mathf.Clamp01((elapsed-2.6f)/2.1f));
            float fade=Mathf.Clamp01(12-elapsed);
            logo.color=new Color(1,1,1,fade*Mathf.Clamp01(elapsed*1.7f));
            logo.rectTransform.anchoredPosition=new(0,154*move);
            roll.anchoredPosition=new(0,Mathf.Lerp(-985,-68,move)-(1-fade)*800);
            if(elapsed>=12)UnityEngine.SceneManagement.SceneManager.LoadScene(Application.CanStreamedLevelBeLoaded("MainMenu")?"MainMenu":"Chamber01");}
    }
}
