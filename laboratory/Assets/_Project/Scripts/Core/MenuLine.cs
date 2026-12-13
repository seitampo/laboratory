using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Lab
{
    public sealed class MenuLine : MonoBehaviour, IPointerEnterHandler, IPointerMoveHandler
    {
        public LabMenu owner;
        public int index;
        public Button button, less, more;
        public TMP_Text caption, value, number;
        public RectTransform rect;
        public Slider slider;
        public GameObject lockIcon;
        public CanvasGroup highlight;
        public float inset;
        float emphasis;

        public void OnPointerEnter(PointerEventData e) => Hover(e);
        public void OnPointerMove(PointerEventData e) => Hover(e);

        void Hover(PointerEventData e)
        {
            if (button.interactable && e.delta.sqrMagnitude > .01f) owner.Focus(index);
        }

        public void Paint(bool selected, bool instant)
        {
            float next=selected?1:0;
            if(!instant && next==emphasis)return;
            emphasis=instant?next:Mathf.MoveTowards(emphasis,next,Time.unscaledDeltaTime*7.5f);
            var t=Mathf.SmoothStep(0,1,emphasis);
            highlight.alpha=t;
            caption.color=button.interactable ?
                Color.Lerp(new Color(.76f,.81f,.84f),Color.white,t) : new Color(.44f,.5f,.54f);
            number.color=Color.Lerp(new Color(.48f,.57f,.61f),LabMenu.Ice,t);
            value.color=Color.Lerp(new Color(.63f,.73f,.77f),LabMenu.Ice,t);
            var pos=caption.rectTransform.anchoredPosition;
            pos.x=inset+10*t;
            caption.rectTransform.anchoredPosition=pos;
        }
    }
}
