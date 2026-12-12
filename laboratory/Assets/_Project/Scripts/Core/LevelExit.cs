using UnityEngine;
using UnityEngine.SceneManagement;

namespace Lab
{
    public class LevelExit : MonoBehaviour
    {
        public string next = "Chamber02";
        void OnTriggerEnter(Collider other)
        {
            if (!other.TryGetComponent<PlayerController>(out var player)) return;
            player.fader.Transition(() =>
            {
                if (Application.CanStreamedLevelBeLoaded(next)) SceneManager.LoadScene(next);
                else
                {
                    Debug.Log("LevelExit: " + next + " unavailable. Chamber complete.");
                    player.Respawn();
                }
            });
        }
    }
}
