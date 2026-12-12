using UnityEngine;

namespace Lab
{
    public class WaterCube : Interactable
    {
        public Rigidbody body;
        public Transform water;
        public TextMesh label;
        [Range(0,1)] public float fill;
        public FillStation station;
        Vector3 fullScale;
        int visibleFrame;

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
            label.text = $"m = {body.mass:F0} kg";
        }

        public void ShowMass(Transform camera)
        {
            visibleFrame = Time.frameCount;
            label.transform.rotation = camera.rotation;
        }

        void LateUpdate() => label.gameObject.SetActive(visibleFrame == Time.frameCount);
        public override string Hint => station ? "Отсоединить" : fill > .06f && transform.position.y < .2f ? "Слить воду" : "";
        public override void Use(bool pressed)
        {
            if (!pressed) return;
            if (station) station.Release();
            else if (transform.position.y < .2f) SetFill(0);
        }
    }
}
