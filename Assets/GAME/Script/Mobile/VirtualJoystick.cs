using UnityEngine;
using UnityEngine.EventSystems;

public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [SerializeField] private RectTransform handle;
    [SerializeField] private bool mobileOnly = true;
    
    private RectTransform background;
    private Vector2 direction;
    private bool isPressed;

    private void Awake()
    {
        background = GetComponent<RectTransform>();
    }

    private void Start()
    {
        if (mobileOnly && !Application.isMobilePlatform)
        {
            gameObject.SetActive(false);
        }
    }

    public Vector2 GetDirection()
    {
        return direction;
    }

    public bool IsPressed()
    {
        return isPressed;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        isPressed = true;
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(background, eventData.position, eventData.pressEventCamera, out Vector2 localPoint);
        
        float radius = background.rect.width / 2f;
        direction = Vector2.ClampMagnitude(localPoint /  radius, 1f);
        
        handle.anchoredPosition = direction * radius;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isPressed = false;
        direction = Vector2.zero;
        handle.anchoredPosition = Vector2.zero;
    }
}
