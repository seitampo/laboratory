using UnityEngine;
namespace Lab
{
    public class Flash : MonoBehaviour
    {
        public Renderer target;
        float remaining;
        public void Pulse(){remaining=.35f;Sfx.Play("activate");}
        void Update()
        {
            if(remaining<=0 || !target)return;
            remaining=Mathf.Max(0,remaining-Time.deltaTime);
            target.material.SetColor("_EmissionColor",new Color(.24f,1,.55f)*(1+remaining*9));
        }
    }
}
