using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

namespace Lab
{
    public class Manipulator : MonoBehaviour
    {
        public LabHUD hud;
        Rigidbody held;
        PlayerController player;
        [System.NonSerialized] public bool scanning;
        public Rigidbody Held=>held;
        bool pushing, cancelled;
        const string Heavy = "ЛКМ — толкать  ·  удерживайте";
        void Awake() => player = GetComponentInParent<PlayerController>();
        public void Drop()
        {
            held = null;
            pushing = false;
        }
        public void Aim(InputAction attack, InputAction use)
        {
            hud.prompt = ReadInput(attack,use);
            if(held && !held.TryGetComponent<PowerCell>(out _))hud.Track(held);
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
                if(held.TryGetComponent<PowerCell>(out var battery) && battery.Target(transform,out var socket)){
                    if(use.WasPressedThisFrame()){socket.Insert(battery);if(battery.dock)Drop();return "";}
                    if(!click)return "[E] "+socket.Hint;
                }
                if (click || use.WasPressedThisFrame())
                {
                    if (!click) held.AddForce(transform.forward * 5, ForceMode.VelocityChange);
                    Drop();
                    return "";
                }
                return "ЛКМ — отпустить     E — бросить";
            }
            var mark=Inscription.Aim(transform);
            if(mark){
                if(use.WasPressedThisFrame())player.Inspect(mark);
                return "[E] Осмотреть";
            }
            if (!Physics.Raycast(transform.position,transform.forward,out var hit,4,
                Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)) return "";
            var body = hit.rigidbody;
            if(hit.distance<=3 && body && body.TryGetComponent<PowerCell>(out var cell) && (click||use.WasPressedThisFrame())){
                Carry(cell);return "";
            }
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
            }
            if(body.TryGetComponent<PowerCell>(out _))return hit.distance<=3?"[E] Взять батарею":"";
            return (heavy ? Heavy : "ЛКМ — взять") + (message.Length > 0 ? "    " + message : "");
        }
        public void Carry(PowerCell cell)
        {
            held=cell.Release();
            pushing=false;
            hud.idle.Progress();
        }
        void FixedUpdate()
        {
            if (!held || held.isKinematic) { Drop(); return; }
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
            Vector3 carry = held.TryGetComponent<PowerCell>(out _) ? transform.forward*1.36f-transform.up*.48f+transform.right*.55f : transform.forward * 2.05f;
            // Keep the lower front edge clear of the incline during ascent.
            if (Physics.Raycast(transform.position + carry + up, -up, out var ground, 3,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) &&
                !ground.rigidbody && Vector3.Dot(ground.normal,up) > .65f &&
                Vector3.Dot(ground.normal,up) < .98f)
                carry += up * Mathf.Max(0, 2.02f-ground.distance);
            Vector3 delta = carry - offset;
            held.linearVelocity = Vector3.ClampMagnitude(delta * 12,10);
        }
    }
}
