using FMODUnity;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class VolumeSlider : MonoBehaviour
{
    public enum Mode { Master, SFX, Music }// mode of current slider
    public Mode mode = Mode.Master;
    [SerializeField] private UnityEngine.UI.Slider slider;
    private void Awake()
    {
        if (slider == null)
            slider = GetComponent<Slider>();
    }
    private void OnEnable()
    {
        if (slider != null)
        {
            slider.onValueChanged.AddListener(OnSliderChanged);
            OnSliderChanged(slider.value);
        }

    }
    private void OnDisable()
    {
        if (slider != null)
            slider.onValueChanged.RemoveListener(OnSliderChanged);
    }

    public void OnSliderChanged(float value)
    {
        string parameterName = "";

        // Find the corresponding parameter name based on the selected mode
        switch (mode)
        {
            case Mode.Master:
                parameterName = "MasterVolume";
                break;
            case Mode.SFX:
                parameterName = "SFXVolume";
                break;
            case Mode.Music:
                parameterName = "MusicVolume";
                break;
        }

        // Set the volume parameter in FMOD if the parameter name is valid
        if (!string.IsNullOrEmpty(parameterName))
        {
            RuntimeManager.StudioSystem.setParameterByName(parameterName, value);
        }
    }
}

