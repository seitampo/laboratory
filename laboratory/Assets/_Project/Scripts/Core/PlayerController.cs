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
        public float sensitivity = .12f;
        public ScreenFader fader;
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
        bool jump, sprint, paused;

        void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.freezeRotation = true;
            body.useGravity = false;
            input = InputSystem.actions.FindActionMap("Player", true);
            input.Enable();
            SavePose(transform);
            Pause(false);
        }

        public void SavePose(Transform point)
        {
            spawn = point.position;
            facing = point.rotation;
        }

        public void Respawn()
        {
            hand.Drop();
            climbing = false;
            body.linearVelocity = Vector3.zero;
            body.position = spawn;
            body.rotation = facing;
            gravityDir = -(facing * Vector3.up);
            pitch = pendingYaw = 0;
            view.localRotation = Quaternion.identity;
        }

        void Pause(bool value)
        {
            paused = value;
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

        public void Shake() => shake = .35f;

        void Update()
        {
            if (Keyboard.current?.escapeKey.wasPressedThisFrame == true) Pause(!paused);
            if (paused) return;
            Vector2 look = input["Look"].ReadValue<Vector2>() * sensitivity;
            Look(look);
            shake = Mathf.Max(0, shake - Time.deltaTime);
            view.localPosition = Vector3.up * 1.65f + Random.insideUnitSphere * (shake * .16f);
            move = input["Move"].ReadValue<Vector2>();
            sprint = input["Sprint"].IsPressed();
            jump |= input["Jump"].WasPressedThisFrame();
            hand.Aim(input["Attack"], input["Interact"]);
        }

        void FixedUpdate()
        {
            if (body.position.y < -10) { Respawn(); return; }
            Vector3 up = -gravityDir.normalized;
            Quaternion aligned = Quaternion.FromToRotation(body.rotation * Vector3.up, up) * body.rotation;
            Vector3 forward = Quaternion.AngleAxis(pendingYaw, up) * (aligned * Vector3.forward);
            pendingYaw = 0;
            Quaternion aim = Quaternion.LookRotation(Vector3.ProjectOnPlane(forward,up),up);
            body.MoveRotation(aim);
            Vector3 walk = aim * new Vector3(move.x,0,move.y) * (sprint ? 7 : 4.5f);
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
                else body.linearVelocity = Vector3.ProjectOnPlane(walk, up) + up * vertical;
                body.AddForce(-up * 9.81f, ForceMode.Acceleration);
            }
            jump = false;
        }

        void OnGUI()
        {
            if (!paused) return;
            GUI.depth = -10;
            float x = Screen.width / 2f - 90, y = Screen.height / 2f;
            if (GUI.Button(new Rect(x,y-50,180,42),"Resume")) Pause(false);
            if (GUI.Button(new Rect(x,y,180,42),"Quit"))
            {
    #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
    #else
                Application.Quit();
    #endif
            }
        }
    }
}
