using UnityEngine;
using UnityEngine.InputSystem;

namespace Lab
{
    public sealed class MenuBackdrop : MonoBehaviour
    {
        public RailObserver observer;
        public Camera view;
        float angle,trigger,started;
        int row,page;
        Vector3 cameraHome;
        float baseFov;

        void Awake()
        {
            started=Time.unscaledTime;
            baseFov=view.fieldOfView;
            cameraHome=view.transform.localPosition;
        }

        public void Selection(int index,int screen)
        {
            if(index==row && page==screen)return;
            trigger=Time.unscaledTime;row=index;page=screen;
        }

        void LateUpdate()
        {
            var dt=Time.unscaledDeltaTime;
            float t=Time.unscaledTime-started;
            var mouse=Mouse.current?.position.ReadValue()??new Vector2(Screen.width,Screen.height)*.5f;
            float x=Mathf.Clamp01(mouse.x/Screen.width);
            float y=Mathf.Clamp01(mouse.y/Screen.height);
            float move=1-Mathf.Exp(-dt*4.4f);
            // Keep the same lateral framing on narrow and ultra-wide displays.
            float aspect=view.aspect;
            float scale=Mathf.Clamp(1.77778f/aspect,.88f,1.42f);
            view.fieldOfView=2*Mathf.Atan(Mathf.Tan(baseFov*Mathf.Deg2Rad*.5f)*scale)*Mathf.Rad2Deg;
            float offAxis=1.19f*(1-aspect*scale/1.77778f);
            var drift=new Vector3(offAxis+.044f*Mathf.Sin(.35f*t)+.066f*(x-.5f),
                .03f*Mathf.Sin(.53f*t)+.052f*(y-.5f),.054f*Mathf.Sin(.28f*t));
            view.transform.localPosition=Vector3.Lerp(view.transform.localPosition,cameraHome+drift,move);

            float motion=Time.unscaledTime-trigger;
            float focus=Mathf.Exp(-motion*4.2f);
            float yaw=45-31*x + Mathf.Sin(.64f*t)*2.1f;
            float pitch=-12+21*y + Mathf.Sin(.78f*t)*1.1f;
            if(page!=0)yaw+=5;
            pitch-=focus*(row-2)*1.4f;
            observer.pan.localRotation=Quaternion.Slerp(observer.pan.localRotation,Quaternion.Euler(0,yaw,0),move);
            observer.head.localRotation=Quaternion.Slerp(observer.head.localRotation,Quaternion.Euler(pitch,0,0),move);
            float aperture=.94f+.045f*Mathf.Sin(t*1.68f)-.22f*focus;
            var pupil=observer.pupil;
            pupil.localScale=Vector3.Lerp(pupil.localScale,new Vector3(aperture,aperture,1),1-Mathf.Exp(-dt*14));
            angle=Mathf.Lerp(angle,8*Mathf.Sin(t*.53f)+page*23+row*6,move);
            observer.bezel.localRotation=Quaternion.Euler(0,0,angle);
        }
    }
}
