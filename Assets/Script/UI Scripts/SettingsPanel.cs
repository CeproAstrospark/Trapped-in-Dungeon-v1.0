using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[RequireComponent(typeof(UIPanel))]
public class SettingsPanel : MonoBehaviour
{
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private TMP_Text musicValueText;
    [SerializeField] private TMP_Text sfxValueText;

    public UnityEvent onBack;

    private UIPanel panel;
    public bool IsOpen => panel != null && panel.IsOpen;

    private void Awake()
    {
        panel = GetComponent<UIPanel>();

        musicSlider.minValue = 0f; musicSlider.maxValue = 1f;
        sfxSlider.minValue = 0f; sfxSlider.maxValue = 1f;

        musicSlider.onValueChanged.AddListener(OnMusicChanged);
        sfxSlider.onValueChanged.AddListener(OnSfxChanged);
    }

    private void Start()
    {
        musicSlider.SetValueWithoutNotify(VolumeSettings.Music);
        sfxSlider.SetValueWithoutNotify(VolumeSettings.Sfx);
        RefreshLabels();
    }

    public void Open()
    {
        musicSlider.SetValueWithoutNotify(VolumeSettings.Music);
        sfxSlider.SetValueWithoutNotify(VolumeSettings.Sfx);
        RefreshLabels();
        panel.Show();
    }

    public void Back()
    {
        PlayerPrefs.Save();
        panel.Hide();
        onBack?.Invoke();
    }

    private void OnMusicChanged(float value)
    {
        VolumeSettings.Music = value;
        RefreshLabels();
    }

    private void OnSfxChanged(float value)
    {
        VolumeSettings.Sfx = value;
        RefreshLabels();
    }

    private void RefreshLabels()
    {
        if (musicValueText != null) musicValueText.text = Mathf.RoundToInt(musicSlider.value * 100f) + "%";
        if (sfxValueText != null) sfxValueText.text = Mathf.RoundToInt(sfxSlider.value * 100f) + "%";
    }
}
