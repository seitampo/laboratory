using UnityEngine;
using System.Collections;

namespace Lab
{
    public class FillStation : MonoBehaviour
    {
        public Transform wheel, coupling;
        public WaterCube docked;
        public Transform[] tips;
        public TMPro.TMP_Text gauge;
        public Transform viewer;
        public ParticleSystem spray;
        public Transform carriage, waterLine;
        public int capacity=800;
        public Chamber01 lesson;
        public bool moving;
        public float Limit => capacity/1000f;
        Vector3 home;
        int filling, shown=-2;
        bool inTransit;
        void Awake() => home = coupling.position;

        void FixedUpdate()
        {
            if(!lesson || moving || docked || lesson.busy || !lesson.slab.gameObject.activeSelf)return;
            var cube=lesson.cube;
            if(lesson.player.hand.Held!=cube.body)return;
            var d=cube.body.position-transform.position;
            // The handwheel projects 35 cm beyond the dock. Capture before it blocks the cube.
            if(d.y>=-.1f && d.y<1.68f && d.x*d.x+d.z*d.z<1.09f*1.09f)Dock(cube);
        }

        void OnTriggerStay(Collider other)
        {
            if (!lesson || lesson.busy || !lesson.slab.gameObject.activeSelf || moving || docked || !other.TryGetComponent<WaterCube>(out var cube) || cube.station || cube.body.isKinematic) return;
            var delta=cube.transform.position-transform.position;
            if(delta.y<-.12f || delta.y>.45f || new Vector2(delta.x,delta.z).magnitude>.63f)return;
            Dock(cube);
        }

        public void Dock(WaterCube cube)
        {
            lesson.player.hand.Drop();
            // The impact monitor takes over from carry telemetry at the dock.
            lesson.player.hand.hud.Track(null);
            lesson.player.hand.hud.idle.Progress();
            lesson.observer.Focus(cube.transform,1.15f);
            cube.body.linearVelocity=Vector3.zero;
            cube.body.isKinematic=true;
            docked=cube;
            cube.station=this;
            cube.body.position=transform.position+Vector3.up*.065f;
            cube.body.rotation=transform.rotation;
            Sfx.Play("lock");
            Narrator.Say("vo_c1_station");
        }

        void Update()
        {
            var previous=coupling.position;
            coupling.position=Vector3.MoveTowards(previous,home+Vector3.down*(docked && !moving ? .055f : 0),.5f*Time.deltaTime);
            foreach(var tip in tips)tip.position+=coupling.position-previous;
            if(spray.isPlaying && Time.frameCount>filling+1)spray.Stop();
            // An absent load and a docked empty one have different readings.
            int value=docked?Mathf.RoundToInt(docked.fill*1000):-1;
            if(shown==value && moving==inTransit)return;
            shown=value;
            inTransit=moving;
            int litres=Mathf.Max(0,value);
            gauge.text=moving?"СБРОС":docked?$"{litres} л  /  {docked.body.mass:F0} кг":$"{capacity} л";
            if(waterLine){
                var scale=waterLine.localScale;
                scale.y=Mathf.Max(.01f,1f-(float)litres/capacity);
                waterLine.localScale=scale;
            }
        }

        public void Release()
        {
            if(!docked||moving)return;
            moving=true;
            lesson.Observe(this);
            Narrator.Say("vo_c1_drop");
            StartCoroutine(Transfer(docked));
        }

        IEnumerator Transfer(WaterCube cube)
        {
            Sfx.Play("transfer");
            var start=carriage.position;
            var end=lesson.slab.transform.position;
            end.y=start.y;
            yield return new WaitForSeconds(.2f);
            for(float t=0;t<1;t+=Time.deltaTime/1.35f){
                carriage.position=Vector3.Lerp(start,end,Mathf.SmoothStep(0,1,t));
                cube.body.position=carriage.position+Vector3.up*.065f;
                yield return null;
            }
            carriage.position=end;
            cube.body.position=end+Vector3.up*.065f;
            yield return new WaitForSeconds(.28f);
            docked=null;
            cube.station=null;
            cube.body.isKinematic=false;
            cube.body.linearVelocity=Vector3.zero;
            cube.body.WakeUp();
            for(float t=0;t<1;t+=Time.deltaTime/.86f){
                carriage.position=Vector3.Lerp(end,start,Mathf.SmoothStep(0,1,t));
                yield return null;
            }
            carriage.position=start;
            // Keep recall locked until the longest drop has actually landed.
            float until=Time.time+.6f;
            while(cube.gameObject.activeSelf && cube.body.position.y>.09f && Time.time<until)
                yield return null;
            moving=false;
            lesson.busy=false;
        }

        public void Fill()
        {
            if(moving||!docked||docked.fill>=Limit)return;
            filling=Time.frameCount;
            if(!spray.isPlaying){spray.Play();Sfx.Play("water");Narrator.Say("vo_c1_physics");}
            wheel.Rotate(Vector3.forward,150*Time.deltaTime,Space.Self);
            docked.SetFill(Mathf.Min(Limit,docked.fill+.2f*Time.deltaTime));
            if(docked.fill>=Limit)Narrator.Say("vo_c1_tank_empty");
        }
    }
}
