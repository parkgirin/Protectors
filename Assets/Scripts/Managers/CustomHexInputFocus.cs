using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

[DisallowMultipleComponent]
public sealed class CustomHexInputFocus : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] private TMP_InputField inputField;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (inputField == null || !inputField.interactable || inputField.readOnly) return;

        inputField.Select();
        inputField.OnPointerClick(eventData);
        inputField.ActivateInputField();
    }
}
