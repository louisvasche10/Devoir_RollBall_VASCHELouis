using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using TMPro;

// Réglage du volume général depuis le menu Options (slider 0-100 %).
public class AudioSettingsController : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioMixer audioMixer;

    [Header("Interface")]
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private TMP_Text volumeText;

    private const string VolumeParameter = "MasterVolume";


    private void Start()
    {
        volumeSlider.minValue = 0;
        volumeSlider.maxValue = 100;
        volumeSlider.wholeNumbers = true;

        volumeSlider.onValueChanged.AddListener(SetVolume);

        // Volume gardé d'une partie à l'autre.
        float saved = PlayerPrefs.GetFloat(VolumeKey, 50f);
        volumeSlider.value = saved;
        SetVolume(saved);
    }

    private const string VolumeKey = "Volume";

    public void SetVolume(float volume)
    {
        // Le mixer travaille en décibels : 0 % = muet (-80 dB), 100 % = 0 dB.
        if (volume <= 0)
        {
            audioMixer.SetFloat(VolumeParameter, -80f);
        }
        else
        {
            float decibels = Mathf.Log10(volume / 100f) * 20f;
            audioMixer.SetFloat(VolumeParameter, decibels);
        }

        volumeText.text = Mathf.RoundToInt(volume) + "%";
        PlayerPrefs.SetFloat(VolumeKey, volume);
    }
}
