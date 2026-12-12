using UnityEngine;
using UnityEngine.InputSystem;
namespace Lab
{
    public class Lidar : Interactable
    {
        public PlayerController player;
        public Door door;
        public GameObject gate,indicator,writing;
        public Transform secret;
        public ParticleSystem points;
        public TMPro.TMP_Text hud;
        public Material black;
        public Vector3[] glyph;
        public bool dark,seen,solved;
        public int pulses;
        float cooldown,last;
        Renderer[] surfaces;
        Material[][] original;
        Light[] lamps;
        float[] powers;
        ParticleSystem.Particle[] buffer=new ParticleSystem.Particle[20000];
        public override string Hint=>dark?"Включить свет":"";
        System.Collections.IEnumerator Start(){
            Narrator.Say("enter");writing.SetActive(false);
            yield return new WaitForSeconds(2.2f);
            lamps=FindObjectsByType<Light>(FindObjectsSortMode.None);powers=new float[lamps.Length];
            for(int i=0;i<lamps.Length;i++){powers[i]=lamps[i].intensity;lamps[i].enabled=false;}
            surfaces=FindObjectsByType<Renderer>(FindObjectsSortMode.None);
            original=new Material[surfaces.Length][];
            for(int i=0;i<surfaces.Length;i++){
                var r=surfaces[i];
                if(!r||r.transform.IsChildOf(player.transform)||r.gameObject==indicator||r.gameObject==points.gameObject)continue;
                original[i]=r.sharedMaterials;
                var m=r.sharedMaterials;for(int j=0;j<m.Length;j++)m[j]=black;r.sharedMaterials=m;
            }
            RenderSettings.fog=false;dark=player.hand.scanning=true;
            hud.text="ЛКМ   /   СКАНИРОВАТЬ        d = c·t / 2";
            Narrator.Say("lights_out");
        }
        void Update(){
            if(!dark||Time.timeScale==0||Mouse.current==null)return;
            cooldown-=Time.deltaTime;
            if(Mouse.current.leftButton.isPressed&&cooldown<=0){
                Scan(Time.time-last>.55f?200:120);last=Time.time;cooldown=.4f;}
        }
        void Dot(Vector3 p,Color c,float size){
            var e=new ParticleSystem.EmitParams{position=p,startColor=c,startSize=size,startLifetime=7,velocity=Vector3.zero};
            points.Emit(e,1);
        }
        public void Scan(int rays){
            if(!dark)return;
            pulses++;Sfx.Play("scan");
            var t=player.view;bool message=false;
            for(int i=0;i<rays;i++){
                Vector2 offset=Random.insideUnitCircle*.466f;
                var d=t.TransformDirection(new Vector3(offset.x,offset.y,1).normalized);
                if(!Physics.Raycast(t.position,d,out var h,26,~0,QueryTriggerInteraction.Ignore))continue;
                if(h.collider.gameObject.layer==6){message=true;continue;}
                Dot(h.point-d*.026f,Color.Lerp(new(0,1,1),new(.04f,.23f,1),h.distance/14),.025f+h.distance*.003f);
            }
            if(message){
                if(!seen){
                    int n=points.GetParticles(buffer);
                    for(int i=0;i<n;i++)buffer[i].startColor=new Color(0,.17f,.26f);
                    points.SetParticles(buffer,n);
                    seen=true;Sfx.Play("secret");player.Shake();}
                foreach(var at in glyph)Dot(secret.TransformPoint(at),Color.red,.048f);
            }
        }
        public override void Use(bool pressed){
            if(!pressed||!dark)return;
            solved=true;dark=player.hand.scanning=false;hud.text="";Narrator.Say("lights_on");Sfx.Play("switch");
            for(int i=0;i<surfaces.Length;i++)if(surfaces[i]&&original[i]!=null)surfaces[i].sharedMaterials=original[i];
            RenderSettings.fog=true;writing.SetActive(true);door.Open();gate.SetActive(true);
            indicator.SetActive(false);StartCoroutine(Restore());
        }
        System.Collections.IEnumerator Restore(){
            for(int i=0;i<lamps.Length;i++){
                var light=lamps[i];if(!light)continue;light.enabled=true;
                for(float t=0;t<1;t+=Time.deltaTime*5){light.intensity=powers[i]*t;yield return null;}
                light.intensity=powers[i];}
        }
    }
}
