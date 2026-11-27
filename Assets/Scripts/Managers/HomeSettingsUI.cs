using System;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HomeSettingsUI : MonoBehaviour
{
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject currencyPopup;
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject colorPalettePanel;
    [SerializeField] private GameObject soundSettingsPanel;
    [SerializeField] private GameObject licensePanel;
    [SerializeField] private GameObject popupBackdrop;
    [SerializeField] private GameColorPalette gameColorPalette;
    [SerializeField] private TMP_InputField customHexInput;
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;
    private TextMeshProUGUI licenseText;
    private Image customHexInputBackground;

    void Awake()
    {
        EnsureCustomHexInput();
        licenseText = FindLicenseText();
        BindVolumeSlider(masterVolumeSlider, SetMasterVolume);
        BindVolumeSlider(musicVolumeSlider, SetMusicVolume);
        BindVolumeSlider(sfxVolumeSlider, SetSfxVolume);
        RefreshVolumeControls();
    }

    void ShowMenu()
    {
        menuPanel?.SetActive(true);
        colorPalettePanel?.SetActive(false);
        soundSettingsPanel?.SetActive(false);
        licensePanel?.SetActive(false);
    }

    public void SelectStandardPalette() => PaletteSettings.SetMode(PaletteMode.Standard);
    public void SelectSoftPalette() => PaletteSettings.SetMode(PaletteMode.Soft);
    public void ApplyCustomAccent()
    {
        if (customHexInput == null) return;

        string hex = customHexInput.text.Trim().TrimStart('#');
        if (!PaletteSettings.TrySetCustomAccentHex("#" + hex))
        {
            Debug.LogWarning("커스텀 색상은 #RRGGBB 형식으로 입력해야 합니다.", customHexInput);
            return;
        }

        customHexInput.SetTextWithoutNotify("#" + ColorUtility.ToHtmlStringRGB(PaletteSettings.CustomAccent));
        RefreshCustomHexInputColor();
    }

    public void OpenColorPalette()
    {
        menuPanel?.SetActive(false);
        colorPalettePanel?.SetActive(true);
        SyncCustomHexInput();
    }
    public void CloseColorPalette()
    {
        colorPalettePanel?.SetActive(false);
        if (menuPanel != null) menuPanel.SetActive(true);
        else settingsPanel?.SetActive(false);
    }
    public void OpenSoundSettings()
    {
        menuPanel?.SetActive(false);
        soundSettingsPanel?.SetActive(true);
        RefreshVolumeControls();
    }
    public void CloseSoundSettings() { soundSettingsPanel?.SetActive(false); menuPanel?.SetActive(true); }
    public void OpenLicenses()
    {
        menuPanel?.SetActive(false);
        RefreshLicenseText();
        licensePanel?.SetActive(true);
    }
    public void SetMasterVolume(float value)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.SetMasterVolume(value);
        else
        {
            AudioListener.volume = value;
            PlayerPrefs.SetFloat(AudioManager.MasterVolumeKey, value);
            PlayerPrefs.Save();
        }
    }
    public void SetMusicVolume(float value)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.SetMusicVolume(value);
        else SaveVolume(AudioManager.MusicVolumeKey, value);
    }

    public void SetSfxVolume(float value)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.SetSfxVolume(value);
        else SaveVolume(AudioManager.SfxVolumeKey, value);
    }
    public void OpenSettings()
    {
        currencyPopup?.SetActive(false);
        popupBackdrop?.SetActive(true);
        settingsPanel?.SetActive(true);
        settingsPanel?.transform.SetAsLastSibling();
        ShowMenu();
    }
    public void OpenCurrencyPopup()
    {
        settingsPanel?.SetActive(false);
        popupBackdrop?.SetActive(true);
        currencyPopup?.SetActive(true);
        currencyPopup?.transform.SetAsLastSibling();
    }
    public void CloseCurrencyPopup()
    {
        currencyPopup?.SetActive(false);
        popupBackdrop?.SetActive(false);
    }
    public void DismissPopupFromBackdrop()
    {
        if (currencyPopup != null && currencyPopup.activeSelf)
        {
            CloseCurrencyPopup();
            return;
        }

        if (settingsPanel == null || !settingsPanel.activeSelf) return;
        colorPalettePanel?.SetActive(false);
        soundSettingsPanel?.SetActive(false);
        licensePanel?.SetActive(false);
        settingsPanel.SetActive(false);
        popupBackdrop?.SetActive(false);
    }
    public void CloseSettings()
    {
        if (colorPalettePanel != null && colorPalettePanel.activeSelf) { CloseColorPalette(); return; }
        if (soundSettingsPanel != null && soundSettingsPanel.activeSelf) { CloseSoundSettings(); return; }
        if (licensePanel != null && licensePanel.activeSelf) { licensePanel.SetActive(false); menuPanel?.SetActive(true); return; }
        settingsPanel?.SetActive(false);
        popupBackdrop?.SetActive(false);
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (currencyPopup != null && currencyPopup.activeSelf) CloseCurrencyPopup();
            else if (settingsPanel != null && settingsPanel.activeSelf) CloseSettings();
        }
    }

    private void RefreshVolumeControls()
    {
        float master = PlayerPrefs.GetFloat(AudioManager.MasterVolumeKey, 1f);
        float music = PlayerPrefs.GetFloat(AudioManager.MusicVolumeKey, 1f);
        float sfx = PlayerPrefs.GetFloat(AudioManager.SfxVolumeKey, 1f);
        AudioListener.volume = Mathf.Clamp01(master);
        masterVolumeSlider?.SetValueWithoutNotify(master);
        musicVolumeSlider?.SetValueWithoutNotify(music);
        sfxVolumeSlider?.SetValueWithoutNotify(sfx);
    }

    private static void BindVolumeSlider(Slider slider, UnityEngine.Events.UnityAction<float> onChanged)
    {
        if (slider == null) return;
        slider.onValueChanged.RemoveListener(onChanged);
        slider.onValueChanged.AddListener(onChanged);
    }

    private void EnsureCustomHexInput()
    {
        Transform inputRoot = colorPalettePanel != null
            ? FindChildByName(colorPalettePanel.transform, "CustomHexInput")
            : null;
        if (customHexInput == null && inputRoot != null)
            customHexInput = inputRoot.GetComponentInChildren<TMP_InputField>(true);

        if (customHexInput == null) return;
        Image inputGraphic = customHexInput.GetComponent<Image>();
        Transform inputTextTransform = FindChildByName(customHexInput.transform, "Text");
        TextMeshProUGUI inputText = inputTextTransform != null
            ? inputTextTransform.GetComponent<TextMeshProUGUI>()
            : null;
        RectTransform textViewport = inputText != null ? inputText.transform.parent as RectTransform : null;
        if (inputGraphic == null || inputText == null || textViewport == null)
        {
            Debug.LogError("[HomeSettingsUI] CustomHexInput/Hex에 Image와 Text Area/Text가 필요합니다.", customHexInput);
            return;
        }

        inputGraphic.raycastTarget = true;
        customHexInput.targetGraphic = inputGraphic;
        customHexInput.textComponent = inputText;
        customHexInput.textViewport = textViewport;
        customHexInput.shouldHideMobileInput = false;
        customHexInput.contentType = TMP_InputField.ContentType.Standard;
        customHexInput.lineType = TMP_InputField.LineType.SingleLine;
        customHexInput.characterLimit = 7;
        customHexInput.shouldHideMobileInput = false;
        customHexInput.onSubmit.RemoveListener(ApplyCustomAccentFromSubmit);
        customHexInput.onSubmit.AddListener(ApplyCustomAccentFromSubmit);
        customHexInput.onValueChanged.RemoveListener(RefreshCustomHexInputColor);
        customHexInput.onValueChanged.AddListener(RefreshCustomHexInputColor);
        customHexInputBackground = inputRoot != null
            ? inputRoot.GetComponent<Image>()
            : customHexInput.targetGraphic as Image ?? customHexInput.GetComponent<Image>();
        SyncCustomHexInput();
    }

    private static Transform FindChildByName(Transform root, string childName)
    {
        foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
            if (child.name == childName) return child;
        return null;
    }

    private void ApplyCustomAccentFromSubmit(string _) => ApplyCustomAccent();

    private void SyncCustomHexInput()
    {
        if (customHexInput == null) return;
        customHexInput.SetTextWithoutNotify("#" + ColorUtility.ToHtmlStringRGB(PaletteSettings.CustomAccent));
        RefreshCustomHexInputColor();
    }

    private void RefreshCustomHexInputColor(string _) => RefreshCustomHexInputColor();

    private void RefreshCustomHexInputColor()
    {
        if (customHexInputBackground == null || customHexInput == null) return;

        string hex = customHexInput.text.Trim();
        if (!string.IsNullOrEmpty(hex) && ColorUtility.TryParseHtmlString(hex.StartsWith("#") ? hex : "#" + hex, out Color color))
        {
            customHexInputBackground.color = color;
            return;
        }

        customHexInputBackground.color = gameColorPalette != null
            ? gameColorPalette.Get(PaletteColor.StageRed)
            : Color.white;
    }

    private TextMeshProUGUI FindLicenseText()
    {
        if (licensePanel == null) return null;
        foreach (TextMeshProUGUI label in licensePanel.GetComponentsInChildren<TextMeshProUGUI>(true))
            if (label.name == "LicenseText") return label;
        return null;
    }

    private void RefreshLicenseText()
    {
        if (licenseText == null) licenseText = FindLicenseText();
        if (licenseText == null) return;

        TextAsset[] notices = Resources.LoadAll<TextAsset>("Licenses");
        if (notices == null || notices.Length == 0) return;
        Array.Sort(notices, CompareLicenseNotices);

        var content = new StringBuilder();
        foreach (TextAsset notice in notices)
        {
            if (notice == null || string.IsNullOrWhiteSpace(notice.text)) continue;
            if (content.Length > 0) content.AppendLine("\n────────────────\n");
            content.Append(notice.text.Trim());
        }
        licenseText.text = content.ToString();
    }

    private static int CompareLicenseNotices(TextAsset left, TextAsset right)
    {
        int leftOrder = left != null && left.name == "Pixabay-Audio-Credits" ? 0 : 1;
        int rightOrder = right != null && right.name == "Pixabay-Audio-Credits" ? 0 : 1;
        if (leftOrder != rightOrder) return leftOrder.CompareTo(rightOrder);
        return string.Compare(left != null ? left.name : string.Empty,
            right != null ? right.name : string.Empty, StringComparison.Ordinal);
    }

    private static void SaveVolume(string key, float value)
    {
        PlayerPrefs.SetFloat(key, Mathf.Clamp01(value));
        PlayerPrefs.Save();
    }
}
