using UnityEngine;
using UnityEngine.InputSystem;
namespace Lab
{
    public class Launcher : Interactable
    {
        public PlayerController player;
        public Rigidbody cube,first,second;
        public Transform arm,pad,shutter,hatch,shieldView;
        public GameObject gate,panel,caption;
        public Renderer contact,target;
        public Material lit;
        public Door door;
        public LineRenderer arc,impact;
        public Material blockedInk,clearInk;
        readonly RaycastHit[] cast=new RaycastHit[12];
        float oldNear,oldSize,oldFar;
        bool oldOrtho;
        public TMPro.TMP_Text readout,display,keys;
        public UnityEngine.UI.Slider angle,speed;
        public ParticleSystem wind;
        public RailObserver observer;
        public bool ready,won,flying,running;
        bool editing,travel,loaded;
        int frame;
        float fov,elapsed;
        Camera cam;
        Vector3 reset,localEye;
        Quaternion look;
        public float Alpha=>angle.value;
        public float Speed=>speed.value*.5f;
        public Vector3 Velocity=>Quaternion.AngleAxis(-Alpha,Vector3.right)*Vector3.forward*Speed;
        public override string Hint=>ready&&!flying&&!travel?"Настроить траекторию":"";
        void Start(){
            reset=cube.position;cam=player.view.GetComponent<Camera>();fov=cam.fieldOfView;
            player.respawned+=EndFlight;Narrator.Say("enter");
            foreach(var cart in new[]{first,second})
                Physics.IgnoreCollision(cart.GetComponent<Collider>(),player.GetComponent<Collider>());
        }
        public void TestRail(bool swap){
            if(ready||running)return;
            running=true;
            StartCoroutine(Rail(swap));
        }
        System.Collections.IEnumerator Rail(bool swap){
            Vector3 a=first.position,b=second.position;
            if(swap){
                LabAudio.PlayAt("transfer",first.position);
                for(float t=0;t<1;t+=Time.deltaTime*1.35f){
                    float u=Mathf.SmoothStep(0,1,t);
                    first.position=Vector3.Lerp(a,b,u)+Vector3.up*(1.38f*Mathf.Sin(u*Mathf.PI));
                    second.position=Vector3.Lerp(b,a,u);
                    yield return null;
                }
                first.position=b;second.position=a;(first,second)=(second,first);
            }else{
                first.isKinematic=second.isKinematic=false;
                first.AddForce(Vector3.right*(first.mass*4.6f),ForceMode.Impulse);
                LabAudio.PlayAt("cart",first.position);
                observer.Focus(second.transform,2);
                for(float t=0;t<2.2f;t+=Time.fixedDeltaTime){
                    yield return new WaitForFixedUpdate();
                    if(second.position.x>=2.57f){ready=true;break;}
                }
                first.isKinematic=second.isKinematic=true;
                if(ready){
                    contact.sharedMaterial=lit;player.hand.hud.idle.Progress();
                    player.hand.hud.idle.message="Низкая дуга проходит под заслонкой. Скорость можно менять отдельно.";
                    Sfx.Play("unlock");
                }else{
                    player.hand.hud.idle.Progress();
                    player.hand.hud.idle.message="Скорость старта одинакова. Какая тележка передаст больше импульса?";
                    yield return new WaitForSeconds(.45f);
                    first.position=a;second.position=b;
                }
            }
            running=false;
        }
        public void Success(){
            if(won||!flying)return;
            won=true;flying=false;cube.isKinematic=true;cube.gameObject.SetActive(false);
            target.sharedMaterial=lit;door.Open();gate.SetActive(true);
            player.hand.hud.idle.Progress();player.hand.hud.idle.message="Платформа выдержит и человека.";
            Narrator.Say("success");
        }
        void Edit(bool value){
            if(value==editing)return;
            if(value){
                localEye=player.view.localPosition;look=player.view.localRotation;player.hand.Drop();
                oldFar=cam.farClipPlane;oldNear=cam.nearClipPlane;oldSize=cam.orthographicSize;oldOrtho=cam.orthographic;
                cam.orthographic=true;cam.nearClipPlane=.3f;cam.farClipPlane=10;
            }
            else{
                player.view.localPosition=localEye;player.view.localRotation=look;
                cam.orthographic=oldOrtho;cam.farClipPlane=oldFar;cam.nearClipPlane=oldNear;cam.orthographicSize=oldSize;
                impact.enabled=arc.enabled=false;
            }
            player.modal=editing=value;frame=Time.frameCount;panel.SetActive(value);caption.SetActive(value);
            player.hand.hud.prompt="";player.hand.hud.ring.enabled=!value;
            Cursor.visible=value;Cursor.lockState=value?CursorLockMode.None:CursorLockMode.Locked;
        }
        public override void Use(bool pressed){if(pressed&&ready&&!travel&&!flying)Edit(true);}
        bool OnPad(Vector3 p){
            var d=p-pad.position;return Mathf.Abs(d.x)<.85f&&Mathf.Abs(d.z)<.82f&&d.y>-.13f&&d.y<.98f;}
        public void Fire(){
            if(!ready||travel||flying||player.Inspecting)return;
            if(won?(!OnPad(player.transform.position)||shutter.position.y<6):!loaded)return;
            Edit(false);player.hand.Drop();Sfx.Play("launch");
            var body=won?player.GetComponent<Rigidbody>():cube;
            if(won){player.GetComponent<Rigidbody>().rotation=Quaternion.identity;player.inFlight=travel=true;cam.fieldOfView=fov+10;wind.Play();player.Shake();}
            else{cube.isKinematic=false;loaded=false;flying=true;}
            observer.Focus(body.transform,1.6f);
            elapsed=0;body.position=pad.position+Vector3.up*(won?.04f:.42f);body.linearVelocity=Velocity;
        }
        void EndFlight(){
            player.inFlight=travel=false;cam.fieldOfView=fov;wind.Stop();player.Shake();
        }
        void FixedUpdate(){
            if(!travel&&!flying){
                if(!won&&!loaded&&player.hand.Held!=cube&&OnPad(cube.position)){
                    loaded=true;cube.isKinematic=true;cube.rotation=Quaternion.identity;cube.position=pad.position+Vector3.up*.42f;
                    player.hand.hud.idle.Progress();
                }
                return;
            }
            elapsed+=Time.fixedDeltaTime;
            if(travel){
                var b=player.GetComponent<Rigidbody>();
                if(elapsed>.35f&&b.linearVelocity.y<=0&&Physics.Raycast(b.position+Vector3.up*.15f,Vector3.down,.33f,~0,QueryTriggerInteraction.Ignore)||elapsed>5)
                    EndFlight();
            }
            if(flying&&(elapsed>2.7f||cube.position.y<-1))ResetCargo();
        }
        public void ResetCargo(){
            if(won)return;
            player.hand.Drop();
            loaded=flying;flying=false;cube.isKinematic=loaded;
            cube.position=loaded?pad.position+Vector3.up*.42f:reset;cube.rotation=Quaternion.identity;
            if(!loaded)cube.linearVelocity=cube.angularVelocity=Vector3.zero;
            if(loaded)Narrator.Say("fail");
        }
        void LateUpdate(){
            if(Time.timeScale==0)return;
            if(ready)hatch.position=Vector3.MoveTowards(hatch.position,new(5.25f,4,-12),Time.deltaTime*3);
            if(won)shutter.position=Vector3.MoveTowards(shutter.position,Vector3.up*8,Time.deltaTime*3.8f);
            var k=Keyboard.current;
            if(!ready||player.Inspecting)return;
            if(editing){
                player.hand.hud.prompt="";
                if(k!=null&&Time.frameCount!=frame&&(k.eKey.wasPressedThisFrame||k.escapeKey.wasPressedThisFrame))Edit(false);
            }
            if(!travel&&!flying&&!editing){
                if(won&&OnPad(player.transform.position))player.hand.hud.prompt="F   /   Перелёт";
                else if(!won&&loaded&&string.IsNullOrEmpty(player.hand.hud.prompt))player.hand.hud.prompt="F   /   Пуск груза";
                else if(!won&&player.hand.Held==cube)player.hand.hud.prompt="ЛКМ   Поставить груз     R   Вернуть";
                else if(!won&&cube.position.z>-6)player.hand.hud.prompt="R   /   Вернуть груз";
            }
            if(k?.fKey.wasPressedThisFrame==true)Fire();
            if(!won&&(k?.rKey.wasPressedThisFrame==true||cube.position.y<-2))ResetCargo();
            float stroke=(travel||flying)?Mathf.Clamp01(elapsed*9)*Mathf.Clamp01((.85f-elapsed)*3):0;
            arm.localRotation=Quaternion.Euler(0,0,-Alpha*stroke);
            float mass=won?70:loaded||flying?cube.mass:0;
            display.text=won?"70 кг":loaded?"15 кг":"ОЖИДАНИЕ";
            readout.text=$"Угол       {Alpha:0}°\nСкорость   {Speed:0.0} м/с\np = {mass*Speed:0} кг·м/с";
            arc.enabled=editing;
            if(!editing)return;
            keys.text=won?"E   Закрыть и встать на платформу":loaded?"E   Закрыть                F   Пуск груза":"E   Закрыть       Платформа пуста";
            if(k?.leftArrowKey.wasPressedThisFrame==true)angle.value--;
            if(k?.rightArrowKey.wasPressedThisFrame==true)angle.value++;
            if(k?.upArrowKey.wasPressedThisFrame==true)speed.value++;
            if(k?.downArrowKey.wasPressedThisFrame==true)speed.value--;
            DrawFlight();
        }

        // Predict the centre of the load with the same fixed step as the rigidbody.
        void DrawFlight(){
            Vector3 half=won?new(.31f,.9f,.31f):Vector3.one*.39f;
            Vector3 point=pad.position+Vector3.up*(won?.94f:.42f),v=Velocity;
            float dt=Time.fixedDeltaTime,peak=point.y;
            arc.positionCount=1;arc.SetPosition(0,point);
            bool onTarget=false;
            for(int i=1;i<=Mathf.CeilToInt(4/dt);i++){
                v+=Physics.gravity*dt;
                float length=v.magnitude*dt;
                int n=Physics.BoxCastNonAlloc(point,half,v.normalized,cast,Quaternion.identity,length,~0,QueryTriggerInteraction.Ignore);
                bool stop=false;
                for(int j=0;j<n;j++){
                    var h=cast[j];
                    if(h.rigidbody==cube||h.collider.transform.IsChildOf(player.transform)||h.distance>length)continue;
                    length=h.distance;stop=true;onTarget=h.collider.gameObject==target.gameObject;
                }
                point+=v.normalized*length;peak=Mathf.Max(peak,point.y);
                arc.positionCount=i+1;arc.SetPosition(i,point);
                if(stop||point.y< -1.25f||point.z>10.86f)break;
            }
            float height=Mathf.Max(Mathf.Max(10.9f/cam.aspect,5.7f),(peak+.88f)/1.28f);
            cam.orthographicSize=height;
            shieldView.localPosition=shutter.position;
            player.view.SetPositionAndRotation(new(36,.293f*height,.53f),Quaternion.Euler(0,-90,0));
            arc.transform.localPosition=Vector3.right*.27f;
            impact.enabled=true;
            impact.sharedMaterial=onTarget?clearInk:blockedInk;
            for(int j=0;j<impact.positionCount;j++){
                float a=j*2*Mathf.PI/impact.positionCount;
                impact.SetPosition(j,point+new Vector3(.48f,.21f*Mathf.Cos(a),.21f*Mathf.Sin(a)));
            }
        }
    }
}
