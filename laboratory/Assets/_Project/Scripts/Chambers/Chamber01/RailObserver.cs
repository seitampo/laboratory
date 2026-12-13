using UnityEngine;

namespace Lab
{
    // The gantry, gimbal and focusing group move at different speeds.
    public sealed class RailObserver : MonoBehaviour
    {
        public Transform target, trolley, pan, head, lens, pupil, bezel;
        public Light pool;
        Transform subject;
        float until, speed, aperture=1, ringAngle, lastLook, lockTime;
        float intro;

        public void Focus(Transform item,float duration)
        {
            subject=item;
            until=Time.time+duration;
            lockTime=Time.time;
        }

        void Start()
        {
            intro=Time.time;
            lockTime=Time.time+.4f;
        }

        void LateUpdate()
        {
            if(!target || Time.deltaTime<=0)return;
            bool inspect=subject && Time.time<until && subject.gameObject.activeInHierarchy;
            Vector3 point=inspect?subject.position+Vector3.up*.52f:target.position;
            float dt=Time.deltaTime;
            float age=Time.time-intro;
            var pos=trolley.localPosition;
            float x=Mathf.Clamp(transform.InverseTransformPoint(point).x*.33f,-1.47f,1.47f);
            pos.x=Mathf.SmoothDamp(pos.x,age<.52f?1.43f:x,ref speed,.44f,2.8f,dt);
            trolley.localPosition=pos;

            var gaze=point-head.position;
            float yaw=Mathf.Atan2(-gaze.x,-gaze.z)*Mathf.Rad2Deg;
            float pitch=Mathf.Atan2(gaze.y,new Vector2(gaze.x,gaze.z).magnitude)*Mathf.Rad2Deg;
            if(age<.43f){yaw=-39;pitch=-24;}
            pan.localRotation=Quaternion.RotateTowards(pan.localRotation,Quaternion.Euler(0,yaw,0),dt*132);
            head.localRotation=Quaternion.RotateTowards(head.localRotation,Quaternion.Euler(Mathf.Clamp(pitch,-86,54),0,0),dt*105);

            // A moving iris makes a change in attention readable even from the balcony.
            float angle=Vector3.Angle(-head.forward,gaze);
            if(angle<4 && lastLook>=4)lockTime=Time.time;
            lastLook=angle;
            float iris=inspect ? .54f:Mathf.Lerp(.82f,1.07f,Mathf.InverseLerp(2,13,gaze.magnitude));
            if(Time.time-lockTime<.25f)iris=.52f;
            aperture=Mathf.MoveTowards(aperture,iris+.024f*Mathf.Sin(Time.time*2.2f),dt*2.5f);
            pupil.localScale=new Vector3(aperture,aperture,1);
            ringAngle=Mathf.Lerp(ringAngle,(1-aperture)*66,1-Mathf.Exp(-dt*12));
            bezel.localRotation=Quaternion.Euler(0,0,ringAngle);

            // Keep the soft spill below the player's line of sight.
            var aim=inspect?point:point+Vector3.down*1.42f;
            var lightDir=aim-pool.transform.position;
            pool.transform.rotation=Quaternion.RotateTowards(pool.transform.rotation,
                Quaternion.LookRotation(lightDir),dt*130);
            pool.spotAngle=Mathf.Clamp(2*Mathf.Atan2(1.24f,lightDir.magnitude)*Mathf.Rad2Deg,7,34);
            pool.innerSpotAngle=pool.spotAngle*.33f;
            pool.intensity=Mathf.Min(36,lightDir.sqrMagnitude*.32f);
        }
    }
}
