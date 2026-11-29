using UnityEngine;
using UnityEngine.EventSystems;

namespace Kolosej.UI
{
    /// <summary>
    /// Blago povećanje gumba kad je pod mišem ili odabran tipkovnicom.
    /// </summary>
    public class ButtonFeedback : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
    {
        [SerializeField] float hoverScale = 1.05f;
        [SerializeField] float speed = 12f;

        Vector3 baseScale;
        float target = 1f;
        bool pointerOver;
        bool selected;

        void Awake() => baseScale = transform.localScale;

        void OnDisable()
        {
            pointerOver = selected = false;
            target = 1f;
            transform.localScale = baseScale;
        }

        void Update()
        {
            float current = transform.localScale.x / baseScale.x;
            float next = Mathf.Lerp(current, target, 1f - Mathf.Exp(-speed * Time.unscaledDeltaTime));
            transform.localScale = baseScale * next;
        }

        public void OnPointerEnter(PointerEventData eventData) { pointerOver = true; Refresh(); }
        public void OnPointerExit(PointerEventData eventData) { pointerOver = false; Refresh(); }
        public void OnSelect(BaseEventData eventData) { selected = true; Refresh(); }
        public void OnDeselect(BaseEventData eventData) { selected = false; Refresh(); }

        void Refresh() => target = pointerOver || selected ? hoverScale : 1f;
    }
}
