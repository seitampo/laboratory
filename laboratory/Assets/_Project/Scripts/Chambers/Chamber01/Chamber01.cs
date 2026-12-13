using UnityEngine;
namespace Lab
{
    public class Chamber01 : MonoBehaviour
    {
        public PlayerController player;
        public BreakableSlab slab;
        System.Collections.IEnumerator Start()
        {
            if(!GameState.loop)yield break;
            player.modal=true;
            var tally=GameObject.Find("Tally");
            if(tally)Instantiate(tally,new Vector3(-4.91f,1.55f,-3.97f),Quaternion.Euler(-65,0,0),tally.transform.parent).name="Tally +1";
            Narrator.Say("vo_loop_welcome");
            yield return new WaitForSeconds(6);
            GameState.loop=false;
            player.fader.Transition(()=>UnityEngine.SceneManagement.SceneManager.LoadScene("Credits"));
        }
        void FixedUpdate()
        {
            if (!slab || player.transform.position.y >= -1) return;
            if (slab.gameObject.activeSelf) { player.Respawn(); return; }
            if (player.fallingThrough) return;
            player.fallingThrough = true;
            player.hand.Drop();
            player.modal = true;
            StartCoroutine(Descend());
        }
        System.Collections.IEnumerator Descend()
        {
            var view = player.view;
            var look = view.localRotation;
            while (player.transform.position.y > -16)
            {
                float depth = -player.transform.position.y;
                view.localRotation = Quaternion.Slerp(look, Quaternion.Euler(76,0,0), Mathf.SmoothStep(0,1,depth/8));
                RenderSettings.fogColor = Color.Lerp(RenderSettings.fogColor, Color.black, .18f);
                RenderSettings.fogDensity = .03f + .012f * depth;
                yield return null;
            }
            player.fader.Transition(()=>UnityEngine.SceneManagement.SceneManager.LoadScene("Chamber02"));
        }
    }
}
