using UnityEngine;
using UnityEngine.InputSystem;
namespace Lab
{
    public class BouncePad : MonoBehaviour
    {
        public float speed=8.4f;
        public ParticleSystem trail;
        public int count;
        float cooldown;
        void OnTriggerEnter(Collider other){
            var p=other.GetComponent<PlayerController>();if(!p)return;
            var body=p.GetComponent<Rigidbody>();var v=body.linearVelocity;
            if(v.y>0||Time.time<cooldown||body.position.y<transform.position.y-.45f)return;
            cooldown=Time.time+.8f;
            count++;body.linearVelocity=new(v.x,speed,v.z);p.Shake();Sfx.Play("bounce");
            trail.transform.SetParent(p.transform,false);trail.transform.localPosition=Vector3.zero;trail.Play();
            StartCoroutine(Apex(p));
        }
        System.Collections.IEnumerator Apex(PlayerController p){
            yield return new WaitForSeconds(speed/9.81f-.1f);
            while(Time.timeScale==0)yield return null;
            Time.timeScale=.6f;
            for(float t=0;t<.3f;t+=Time.deltaTime/.6f){
                yield return null;
                p.view.localRotation*=Quaternion.Euler(0,0,4*Mathf.Sin(t*10.47f));}
            if(Time.timeScale>0)Time.timeScale=1;trail.Stop();
        }
    }
}
