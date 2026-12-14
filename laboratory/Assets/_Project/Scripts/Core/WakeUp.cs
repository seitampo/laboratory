using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Lab
{
    // Chamber 01 opens with the subject waking up on the floor: eyelids blink open, the view rises to standing height.
    public sealed class WakeUp : MonoBehaviour
    {
        const float Length=5.2f;
        PlayerController player;
        RectTransform upper, lower;
        Image haze;
        float start;

        static bool hooked;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if(!hooked){hooked=true;SceneManager.sceneLoaded+=(scene,mode)=>Begin(scene);}
            Begin(SceneManager.GetActiveScene());
        }

        static void Begin(Scene scene)
        {
            if(scene.name!="Chamber01" || GameState.loop || FindAnyObjectByType<WakeUp>())return;
            var player=FindAnyObjectByType<PlayerController>();
            if(!player)return;
            var go=new GameObject("WakeUp");
            go.AddComponent<WakeUp>().player=player;
        }

        void Start()
        {
            start=Time.time;
            player.modal=true;
            var canvas=gameObject.AddComponent<Canvas>();
            canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder=400;
            haze=Layer("Haze",Vector2.zero,Vector2.one,new Color(.02f,.03f,.04f,.6f)).GetComponent<Image>();
            upper=Layer("Upper lid",new Vector2(0,.5f),Vector2.one,Color.black);
            lower=Layer("Lower lid",Vector2.zero,new Vector2(1,.5f),Color.black);
            Apply(0);
        }

        RectTransform Layer(string name,Vector2 min,Vector2 max,Color color)
        {
            var go=new GameObject(name,typeof(RectTransform),typeof(Image));
            var rect=(RectTransform)go.transform;
            rect.SetParent(transform,false);
            rect.anchorMin=min;rect.anchorMax=max;rect.offsetMin=rect.offsetMax=Vector2.zero;
            var image=go.GetComponent<Image>();
            image.color=color;image.raycastTarget=false;
            return rect;
        }

        static float Ease(float a,float b,float t)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));

        // How far the eyes are open: two heavy blinks before they stay open.
        static float Open(float t)
        {
            if(t<.7f)return 0;
            if(t<1.3f)return .28f*Ease(.7f,1.3f,t);
            if(t<1.6f)return .28f*(1-Ease(1.3f,1.6f,t));
            if(t<2.3f)return .6f*Ease(1.6f,2.3f,t);
            if(t<2.55f)return .6f*(1-.8f*Ease(2.3f,2.55f,t));
            return Mathf.Lerp(.12f,1,Ease(2.55f,3.8f,t));
        }

        void Apply(float t)
        {
            float open=Open(t);
            // Each lid covers half the screen when closed.
            upper.anchorMin=new Vector2(0,.5f+.5f*open);
            lower.anchorMax=new Vector2(1,.5f-.5f*open);
            haze.color=new Color(.02f,.03f,.04f,.6f*(1-Ease(2.6f,4.8f,t)));
            // Lying on the floor and looking up, then getting to the feet.
            float rise=Ease(2.4f,4.9f,t);
            float sway=(1-rise)*Mathf.Sin(t*1.7f);
            player.view.localPosition=Vector3.up*Mathf.Lerp(.32f,1.65f,rise);
            player.view.localRotation=Quaternion.Euler(Mathf.Lerp(-62,0,rise)+2*sway,3*sway,Mathf.Lerp(24,0,rise));
        }

        void Update()
        {
            if(!player){Destroy(gameObject);return;}
            float t=Time.time-start;
            Apply(Mathf.Min(t,Length));
            if(t<Length)return;
            player.view.localRotation=Quaternion.identity;
            player.modal=false;
            Destroy(gameObject);
        }
    }
}
