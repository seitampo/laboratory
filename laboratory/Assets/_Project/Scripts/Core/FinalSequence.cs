using UnityEngine;
using UnityEngine.InputSystem;
namespace Lab
{
    public class FinalSequence : MonoBehaviour
    {
        public Door entrance;
        public PlayerController player;
        public ParticleSystem[] gas;
        public Renderer screen;
        public Material noise;
        public GameObject projection;
        public Light sun;
        public UnityEngine.Rendering.Volume blur;
        public bool started;
        void Start(){entrance.Open();Narrator.Say("freedom");}
        void OnTriggerEnter(Collider other){if(other.GetComponent<PlayerController>()&&!started)StartCoroutine(Show());}
        System.Collections.IEnumerator Show(){
            started=true;entrance.Close(true);player.Shake();Sfx.Play("seal");
            player.modal=true;player.hand.Drop();
            foreach(var vent in gas)vent.Play();
            yield return new WaitForSeconds(.7f);
            projection.SetActive(true);Sfx.Play("glitch");
            var street=screen.sharedMaterial;
            sun.color=new(.55f,.7f,1);
            screen.sharedMaterial=noise;
            for(float t=0;t<1;t+=Time.deltaTime){
                noiseOffset(new Vector2(0,t*6));
                yield return null;
            }
            screen.sharedMaterial=street;
            Narrator.Say("final_speech");
            for(float t=0;t<1;t+=Time.deltaTime/4){
                blur.weight=t;sun.intensity=12*(1-t);
                RenderSettings.fogDensity=.018f+.18f*t;
                RenderSettings.fogColor=new(.36f,.45f,.41f);
                yield return null;
            }
            GameState.loop=true;
            player.fader.Transition(()=>UnityEngine.SceneManagement.SceneManager.LoadScene("Chamber01"));
        }
        void noiseOffset(Vector2 v){screen.material.mainTextureOffset=v;}
    }
}
