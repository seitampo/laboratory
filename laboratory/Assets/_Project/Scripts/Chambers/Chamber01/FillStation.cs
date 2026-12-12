using UnityEngine;

namespace Lab
{
    public class FillStation : MonoBehaviour
    {
        public Transform wheel, coupling;
        public WaterCube docked;
        WaterCube released;
        public Transform[] tips;
        public TMPro.TMP_Text gauge;
        public Transform viewer;
        public ParticleSystem spray;
        Vector3 home;

        void Awake() => home = coupling.position;

        void OnTriggerStay(Collider other)
        {
            if (docked || !other.TryGetComponent<WaterCube>(out var cube) || cube == released) return;
            Vector3 delta = cube.transform.position - transform.position;
            if (Mathf.Abs(delta.y) > .15f || new Vector2(delta.x,delta.z).magnitude > .52f ||
                Mathf.Abs(cube.body.linearVelocity.y) > .5f) return;
            cube.body.linearVelocity = Vector3.zero;
            docked = cube;
            FindFirstObjectByType<IdleHint>()?.Progress();
            FindFirstObjectByType<Observer>()?.Focus(transform);
            cube.station = this;
            cube.body.isKinematic = true;
            cube.body.position = transform.position + Vector3.up * .065f;
            cube.body.rotation = transform.rotation;
        }

        void FixedUpdate()
        {
            // Switching kinematic state can produce an exit/enter pair in place.
            if (released && (released.body.position - transform.position).sqrMagnitude > .85f * .85f)
                released = null;
        }

        void Update()
        {
            var previous = coupling.position;
            coupling.position = Vector3.MoveTowards(coupling.position,
                home + Vector3.down * (docked ? .055f : 0), .35f * Time.deltaTime);
            foreach (var tip in tips) tip.position += coupling.position - previous;
            if (viewer)
            {
                gauge.gameObject.SetActive((viewer.position - transform.position).sqrMagnitude < 25);
                gauge.transform.rotation = viewer.rotation;
            }
            gauge.text = docked ? $"{docked.fill * 100:F0}%   ·   {docked.body.mass:F0} кг" : "Установите куб";
        }

        public void Release()
        {
            if (!docked) return;
            released = docked;
            docked.station = null;
            docked.body.isKinematic = false;
            docked = null;
        }

        public void Fill()
        {
            if (!docked || docked.fill >= 1) return;
            if(!spray.isPlaying){ spray.Play(); Sfx.Play("water"); }
            wheel.Rotate(Vector3.up, 150 * Time.deltaTime);
            docked.SetFill(docked.fill + .15f * Time.deltaTime);
        }
    }
}
