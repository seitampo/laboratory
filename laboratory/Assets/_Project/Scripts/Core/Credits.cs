using UnityEngine;
using UnityEngine.InputSystem;
namespace Lab
{
    public class Credits : MonoBehaviour
    {
        public RectTransform roll;
        float elapsed;
        void Update(){
            elapsed+=Time.unscaledDeltaTime;
            roll.anchoredPosition=new(0,Mathf.Lerp(-830,830,elapsed/12));
            if(elapsed>=12)UnityEngine.SceneManagement.SceneManager.LoadScene(Application.CanStreamedLevelBeLoaded("MainMenu")?"MainMenu":"Chamber01");}
    }
}
