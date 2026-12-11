using FMODUnity;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class VolumeSlider : MonoBehaviour
{
    public enum Mode { Master, SFX, Music }// mode of current slider
    public Mode mode = Mode.Master;

    private string masterVolume = "MasterVolume";
    private string musicVolume = "MusicVomune";
    private string sfxVolume = "SfxVolume";
    private Slider slider;

    private void Awake()
    {
        slider = GetComponent<Slider>();
    }
    private void Start()
    {
        
        if (PlayerPrefs.HasKey(masterVolume))
        {
            LoadVolume();
        }
        else
        {
            SetVolume();
        }
        if (PlayerPrefs.HasKey(musicVolume))
        {
            LoadVolume();
        }
        else
        {
            SetVolume();
        }
        if (PlayerPrefs.HasKey(sfxVolume))
        {
            LoadVolume();
        }
        else
        {
            SetVolume();
        }
    }

    public void SetVolume()
    {
        float value = slider.value;
        string parameterName = "";

        // Find the corresponding parameter name based on the selected mode
        switch (mode)
        {
            case Mode.Master:
                parameterName = "MasterVolume";
                PlayerPrefs.SetFloat(masterVolume, value);
                break;
            case Mode.SFX:
                parameterName = "SFXVolume";
                PlayerPrefs.SetFloat(sfxVolume, value);
                break;
            case Mode.Music:
                parameterName = "MusicVolume";
                PlayerPrefs.SetFloat(musicVolume, value);
                break;
        }

        // Set the volume parameter in FMOD if the parameter name is valid
        if (!string.IsNullOrEmpty(parameterName))
        {
            RuntimeManager.StudioSystem.setParameterByName(parameterName, value);
        }
    }

    private void LoadVolume()
    {
       switch (mode)
        {
            case (Mode.Master):
                slider.value = PlayerPrefs.GetFloat(masterVolume);
                break;
            case (Mode.Music):
                slider.value = PlayerPrefs.GetFloat(musicVolume);
                break;
            case (Mode.SFX):
                slider.value = PlayerPrefs.GetFloat(sfxVolume);
                break;
        }
    }
}

