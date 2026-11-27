using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(Button))]
public sealed class DisabledButtonSfx : MonoBehaviour, IPointerDownHandler, IPointerClickHandler
{
    private Button button;
    private bool wasInteractableOnPointerDown;

    private void Awake() => button = GetComponent<Button>();

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left && button != null)
            wasInteractableOnPointerDown = button.enabled && button.IsInteractable();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left || button == null ||
            wasInteractableOnPointerDown) return;

        AudioManager.Instance?.PlaySfx(GameSfx.UiReject);
    }
}
