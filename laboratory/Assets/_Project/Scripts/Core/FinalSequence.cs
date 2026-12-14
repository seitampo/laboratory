using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

namespace Lab
{
    public class FinalSequence : MonoBehaviour
    {
        public const string Cycles="lab.completedCycles";
        public Door entrance;
        public PlayerController player;
        public ParticleSystem[] gas;
        public Renderer screen;
        public GameObject projection,sunbeam;
        public Light sun, key;
        public RailObserver observer;
        public Transform piston;
        public Material iris;
        public UnityEngine.Rendering.Volume blur;
        public bool started;
        void Start()
        {
            player.hand.hud.banner.gameObject.SetActive(false);
            entrance.Open();
            Narrator.Say("freedom");
        }
        void OnTriggerStay(Collider other)
        {
            if(!started && !player.Inspecting && !player.modal && other.GetComponentInParent<PlayerController>()==player)
                StartCoroutine(Show());
        }

        IEnumerator Show()
        {
            started=true;
            player.modal=true;
            player.hand.Drop();
            var hud=player.hand.hud;
            hud.prompt="";
            hud.ring.transform.parent.Find("Dot").gameObject.SetActive(false);
            hud.ring.gameObject.SetActive(false);
            var body=player.GetComponent<Rigidbody>();
            body.linearVelocity=Vector3.zero;
            body.isKinematic=true;
            var view=player.view;
            var cam=view.GetComponent<Camera>();
            var origin=view.position;
            var initial=view.rotation;
            float fov=cam.fieldOfView;
            var sky=RenderSettings.ambientLight;
            var warm=sun.color;
            var parked=observer.pan.localPosition;
            var panel=new MaterialPropertyBlock();
            var doorPoint=entrance.transform.position+Vector3.up*1.56f;
            var seat=new Vector3(Mathf.Clamp(origin.x,-1.35f,1.35f),1.62f,1.42f);
            bool locked=false,vented=false,broken=false,off=false;
            float Ease(float a,float b,float t)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));
            for(float t=0;t<25;t+=Time.deltaTime)
            {
                if(!locked && t>=4.65f){locked=true;entrance.Close();Sfx.Play("seal");}
                if(!vented && t>=5.55f){vented=true;foreach(var p in gas)p.Play();}
                if(!broken && t>=9.15f){broken=true;projection.SetActive(true);Sfx.Play("glitch");}
                if(!off && t>=10.6f){off=true;screen.enabled=false;sunbeam.SetActive(false);observer.lens.GetComponent<Renderer>().sharedMaterial=iris;Narrator.Say("final_speech");}
                float cold=Ease(9.3f,11.2f,t), haze=Ease(6,24,t), fall=Ease(17,22.5f,t);
                float approach=Ease(0,3.4f,t), focus=Ease(13.6f,17.6f,t);
                float dropout=broken&&!off?Mathf.Clamp01((t-9.15f)*.67f+.17f*Mathf.Sin(18*t)):0;
                if(broken&&!off){
                    panel.SetFloat("_Loss",dropout);
                    screen.SetPropertyBlock(panel);
                }
                sun.color=Color.Lerp(warm,new(.55f,.76f,1),cold);
                sun.intensity=Mathf.Lerp(25,4,cold)*(1-.73f*dropout);
                key.intensity=Mathf.Lerp(1.45f,.12f,cold);
                RenderSettings.ambientLight=Color.Lerp(sky,new(.19f,.26f,.35f),cold);
                RenderSettings.fogDensity=.008f+.052f*haze+.12f*fall;
                RenderSettings.fogColor=Color.Lerp(new(.92f,.83f,.64f),new(.19f,.25f,.29f),Ease(6,12,t));
                blur.weight=.83f*Ease(19,24,t);
                float extension=2.85f*Ease(12.7f,18.7f,t);
                observer.pan.localPosition=parked-Vector3.up*extension;
                piston.localPosition=Vector3.down*(.24f+.5f*extension);
                piston.localScale=new(.214f,.12f+extension,.212f);
                observer.pool.enabled=t>14;
                Vector3 pos=Vector3.Lerp(origin,seat,approach)+new Vector3(.32f*fall,.012f*Mathf.Sin(t*2)-1.42f*fall,-.4f*fall);
                Quaternion Aim(Vector3 p)=>Quaternion.LookRotation(p-pos);
                var look=Quaternion.Slerp(initial,Aim(new(-.82f,2.65f,5.35f)),Ease(0,2.6f,t));
                // Pass the side vent on the way to the door to keep the turn direction stable.
                var side=Aim(new(4.64f,1.14f,-1));
                var rear=Aim(doorPoint);
                var wall=Aim(new(0,1.78f,5.36f));
                if(t>=3)look=Quaternion.Slerp(look,side,Ease(3,4.25f,t));
                if(t>=4.25f)look=Quaternion.Slerp(side,rear,Ease(4.25f,5.12f,t));
                if(t>=6.15f)look=Quaternion.Slerp(rear,side,Ease(6.15f,7.18f,t));
                if(t>=7.18f)look=Quaternion.Slerp(side,wall,Ease(7.18f,8.74f,t));
                look=Quaternion.Slerp(look,Aim(observer.lens.position),focus);
                view.SetPositionAndRotation(pos,look*Quaternion.Euler(0,0,fall*31));
                cam.fieldOfView=Mathf.Lerp(fov,53,approach)+11*Ease(3,5,t)-22*Ease(9,13,t)-12*Ease(17,23,t);
                if(t>22.4f)player.fader.cover.alpha=Ease(22.4f,24.1f,t);
                yield return null;
            }
            // Hold the black screen until N.A.V.I. finishes the speech.
            for(float wait=0;wait<8 && VoiceDirector.Speaking;wait+=Time.deltaTime)yield return null;
            PlayerPrefs.SetInt(Cycles,PlayerPrefs.GetInt(Cycles)+1);
            PlayerPrefs.Save();
            GameState.loop=true;
            SceneManager.LoadScene("Chamber01");
        }
    }
}
