using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Events;
using UnityEngine.UI;

public class VolumeControls : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AudioMixer audioMixer;

    [Header("Sliders")]
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Slider musicSlider;

    private void Start()
    {
        SetupSlider(masterSlider, "MasterVolume", SetMasterVolume);
        SetupSlider(sfxSlider, "SFXVolume", SetSFXVolume);
        SetupSlider(musicSlider, "MusicVolume", SetMusicVolume);
    }

    private void SetupSlider(
        Slider slider,
        string preferenceKey,
        UnityAction<float> callback)
    {
        float savedValue = PlayerPrefs.GetFloat(preferenceKey, 1f);

        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.wholeNumbers = false;

        slider.SetValueWithoutNotify(savedValue);
        slider.onValueChanged.AddListener(callback);

        callback(savedValue);
    }

    public void SetMasterVolume(float value)
    {
        SetVolume("MasterVolume", value);
    }

    public void SetSFXVolume(float value)
    {
        SetVolume("SFXVolume", value);
    }

    public void SetMusicVolume(float value)
    {
        SetVolume("MusicVolume", value);
    }

    private void SetVolume(string parameter, float value)
    {
        float decibels = Mathf.Log10(
            Mathf.Max(value, 0.0001f)
        ) * 20f;

        if (!audioMixer.SetFloat(parameter, decibels))
        {
            Debug.LogWarning("Could not find mixer parameter: " + parameter);
            return;
        }

        PlayerPrefs.SetFloat(parameter, value);
    }

    private void OnApplicationQuit()
    {
        PlayerPrefs.Save();
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused)
            PlayerPrefs.Save();
    }
}
