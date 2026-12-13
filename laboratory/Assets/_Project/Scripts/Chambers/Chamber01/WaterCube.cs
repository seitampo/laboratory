using UnityEngine;

namespace Lab
{
    public class WaterCube : Interactable
    {
        public Rigidbody body;
        public Transform water;
        public TMPro.TMP_Text label;
        [Range(0,1)] public float fill;
        public FillStation station;
        Vector3 fullScale;
        int visibleFrame;
        Vector3 start;
        Quaternion orientation;
        void Start() { start = body.position; orientation = body.rotation; }
        void FixedUpdate()
        {
            if (body.position.y >= -10) return;
            var lesson = FindAnyObjectByType<Chamber01>();
            if (lesson && lesson.slab && !lesson.slab.gameObject.activeSelf) { gameObject.SetActive(false); return; }
            if (station) station.Release();
            body.position = start;
            body.rotation = orientation;
            body.linearVelocity = body.angularVelocity = Vector3.zero;
            SetFill(0);
        }

        void Awake()
        {
            fullScale = water.localScale;
            fullScale.y *= .64f / water.GetComponent<Renderer>().bounds.size.y;
            SetFill(fill);
        }

        public void SetFill(float value)
        {
            fill = Mathf.Clamp01(value);
            body.mass = 20 + 1000 * fill;
            water.localScale = Vector3.Scale(fullScale, new Vector3(1,fill,1));
            water.gameObject.SetActive(fill > 0);
            label.text = $"m = {body.mass:F0} кг";
        }

        public void ShowMass(Transform camera)
        {
            visibleFrame = Time.frameCount;
            label.transform.rotation = camera.rotation;
        }

        void LateUpdate() => label.gameObject.SetActive(visibleFrame == Time.frameCount);
        public override string Hint => station ? (station.moving ? "" : "Сбросить груз") : fill > 0 && Mathf.Abs(transform.position.y) < .25f ? "Слить воду" : "";
        public override void Use(bool pressed)
        {
            if (!pressed) return;
            if (station) station.Release();
            else if (Mathf.Abs(transform.position.y) < .25f) SetFill(0);
        }
    }
}
