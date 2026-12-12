using UnityEngine;

namespace Lab
{
    public class BreakableSlab : MonoBehaviour
    {
        public PlayerController player;
        public AIVoice voice;
        public ParticleSystem dust;
        public Transform[] cracks;
        int damage;

        void OnCollisionEnter(Collision hit)
        {
            if (!hit.rigidbody || !hit.rigidbody.TryGetComponent<WaterCube>(out var cube)) return;
            float joules = .5f * cube.body.mass * hit.relativeVelocity.sqrMagnitude;
            if (joules < 30000)
            {
                if (damage < cracks.Length) cracks[damage++].gameObject.SetActive(true);
                voice.Say("low","Недостаточно энергии.");
                return;
            }

            player.Shake();
            dust.Play();
            voice.Say("break","Отлично. Физика не обманывает.");
            gameObject.SetActive(false);
            for (int x = 0; x < 5; ++x)
            for (int z = 0; z < 4; ++z)
            {
                var piece = GameObject.CreatePrimitive(PrimitiveType.Cube);
                piece.name = "Slab fragment";
                piece.transform.position = transform.position + new Vector3((x-2)*.4f,0,(z-1.5f)*.5f)
                    + Random.insideUnitSphere * .015f;
                piece.transform.localScale = new Vector3(.37f,.17f,.47f);
                piece.GetComponent<Renderer>().sharedMaterial = GetComponent<Renderer>().sharedMaterial;
                var body = piece.AddComponent<Rigidbody>();
                body.AddExplosionForce(4,transform.position - Vector3.up * .25f,2,0,ForceMode.Impulse);
                body.angularVelocity = Random.insideUnitSphere * 7;
                Destroy(piece, 2);
            }
        }
    }
}
