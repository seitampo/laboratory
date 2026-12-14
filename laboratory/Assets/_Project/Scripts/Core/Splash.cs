using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Lab
{
    // Launch intro: the laboratory is drawn line by line behind a scanning beam, then the logo appears.
    // Shown once per launch, over the main menu. Any key or click skips it.
    public sealed class Splash : MonoBehaviour
    {
        const float Draw=.5f, Drawn=3f, LogoIn=3.2f, LogoOut=6.1f, End=6.9f;
        static bool shown;
        readonly List<Canvas> hidden=new();
        RectTransform veil, beam;
        Image shade, glow;
        RawImage logo;
        float start;

        // Play mode may keep statics between runs in the editor.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()=>shown=false;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if(shown || SceneManager.GetActiveScene().name!="MainMenu")return;
            shown=true;
            new GameObject("Splash").AddComponent<Splash>();
        }

        void Start()
        {
            start=Time.unscaledTime;
            // Keep the menu interface out of sight; the 3D laboratory behind it is what gets drawn.
            foreach(var c in FindObjectsByType<Canvas>(FindObjectsInactive.Exclude))
            {
                if(!c.isRootCanvas || c.transform.root.name=="VoiceDirector")continue;
                hidden.Add(c);
                c.enabled=false;
            }
            var canvas=gameObject.AddComponent<Canvas>();
            canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder=900;
            var scaler=gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new Vector2(1920,1080);
            scaler.matchWidthOrHeight=.5f;

            shade=Layer("Shade",Vector2.zero,Vector2.one,new Color(0,0,0,0)).GetComponent<Image>();
            veil=Layer("Undrawn",Vector2.zero,Vector2.one,new Color(.004f,.01f,.016f,1));
            beam=Layer("Beam",new Vector2(0,1),new Vector2(1,1),new Color(.45f,.95f,1,.9f));
            beam.sizeDelta=new Vector2(0,3);
            glow=Layer("Glow",new Vector2(0,1),new Vector2(1,1),new Color(.2f,.75f,1,.18f)).GetComponent<Image>();
            ((RectTransform)glow.transform).sizeDelta=new Vector2(0,90);

            var art=FindLogo();
            var go=new GameObject("Logo",typeof(RectTransform),typeof(RawImage));
            var rect=(RectTransform)go.transform;
            rect.SetParent(transform,false);
            rect.anchorMin=rect.anchorMax=new Vector2(.5f,.5f);
            logo=go.GetComponent<RawImage>();
            logo.raycastTarget=false;
            logo.texture=art;
            float aspect=art?(float)art.width/art.height:4;
            rect.sizeDelta=new Vector2(900,900/aspect);
            logo.color=new Color(1,1,1,0);
            if(!art)logo.enabled=false;
        }

        static Texture FindLogo()
        {
            foreach(var image in FindObjectsByType<RawImage>(FindObjectsInactive.Include))
                if(image.texture && image.texture.name=="Laboratory")return image.texture;
            return null;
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

        void Update()
        {
            float t=Time.unscaledTime-start;
            bool skip=t>.3f && (Keyboard.current?.anyKey.wasPressedThisFrame==true || Mouse.current?.leftButton.wasPressedThisFrame==true);
            if(skip && t<LogoOut)start-=LogoOut-t;
            t=Time.unscaledTime-start;

            // The scanning beam sweeps down; above it the laboratory is already drawn.
            float drawn=Ease(Draw,Drawn,t);
            float edge=1-drawn;
            veil.anchorMax=new Vector2(1,edge);
            beam.anchorMin=new Vector2(0,edge);beam.anchorMax=new Vector2(1,edge);
            glow.rectTransform.anchorMin=glow.rectTransform.anchorMax=new Vector2(.5f,edge);
            glow.rectTransform.sizeDelta=new Vector2(4000,90);
            float lit=t>Draw && drawn<1?1:0;
            beam.GetComponent<Image>().color=new Color(.45f,.95f,1,.9f*lit*(.75f+.25f*Mathf.Sin(t*60)));
            glow.color=new Color(.2f,.75f,1,.18f*lit);

            // The logo lights up with a short glitch over a darkened laboratory.
            float logoIn=Ease(LogoIn,LogoIn+.9f,t), logoOut=Ease(LogoOut,End,t);
            shade.color=new Color(0,0,0,.55f*logoIn*(1-logoOut));
            float flicker=t<LogoIn+1.1f && Mathf.Repeat(t*13,1)<.22f?.35f:1;
            logo.color=new Color(1,1,1,logoIn*(1-logoOut)*flicker);
            float jitter=t>LogoIn && t<LogoIn+1.1f && Mathf.Repeat(t*7.3f,1)<.12f?Random.Range(-14f,14f):0;
            logo.rectTransform.anchoredPosition=new Vector2(jitter,0);
            logo.rectTransform.localScale=Vector3.one*Mathf.Lerp(1.05f,1,logoIn);

            // Bring the menu back.
            if(t>=LogoOut+.45f)Restore();
            if(t>=End)Destroy(gameObject);
        }

        void Restore()
        {
            foreach(var c in hidden)if(c)c.enabled=true;
            hidden.Clear();
        }
        void OnDestroy()=>Restore();
    }
}
