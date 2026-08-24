using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SimpleJoystick : MonoBehaviour, IDragHandler, IEndDragHandler, IBeginDragHandler
{
    public RectTransform background;
    public RectTransform handle;
    float radius;
    void Start() { radius = background.sizeDelta.x * 0.5f; }

    public void OnBeginDrag(PointerEventData eventData) { OnDrag(eventData); }
    public void OnDrag(PointerEventData eventData)
    {
        Vector2 pos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(background, eventData.position, eventData.pressEventCamera, out pos);
        pos = Vector2.ClampMagnitude(pos, radius);
        handle.anchoredPosition = pos;
        Vector2 norm = pos / radius;
        VirtualInput.Instance.SetMovement(norm);
    }
    public void OnEndDrag(PointerEventData eventData)
    {
        handle.anchoredPosition = Vector2.zero;
        VirtualInput.Instance.SetMovement(Vector2.zero);
    }
}
