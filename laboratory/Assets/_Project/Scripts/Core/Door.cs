using UnityEngine;

namespace Lab
{
    public class Door : MonoBehaviour
    {
        public Transform left, right;
        public Renderer lamp;
        public Material red, green;
        Vector3 a, b;
        float distance;
        bool open;

        void Awake()
        {
            a = left.position;
            b = right.position;
            Close(true);
        }

        public void Open() { if (!open) LabAudio.PlayAt("door_open", transform.position + Vector3.up * 1.5f); open = true; lamp.sharedMaterial = green; }
        public void Close(bool fast = false)
        {
            if (open && !fast) LabAudio.PlayAt("door_close", transform.position + Vector3.up * 1.5f);
            open = false;
            lamp.sharedMaterial = red;
            if (fast) Slide(0);
        }

        void Update() => Slide(Mathf.MoveTowards(distance, open ? 1.5f : 0, 2 * Time.deltaTime));

        void Slide(float amount)
        {
            distance = amount;
            Vector3 offset = (a - b).normalized * distance;
            left.position = a + offset;
            right.position = b - offset;
        }
    }
}
