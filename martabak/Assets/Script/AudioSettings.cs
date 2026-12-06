using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioSettings : MonoBehaviour
{
    [SerializeField] private AudioMixer mixer;

    [Header("Sliders (range 0.0001 - 1)")]
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    // Nama ini harus sama dengan exposed parameter di AudioMixer
    private const string MasterParam = "MasterVol";
    private const string MusicParam  = "MusicVol";
    private const string SfxParam    = "SFXVol";

    private void Start()
    {
        masterSlider.value = PlayerPrefs.GetFloat(MasterParam, 0.8f);
        musicSlider.value  = PlayerPrefs.GetFloat(MusicParam, 0.8f);
        sfxSlider.value    = PlayerPrefs.GetFloat(SfxParam, 0.8f);

        ApplyVolume(MasterParam, masterSlider.value);
        ApplyVolume(MusicParam, musicSlider.value);
        ApplyVolume(SfxParam, sfxSlider.value);

        masterSlider.onValueChanged.AddListener(v => SetVolume(MasterParam, v));
        musicSlider.onValueChanged.AddListener(v => SetVolume(MusicParam, v));
        sfxSlider.onValueChanged.AddListener(v => SetVolume(SfxParam, v));
    }

    private void SetVolume(string param, float value)
    {
        ApplyVolume(param, value);
        PlayerPrefs.SetFloat(param, value);
    }

    private void ApplyVolume(string param, float value)
    {
        // Slider linear -> desibel (logaritmik)
        float db = Mathf.Log10(Mathf.Clamp(value, 0.0001f, 1f)) * 20f;
        mixer.SetFloat(param, db);
    }

    private void OnDisable()
    {
        PlayerPrefs.Save();
    }
}