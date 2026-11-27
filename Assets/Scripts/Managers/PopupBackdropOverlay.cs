using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class PopupBackdropOverlay : MonoBehaviour
{
    private GameObject backdrop;
    private bool closeOnBackdropClick;
    private System.Action dismissAction;

    public static void Show(GameObject popup)
    {
        if (popup == null) return;

        PopupBackdropOverlay overlay = popup.GetComponent<PopupBackdropOverlay>();
        if (overlay == null) overlay = popup.AddComponent<PopupBackdropOverlay>();
        overlay.ShowBackdrop();
        popup.transform.SetAsLastSibling();
    }

    public static void Configure(GameObject popup, bool dismissOnBackdropClick, System.Action onDismiss = null)
    {
        if (popup == null) return;

        PopupBackdropOverlay overlay = popup.GetComponent<PopupBackdropOverlay>();
        if (overlay == null) overlay = popup.AddComponent<PopupBackdropOverlay>();
        overlay.closeOnBackdropClick = dismissOnBackdropClick;
        overlay.dismissAction = onDismiss;
    }

    private void OnEnable() => ShowBackdrop();

    private void OnDisable()
    {
        if (backdrop != null) backdrop.SetActive(false);
    }

    private void ShowBackdrop()
    {
        if (transform.parent == null) return;
        EnsureBackdrop();
        backdrop.SetActive(true);
        backdrop.transform.SetAsLastSibling();
        transform.SetAsLastSibling();
    }

    private void EnsureBackdrop()
    {
        if (backdrop != null) return;

        backdrop = new GameObject($"{name}Backdrop", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        backdrop.transform.SetParent(transform.parent, false);
        RectTransform rect = backdrop.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image image = backdrop.GetComponent<Image>();
        image.raycastTarget = true;

        Button button = backdrop.GetComponent<Button>();
        button.transition = Selectable.Transition.None;
        button.targetGraphic = image;
        button.onClick.AddListener(DismissFromBackdrop);

        GameColorPalette palette = FindPalette();
        if (palette != null)
        {
            PaletteColorApplicator colorApplicator = backdrop.AddComponent<PaletteColorApplicator>();
            colorApplicator.Palette = palette;
            colorApplicator.ColorRole = PaletteColor.PopupBackdrop;
        }
        else
        {
            image.color = new Color(0f, 0f, 0f, 0.78f);
        }
    }

    private void DismissFromBackdrop()
    {
        if (!closeOnBackdropClick) return;

        dismissAction?.Invoke();
        if (gameObject.activeSelf) gameObject.SetActive(false);
    }

    private static GameColorPalette FindPalette()
    {
        foreach (PaletteColorApplicator binding in FindObjectsOfType<PaletteColorApplicator>(true))
            if (binding.Palette != null) return binding.Palette;
        return null;
    }
}
