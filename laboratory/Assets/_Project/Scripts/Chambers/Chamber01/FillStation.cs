using UnityEngine;

namespace Lab
{
    public class FillStation : MonoBehaviour
    {
        public Transform wheel, coupling;
        public WaterCube docked;
        WaterCube released;
        Vector3 home;

        void Awake() => home = coupling.position;

        void OnTriggerStay(Collider other)
        {
            if (docked || !other.TryGetComponent<WaterCube>(out var cube) || cube == released) return;
            Vector3 delta = cube.transform.position - transform.position;
            if (Mathf.Abs(delta.y) > .15f || new Vector2(delta.x,delta.z).magnitude > .52f ||
                Mathf.Abs(cube.body.linearVelocity.y) > .5f) return;
            docked = cube;
            cube.station = this;
            cube.body.isKinematic = true;
            cube.body.position = transform.position;
            cube.body.rotation = transform.rotation;
        }

        void OnTriggerExit(Collider other)
        {
            if (released && other.gameObject == released.gameObject) released = null;
        }

        void Update()
        {
            coupling.position = Vector3.MoveTowards(coupling.position,
                home + Vector3.down * (docked ? .05f : 0), .35f * Time.deltaTime);
        }

        public void Release()
        {
            released = docked;
            docked.station = null;
            docked.body.isKinematic = false;
            docked = null;
        }

        public void Fill()
        {
            if (!docked || docked.fill >= 1) return;
            wheel.Rotate(Vector3.up, 150 * Time.deltaTime);
            docked.SetFill(docked.fill + .1f * Time.deltaTime);
        }
    }
}
