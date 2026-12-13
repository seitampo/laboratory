using UnityEngine;
using TMPro;
namespace Lab
{
    public class LabHUD : MonoBehaviour
    {
        public TMP_Text hint,key,title,lesson,values,pause;
        public CanvasGroup banner;
        public UnityEngine.UI.Image ring;
        public IdleHint idle;
        public string prompt;
        Rigidbody tracked;
        float last,start;
        public void Track(Rigidbody b){tracked=b;last=Time.time;}
        void Start(){start=Time.time;}
        void LateUpdate()
        {
            string text=string.IsNullOrEmpty(prompt)?idle.Current:prompt;
            bool active=!string.IsNullOrEmpty(text);
            hint.transform.parent.gameObject.SetActive(active);
            if(active){
                bool e=text.StartsWith("[E]");
                key.text=e?"E":text.StartsWith("ЛКМ")?"ЛКМ":"·";
                hint.text=e||key.text=="ЛКМ"?text.Substring(3).TrimStart(' ','—'):text;
            }
            ring.color=string.IsNullOrEmpty(prompt)?new Color(1,1,1,.45f):Color.cyan;
            ring.transform.localScale=Vector3.one*(string.IsNullOrEmpty(prompt)?1:1.35f);
            banner.alpha=Mathf.Clamp01((start+2.6f-Time.time)/.6f);
            if(tracked && tracked.gameObject.activeInHierarchy && tracked.linearVelocity.sqrMagnitude>.01f)last=Time.time;
            bool show=tracked && tracked.gameObject.activeInHierarchy && Time.time-last<1.1f;
            values.transform.parent.gameObject.SetActive(show);
            if(show){
                float m=tracked.mass,v=tracked.linearVelocity.magnitude;
                values.text=$"m  {m:F0} кг\nv  {v:F1} м/с\nE  {m*v*v/2000:F2} кДж";
            }
        }
    }
}
