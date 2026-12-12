using UnityEngine;
using UnityEngine.InputSystem;
namespace Lab
{
    public class Launcher : Interactable
    {
        public PlayerController player;
        public Rigidbody cube;
        public Transform arm,pad;
        public GameObject machine,gate;
        public Door door;
        public LineRenderer arc;
        public TMPro.TMP_Text hud,readout;
        public UnityEngine.UI.Slider angle,speed,mass;
        public ParticleSystem wind;
        public bool ready,won,flying;
        bool editing,travel;
        int frame;
        float fov,elapsed;
        Camera cam;
        Vector3 reset;
        public float Alpha=>angle.value;
        public float Speed=>speed.value*.5f;
        public Vector3 Velocity=>Quaternion.AngleAxis(-Alpha,Vector3.right)*Vector3.forward*Speed;
        public override string Hint=>ready?"Настроить полёт":"Сначала толкните тёмный куб";
        void Start(){reset=cube.position;cam=player.view.GetComponentInChildren<Camera>();fov=cam.fieldOfView;Narrator.Say("enter");}
        public void Unlock(){ready=true;machine.SetActive(true);arc.enabled=true;Sfx.Play("unlock");player.hand.hud.idle.Progress();}
        public void Success(){won=true;door.Open();gate.SetActive(true);Narrator.Say("success");}
        void Edit(bool value){
            player.modal=editing=value;frame=Time.frameCount;
            Cursor.visible=value;Cursor.lockState=value?CursorLockMode.None:CursorLockMode.Locked;
        }
        public override void Use(bool pressed){if(pressed&&ready)Edit(true);}
        public bool CloseToPad(Vector3 p){
            var d=p-pad.position;return Mathf.Abs(d.x)<.96f&&Mathf.Abs(d.z)<.96f&&d.y>-.2f&&d.y<1.45f;}
        public void Fire(){
            if(!ready||travel||flying)return;
            if(!won&&!CloseToPad(cube.position)||won&&!CloseToPad(player.transform.position))return;
            Edit(false);player.hand.Drop();Sfx.Play("launch");
            var body=won?player.GetComponent<Rigidbody>():cube;
            if(won){player.inFlight=travel=true;cam.fieldOfView=fov+10;wind.Play();player.Shake();}
            else flying=true;
            elapsed=0;body.position=pad.position+Vector3.up*(won?.04f:.42f);body.linearVelocity=Velocity;
        }
        void FixedUpdate(){
            if(!travel&&!flying)return;
            elapsed+=Time.fixedDeltaTime;
            if(travel){
                var b=player.GetComponent<Rigidbody>();
                if(elapsed>.35f&&b.linearVelocity.y<=0&&Physics.Raycast(b.position+Vector3.up*.15f,Vector3.down,.33f,~0,QueryTriggerInteraction.Ignore)||elapsed>5){
                    player.inFlight=travel=false;cam.fieldOfView=fov;wind.Stop();player.Shake();
                    if(b.position.y<-.5f)Narrator.Say("fail");
                }
            }
            if(flying&&(won||elapsed>4||cube.position.y<-1)){
                flying=false;if(!won)ResetCargo();
            }
        }
        public void ResetCargo(){
            if(won)return;
            player.hand.Drop();cube.position=reset;cube.rotation=Quaternion.identity;
            cube.linearVelocity=cube.angularVelocity=Vector3.zero;flying=false;Narrator.Say("fail");
        }
        void LateUpdate(){
            if(Time.timeScale==0)return;
            var k=Keyboard.current;
            if(!ready){hud.text="E  /  ТОЛКНИТЕ КУБ 100 кг";return;}
            if(editing&&Time.frameCount!=frame&&(k.eKey.wasPressedThisFrame||k.escapeKey.wasPressedThisFrame))Edit(false);
            if(k.fKey.wasPressedThisFrame)Fire();
            if(k.rKey.wasPressedThisFrame||cube.position.y<-2)ResetCargo();
            float stroke=(travel||flying)?Mathf.Clamp01(elapsed*9)*Mathf.Clamp01((.9f-elapsed)*3):0;
            arm.localRotation=Quaternion.Euler(0,0,-Alpha*stroke);
            mass.value=won?70:CloseToPad(cube.position)||flying?cube.mass:0;
            float range=Speed*Speed*Mathf.Sin(2*Alpha*Mathf.Deg2Rad)/9.81f;
            readout.text=$"α   {Alpha:0}°\n\nv   {Speed:0.0} м/с\n\nm   {mass.value:0} кг\n\nR = {range:0.0} м    p = {mass.value*Speed:0}";
            hud.text=editing?"E / ESC   ВЫХОД      F   ПУСК":won?"Встаньте на платформу  /  F — полёт": "ЛКМ — куб на платформу    E — терминал    F — пуск    R — вернуть";
            for(int i=0;i<arc.positionCount;i++){
                float t=i*.04f;
                arc.SetPosition(i,pad.position+Vector3.up*(won?.04f:.42f)+Velocity*t+Physics.gravity*(t*(t+Time.fixedDeltaTime)*.5f));}
        }
    }
}
