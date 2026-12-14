using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
namespace Lab
{
    public class LevelLoader : MonoBehaviour
    {
        public ChamberStats stats;
        public ScreenFader fader;
        bool leaving;
        public bool Leaving=>leaving;
        void Start()
        {
            string scene=SceneManager.GetActiveScene().name;
            if(!GameState.loop && scene.StartsWith("Chamber")) { PlayerPrefs.SetString("lastChamber",scene);PlayerPrefs.SetInt("opened",Mathf.Max(PlayerPrefs.GetInt("opened",1),SceneManager.GetActiveScene().buildIndex));PlayerPrefs.Save(); }
        }
        public void LoadNext()
        {
            if (!leaving) StartCoroutine(Next());
        }
        IEnumerator Next()
        {
            leaving=true;
            if(stats)stats.Show();
            yield return new WaitForSecondsRealtime(2);
            int next=SceneManager.GetActiveScene().buildIndex+1;
            if(next>=SceneManager.sceneCountInBuildSettings) next=0;
            fader.Transition(()=>SceneManager.LoadScene(next));
        }
#if UNITY_EDITOR
        void Update()
        {
            var k=UnityEngine.InputSystem.Keyboard.current;
            if(k==null)return;
            if(k.f5Key.wasPressedThisFrame)SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            if(k.f6Key.wasPressedThisFrame)LoadNext();
        }
#endif
    }
}
