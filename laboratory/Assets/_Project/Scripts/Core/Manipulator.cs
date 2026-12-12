using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

namespace Lab
{
    public class Manipulator : MonoBehaviour
    {
        public Transform emitter;
        public LineRenderer beam;
        public LabHUD hud;
        Rigidbody held;
        PlayerController player;
        [System.NonSerialized] public bool scanning;
        public Rigidbody Held=>held;
        bool pushing, cancelled;
        const string Heavy = "Слишком тяжело: можно только толкать  ·  Удерживайте ЛКМ";
        void Awake() => player = GetComponentInParent<PlayerController>();
        public void Drop()
        {
            held = null;
            beam.enabled = pushing = false;
        }
        public void Aim(InputAction attack, InputAction use)
        {
            hud.prompt = ReadInput(attack,use);
            if(held)hud.Track(held);
        }
        string ReadInput(InputAction attack, InputAction use)
        {
            bool click = !scanning && attack.WasPressedThisFrame();
            if (!attack.IsPressed()) cancelled = false;
            if (Mouse.current?.rightButton.wasPressedThisFrame == true)
            {
                cancelled = true;
                Drop();
                return "";
            }
            if (held && (held.isKinematic || (pushing && !attack.IsPressed()))) Drop();
            if (held)
            {
                if (pushing) return Heavy;
                if (click || use.WasPressedThisFrame())
                {
                    if (!click) held.AddForce(transform.forward * 5, ForceMode.VelocityChange);
                    Drop();
                    return "";
                }
                return "ЛКМ / ПКМ — отпустить   ·   E — бросить";
            }
            if (!Physics.Raycast(transform.position,transform.forward,out var hit,4,
                Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)) return "";
            var body = hit.rigidbody;
            if (body && body.TryGetComponent<WaterCube>(out var cube)) cube.ShowMass(transform);
            string message = "";
            var target = hit.collider.GetComponentInParent<Interactable>();
            if (target && hit.distance <= 3 && !string.IsNullOrEmpty(target.Hint))
            {
                message = "[E] " + target.Hint;
                if (use.IsPressed()) { target.Use(use.WasPressedThisFrame()); return message; }
            }
            if (!body || body.isKinematic || !body.TryGetComponent<Grabbable>(out var grab)) return message;
            bool heavy = body.mass > grab.maxLiftMass;
            if (!cancelled && (heavy ? attack.IsPressed() : click))
            {
                held = body;
                hud.idle.Progress(); Sfx.Play("grab");
                pushing = heavy;
                beam.enabled = true;
            }
            return (heavy ? Heavy : "ЛКМ — взять") + (message.Length > 0 ? "    " + message : "");
        }
        void FixedUpdate()
        {
            if (!held || held.isKinematic) return;
            Vector3 offset = held.worldCenterOfMass - transform.position;
            if (offset.sqrMagnitude > 25) { Drop(); return; }
            var up = -player.gravityDir.normalized;
            if (pushing)
            {
                float vertical = Vector3.Dot(held.linearVelocity,up);
                if (vertical < -1.3f) { Drop(); return; }
                held.linearVelocity = Vector3.ProjectOnPlane(transform.forward,up).normalized * 1.75f + up * vertical;
                return;
            }
            Vector3 carry = transform.forward * 2.05f;
            // Keep the lower front edge clear of the incline during ascent.
            if (Physics.Raycast(transform.position + carry + up, -up, out var ground, 3,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) &&
                !ground.rigidbody && Vector3.Dot(ground.normal,up) > .65f &&
                Vector3.Dot(ground.normal,up) < .98f)
                carry += up * Mathf.Max(0, 2.02f-ground.distance);
            Vector3 delta = carry - offset;
            held.linearVelocity = Vector3.ClampMagnitude(delta * 12,10);
        }
        void LateUpdate()
        {
            if (!held || held.isKinematic) { Drop(); return; }
            beam.SetPosition(0,emitter.position);
            beam.SetPosition(1,held.worldCenterOfMass);
        }
    }
}
