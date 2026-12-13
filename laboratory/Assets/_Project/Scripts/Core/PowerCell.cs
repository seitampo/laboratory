using UnityEngine;
using UnityEngine.InputSystem;
namespace Lab
{
    public class PowerCell : Interactable
    {
        public GravityManager manager;
        public GameObject installed;
        public bool socket,done;
        public override string Hint=>done?"":socket?manager.inventory>0?"Вставить батарею":"Нужна батарея":"Взять батарею";
        public override void Use(bool pressed)
        {
            if(!pressed||done||socket&&manager.inventory==0)return;
            done=true;manager.player.hand.hud.idle.Progress();
            Sfx.Play(socket?"insert":"take");
            if(!socket){manager.inventory++;GetComponent<Collider>().enabled=false;StartCoroutine(Take());return;}
            installed.SetActive(true);manager.inventory--;
            if(++manager.inserted==3){manager.door.Open();manager.exit.SetActive(true);}
        }
        System.Collections.IEnumerator Take()
        {
            var from=transform.position;
            for(float t=0;t<1;t+=Time.deltaTime*4){
                transform.position=Vector3.Lerp(from,manager.player.view.TransformPoint(0,-.34f,.48f),t);
                yield return null;
            }
            gameObject.SetActive(false);
        }
    }
}
