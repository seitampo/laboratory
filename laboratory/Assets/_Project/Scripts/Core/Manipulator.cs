using UnityEngine;
using UnityEngine.InputSystem;

namespace Lab
{
    public class Manipulator : MonoBehaviour
    {
        public Transform emitter;
        public LineRenderer beam;
        Rigidbody held;
        Grabbable grab;
        PlayerController player;

        void Awake() => player = GetComponentInParent<PlayerController>();
        string hint;

        public void Drop()
        {
            held = null;
            beam.enabled = false;
        }

        public void Aim(bool click, InputAction use)
        {
            hint = "";
            bool hit = Physics.Raycast(transform.position, transform.forward, out var info, 4,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            if (hit && info.rigidbody && info.rigidbody.TryGetComponent<WaterCube>(out var cube))
                cube.ShowMass(transform);
            if (held && held.isKinematic) Drop();
            if (held)
            {
                if (click || Mouse.current?.rightButton.wasPressedThisFrame == true) Drop();
                else if (use.WasPressedThisFrame())
                {
                    if (held.mass <= grab.maxLiftMass)
                        held.AddForce(transform.forward * 8, ForceMode.Impulse);
                    Drop();
                }
                return;
            }
            if (!hit) return;
            if (click && info.rigidbody && !info.rigidbody.isKinematic &&
                info.rigidbody.TryGetComponent(out grab))
            {
                held = info.rigidbody;
                beam.enabled = true;
                return;
            }
            var target = info.collider.GetComponentInParent<Interactable>();
            if (target && info.distance <= 3 && !string.IsNullOrEmpty(target.Hint))
            {
                hint = "[E] " + target.Hint;
                if (use.IsPressed()) target.Use(use.WasPressedThisFrame());
            }
        }

        void FixedUpdate()
        {
            if (!held || held.isKinematic) return;
            Vector3 target = transform.position + transform.forward * 2.2f;
            if (held.mass > grab.maxLiftMass)
            {
                target = transform.position + Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized * 2.2f;
                target.y = held.worldCenterOfMass.y;
            }
            else if (player.climbing)
            {
                // Bring the load around the lip before moving it over the deck.
                target = transform.position + Vector3.right * 1.1f + Vector3.up * .6f;
                if (held.worldCenterOfMass.y > player.ladderTop + .65f)
                    target = transform.position + Vector3.up * .65f + Vector3.forward * 2;
            }
            Vector3 delta = target - held.worldCenterOfMass;
            if (delta.magnitude > 4.5f) { Drop(); return; }
            if (held.mass > grab.maxLiftMass)
            {
                if (held.linearVelocity.y < -.4f || Mathf.Abs(transform.position.y - held.position.y) > 3) { Drop(); return; }
                var planar = Vector3.ProjectOnPlane(delta, Vector3.up);
                var speed = Vector3.ClampMagnitude(planar * 4, 1.35f / (1 + held.mass / 1000));
                held.linearVelocity = speed + Vector3.up * held.linearVelocity.y;
            }
            else
            {
                var speed = Vector3.ClampMagnitude(delta * 11, 10);
                held.linearVelocity = Vector3.Lerp(held.linearVelocity, speed, 450 * Time.fixedDeltaTime / held.mass);
            }
        }

        void LateUpdate()
        {
            if (!held) { Drop(); return; }
            beam.SetPosition(0, emitter.position);
            beam.SetPosition(1, held.worldCenterOfMass);
        }

        void OnGUI()
        {
            if (Time.timeScale == 0) return;
            float x = Screen.width * .5f, y = Screen.height * .5f;
            GUI.DrawTexture(new Rect(x-2,y-2,4,4), Texture2D.whiteTexture);
            if (hint != "") GUI.Box(new Rect(x-105,y+22,210,26),hint);
        }
    }
}
