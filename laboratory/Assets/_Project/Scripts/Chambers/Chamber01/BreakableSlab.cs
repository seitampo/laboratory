using UnityEngine;

namespace Lab
{
    public class BreakableSlab : MonoBehaviour
    {
        public PlayerController player;
        public AIVoice voice;
        public ParticleSystem dust;
        public Transform[] cracks;
        public Rigidbody[] fragments;
        public float threshold = 18000;
        public Chamber01 lesson;
        float nextImpact;
        int damage;

        void OnCollisionEnter(Collision hit)
        {
            if (!hit.rigidbody || !hit.rigidbody.TryGetComponent<WaterCube>(out var cube)) return;
            // Only the normal component of the impact loads the horizontal slab.
            float speed = Mathf.Abs(hit.relativeVelocity.y);
            if (speed < 1 || Time.time < nextImpact || cube.station) return;
            nextImpact=Time.time+.55f;
            float joules = .5f * cube.body.mass * speed * speed;
            lesson.Impact(joules);
            if (joules < threshold)
            {
                if (damage < cracks.Length) cracks[damage++].gameObject.SetActive(true);
                dust.Emit(12);
                if(joules>5000)player.Shake();
                voice.Say("low","");
                return;
            }

            Sfx.Play("slab"); player.Shake();
            dust.Play();
            voice.Say("break","");
            gameObject.SetActive(false);
            foreach (var body in fragments)
            {
                body.gameObject.SetActive(true);
                body.AddExplosionForce(4,transform.position - Vector3.up * .25f,2,0,ForceMode.Impulse);
                body.angularVelocity = Random.insideUnitSphere * 7;
                Destroy(body.gameObject, 2);
            }
        }
    }
}
