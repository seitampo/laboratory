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
        public ScreenFader fader;
        Rigidbody body;
        InputActionMap input;
        Vector2 move;
        Vector3 spawn;
        Quaternion facing;
        float pitch, shake;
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
            pitch = 0;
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
            Vector2 look = input["Look"].ReadValue<Vector2>() * .1f;
            transform.Rotate(0, look.x, 0);
            pitch = Mathf.Clamp(pitch - look.y, -85, 85);
            view.localRotation = Quaternion.Euler(pitch, 0, 0);
            shake = Mathf.Max(0, shake - Time.deltaTime);
            view.localPosition = Vector3.up * 1.65f + Random.insideUnitSphere * (shake * .16f);
            move = input["Move"].ReadValue<Vector2>();
            sprint = input["Sprint"].IsPressed();
            jump |= input["Jump"].WasPressedThisFrame();
            hand.Aim(input["Attack"].WasPressedThisFrame(), input["Interact"]);
        }

        void FixedUpdate()
        {
            Vector3 up = -gravityDir;
            Vector3 walk = (transform.right * move.x + transform.forward * move.y) * (sprint ? 7 : 4.5f);
            if (climbing)
            {
                body.linearVelocity = transform.right * move.x * 3 + up * move.y * 3;
                if (body.position.y >= ladderTop && move.y > 0)
                {
                    body.position += Vector3.forward * 1.7f;
                    body.linearVelocity = Vector3.zero;
                    climbing = false;
                }
            }
            else
            {
                float vertical = Vector3.Dot(body.linearVelocity, up);
                if (jump && Physics.SphereCast(body.position + up * .37f, .32f, gravityDir,
                    out _, .12f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                    vertical = Mathf.Sqrt(2 * 9.81f * 1.2f);
                body.linearVelocity = Vector3.ProjectOnPlane(walk, up) + up * vertical;
                body.AddForce(gravityDir * 9.81f, ForceMode.Acceleration);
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

