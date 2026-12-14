using UnityEngine;
using UnityEngine.InputSystem;

namespace Lab
{
    [RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
    public class PlayerController : MonoBehaviour
    {
        public Vector3 gravityDir = Vector3.down;
        public Transform view;
        public Manipulator hand;
        public bool climbing;
        public float ladderTop;
        public event System.Action respawned;
        float turnTime;
        Quaternion turnStart,turnEnd;
        public bool preserveAir;
        [System.NonSerialized] public float gravityScale=1;
        Camera lens;
        Inscription reading;
        Quaternion restingView;
        float zoom, normalFov;
        bool leavingMark;
        public bool Inspecting=>zoom>0 || reading;
        public void Inspect(Inscription mark)
        {
            if(modal||inFlight||turnTime>0||Inspecting)return;
            reading=mark;
            restingView=view.localRotation;
            normalFov=lens.fieldOfView;
            move=Vector2.zero;jump=false;pendingYaw=0;
            hand.hud.ring.enabled=false;
            hand.hud.idle.Progress();
            mark.Inspect();
        }

        void EndInspection()
        {
            if(!Inspecting)return;
            view.localRotation=restingView;
            lens.fieldOfView=normalFov;
            hand.hud.ring.enabled=true;
            hand.hud.prompt="";
            zoom=0;reading=null;leavingMark=false;
        }

        void ReadMark()
        {
            if(!reading || !reading.isActiveAndEnabled || input["Interact"].WasPressedThisFrame() ||
                Keyboard.current?.escapeKey.wasPressedThisFrame==true ||
                Mouse.current?.rightButton.wasPressedThisFrame==true ||
                (reading.transform.position-view.position).sqrMagnitude>15)leavingMark=true;
            if(!reading || (leavingMark && zoom<=Time.deltaTime*5)){EndInspection();return;}
            zoom=Mathf.MoveTowards(zoom,leavingMark?0:1,Time.deltaTime*4.2f);
            float t=Mathf.SmoothStep(0,1,zoom);
            var aim=transform.InverseTransformDirection(reading.transform.position-view.position);
            var up=Mathf.Abs(aim.normalized.y)>.995f?restingView*Vector3.up:Vector3.up;
            view.localRotation=Quaternion.Slerp(restingView,Quaternion.LookRotation(aim,up),t);
            float span=reading.transform.lossyScale.x*reading.size.x;
            float fit=2*Mathf.Atan2(span*.66f,lens.aspect*aim.magnitude)*Mathf.Rad2Deg;
            lens.fieldOfView=Mathf.Lerp(normalFov,Mathf.Clamp(fit,normalFov*.63f,normalFov*.94f),t);
            hand.hud.prompt="[E] Закончить осмотр";
        }
        [System.NonSerialized] public bool fallingThrough;
        [System.NonSerialized] public bool modal, inFlight;
        public void TurnGravity(Vector3 direction)
        {
            turnStart=body.rotation;
            gravityDir=direction.normalized;
            Vector3 oldUp=turnStart*Vector3.up;
            var turn=Vector3.Dot(oldUp,-gravityDir)<-.999f ?
                Quaternion.AngleAxis(180,turnStart*Vector3.forward) : Quaternion.FromToRotation(oldUp,-gravityDir);
            turnEnd=turn*turnStart;
            turnTime=.3f;
        }
        public float sensitivity = .12f;
        public ScreenFader fader;
        public CameraShake feedback;
        Rigidbody body;
        InputActionMap input;
        Vector2 move;
        Vector3 spawn;
        Quaternion facing;
        float pitch, shake, pendingYaw;
        public void Look(Vector2 delta)
        {
            pendingYaw += delta.x;
            pitch = Mathf.Clamp(pitch - delta.y, -85, 85);
            view.localRotation = Quaternion.Euler(pitch,0,0);
        }
        SurfaceDetector surface;
        bool jump, sprint, paused;

        void Awake()
        {
            lens=view.GetComponent<Camera>();
            surface=GetComponent<SurfaceDetector>();
            body = GetComponent<Rigidbody>();
            body.freezeRotation = true;
            body.useGravity = false;
            input = InputSystem.actions.FindActionMap("Player", true);
            input.Enable();
            SavePose(transform);
            sensitivity=LabMenu.Sensitivity;
            var template=Resources.Load<LabMenu>("PauseMenu");
            if(template){menu=Instantiate(template);menu.player=this;}
            Pause(false);
        }

        public void SavePose(Transform point)
        {
            spawn = point.position;
            facing = point.rotation;
        }

        public void Respawn()
        {
            EndInspection();
            hand.Drop();
            GetComponent<LevelLoader>().stats.retries++;
            climbing = false;
            body.linearVelocity = Vector3.zero;
            body.position = spawn;
            body.rotation = facing;
            gravityDir = -(facing * Vector3.up);
            turnTime = pitch = pendingYaw = 0;
            respawned?.Invoke();
            view.localRotation = Quaternion.identity;
        }

        public LabMenu menu;
        public void Pause(bool value)
        {
            paused = value;
            hand.hud.pause.transform.parent.gameObject.SetActive(false);
            if(menu)
            {
                if(value)menu.Show(0);else menu.panel.SetActive(false);
                if(hand.hud.TryGetComponent<Canvas>(out var canvas))canvas.enabled=!value;
            }
            Time.timeScale = value ? 0 : 1;
            Cursor.lockState = value ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = value;
        }

        void OnDisable()
        {
            Time.timeScale = 1;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void Shake() => feedback.Pulse();

        void Update()
        {
            if(Inspecting){ReadMark();return;}
            if(modal){move=Vector2.zero;jump=false;return;}
            if (menu && menu.Loading) return;
            if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
            {
                if (paused && menu && menu.InSubmenu) menu.Back();
                else Pause(!paused);
            }
            if (paused) return;
            Vector2 look = input["Look"].ReadValue<Vector2>() * sensitivity;
            Look(look);
            shake = Mathf.Max(0, shake - Time.deltaTime);
            view.localPosition = Vector3.up * 1.65f + feedback.Offset();
            move = input["Move"].ReadValue<Vector2>();
            sprint = input["Sprint"].IsPressed();
            jump |= input["Jump"].WasPressedThisFrame();
            if(surface && surface.phase!=SurfaceDetector.Phase.Walk){
                hand.hud.prompt=surface.phase==SurfaceDetector.Phase.Adhesive?
                    "A / D  Сместиться       Пробел  Отцепиться":"";
                return;
            }
            hand.Aim(input["Attack"], input["Interact"]);
        }

        void FixedUpdate()
        {
            if(body.isKinematic)return;
            if(inFlight){body.AddForce(gravityDir*9.81f,ForceMode.Acceleration);return;}
            if (body.position.y < -10 && !fallingThrough) { Respawn(); return; }
            Vector3 up = -gravityDir.normalized;
            if(turnTime>0)
            {
                turnTime=Mathf.Max(0,turnTime-Time.fixedDeltaTime);
                body.MoveRotation(Quaternion.Slerp(turnStart,turnEnd,1-turnTime/.3f));
                body.AddForce(gravityDir*9.81f,ForceMode.Acceleration);
                return;
            }
            Quaternion aligned = Quaternion.FromToRotation(body.rotation * Vector3.up, up) * body.rotation;
            Vector3 forward = Quaternion.AngleAxis(pendingYaw, up) * (aligned * Vector3.forward);
            pendingYaw = 0;
            Quaternion aim = Quaternion.LookRotation(Vector3.ProjectOnPlane(forward,up),up);
            body.MoveRotation(aim);
            Vector3 walk = aim * new Vector3(move.x,0,move.y) * (sprint ? 7 : 4.5f);
            if(surface && surface.Step(body,walk,jump)){jump=false;return;}
            if (climbing)
            {
                body.linearVelocity = transform.right * move.x * 3 + up * move.y * 3;
            }
            else
            {
                float vertical = Vector3.Dot(body.linearVelocity, up);
                bool grounded = Physics.SphereCast(body.position + up * .43f, .29f, -up,
                    out var floor, .255f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                    && Vector3.Dot(floor.normal,up) > .63f;
                if (grounded && vertical < 3.3f)
                {
                    var slope = Vector3.ProjectOnPlane(walk, floor.normal);
                    body.linearVelocity = slope.normalized * walk.magnitude +
                        (jump ? up * Mathf.Sqrt(2 * 9.81f * 1.2f) : -floor.normal * .6f);
                }
                else if(preserveAir)
                {
                    if(move.sqrMagnitude>.01f) body.linearVelocity=Vector3.MoveTowards(body.linearVelocity,walk+up*vertical,Time.fixedDeltaTime*6);
                }
                else body.linearVelocity = Vector3.ProjectOnPlane(walk, up) + up * vertical;
                body.AddForce(-up * (9.81f*gravityScale), ForceMode.Acceleration);
            }
            jump = false;
        }

    }
}
