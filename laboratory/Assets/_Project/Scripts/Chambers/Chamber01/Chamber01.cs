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
            if (slab && slab.gameObject.activeSelf && player.transform.position.y < -1)
                player.Respawn();
        }
    }
}
