using UnityEngine;
namespace Lab
{
    public class ChamberStats : MonoBehaviour
    {
        public TMPro.TMP_Text label;
        public int retries;
        float start;
        void Awake(){start=Time.time;label.transform.parent.gameObject.SetActive(false);}
        public void Show()
        {
            label.transform.parent.gameObject.SetActive(true);
            label.text=$"ВРЕМЯ  {Time.time-start:F1} с     /     ПОПЫТКИ  {1+retries}     /     ОЦЕНКА  —";
        }
    }
}
