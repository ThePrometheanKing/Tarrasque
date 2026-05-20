using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OptionsMenuManager : MonoBehaviour
{
    public TMP_Dropdown resDropdown;
    public Toggle fullscreenToggle;

    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    private readonly List<Resolution> selectedResolutions = new();
    private int selectedResolutionIndex;
    private bool fullscreen;
    [SerializeField] private Selectable firstSelected; 

    private void Start()
    {
        selectedResolutions.Clear();

        selectedResolutions.Add(new Resolution { width = 1280, height = 720 });
        selectedResolutions.Add(new Resolution { width = 1600, height = 900 });
        selectedResolutions.Add(new Resolution { width = 1920, height = 1080 });
        selectedResolutions.Add(new Resolution { width = 2560, height = 1440 });
        selectedResolutions.Add(new Resolution { width = 3840, height = 2160 });

        SetupResolutionDropdown();
        LoadSettings();
    }

    private void SetupResolutionDropdown()
    {
        if (resDropdown == null)
            return;

        resDropdown.ClearOptions();

        List<string> options = new();

        for (int i = 0; i < selectedResolutions.Count; i++)
        {
            Resolution res = selectedResolutions[i];
            options.Add(res.width + " x " + res.height);
        }

        resDropdown.AddOptions(options);

        Resolution current = Screen.currentResolution;

        for (int i = 0; i < selectedResolutions.Count; i++)
        {
            if (selectedResolutions[i].width == current.width &&
                selectedResolutions[i].height == current.height)
            {
                selectedResolutionIndex = i;
                break;
            }
        }
    }

    private void LoadSettings()
    {
        fullscreen = PlayerPrefs.GetInt("Fullscreen", Screen.fullScreen ? 1 : 0) == 1;

        if (fullscreenToggle != null)
            fullscreenToggle.SetIsOnWithoutNotify(fullscreen);

        selectedResolutionIndex = Mathf.Clamp(
            PlayerPrefs.GetInt("ResolutionIndex", selectedResolutionIndex),
            0,
            selectedResolutions.Count - 1
        );

        ApplyResolution(selectedResolutionIndex, fullscreen);

        if (resDropdown != null)
        {
            resDropdown.SetValueWithoutNotify(selectedResolutionIndex);
            resDropdown.RefreshShownValue();
        }

        float music = PlayerPrefs.GetFloat("MusicVolume", 1f);

        if (musicSlider != null)
            musicSlider.SetValueWithoutNotify(music);

        if (SoundManager.Instance != null)
            SoundManager.Instance.musicVolume = music;

        float sfx = PlayerPrefs.GetFloat("SFXVolume", 1f);

        if (sfxSlider != null)
            sfxSlider.SetValueWithoutNotify(sfx);

        if (SoundManager.Instance != null)
            SoundManager.Instance.masterSfxVolume = sfx;
    }

    public void SetMusicVolume()
    {
        if (musicSlider == null)
            return;

        float volume = Mathf.Max(0.0001f, musicSlider.value);

        if (SoundManager.Instance != null)
            SoundManager.Instance.musicVolume = volume;

        PlayerPrefs.SetFloat("MusicVolume", volume);
    }

    public void SetSfxVolume()
    {
        if (sfxSlider == null)
            return;

        float volume = Mathf.Max(0.0001f, sfxSlider.value);

        if (SoundManager.Instance != null)
            SoundManager.Instance.masterSfxVolume = volume;

        PlayerPrefs.SetFloat("SFXVolume", volume);
    }

    public void ChangeResolution()
    {
        if (resDropdown == null)
            return;

        selectedResolutionIndex = resDropdown.value;
        ApplyResolution(selectedResolutionIndex, fullscreen);
        PlayerPrefs.SetInt("ResolutionIndex", selectedResolutionIndex);

        StartCoroutine(ReselectAfterDropdown());
    }

    private IEnumerator ReselectAfterDropdown()
    {
        yield return null; 
        yield return null; 

        if (firstSelected != null)
            firstSelected.Select();
    }

    public void ChangeFullscreen()
    {
        if (fullscreenToggle == null)
            return;

        fullscreen = fullscreenToggle.isOn;
        ApplyResolution(selectedResolutionIndex, fullscreen);
        PlayerPrefs.SetInt("Fullscreen", fullscreen ? 1 : 0);
    }

    private void ApplyResolution(int index, bool fullscreenMode)
    {
        if (selectedResolutions.Count == 0)
            return;

        index = Mathf.Clamp(index, 0, selectedResolutions.Count - 1);

        Resolution res = selectedResolutions[index];
        Screen.SetResolution(res.width, res.height, fullscreenMode);
    }

    public void OnDropdownOpened()
    {
        StartCoroutine(SelectDropdownItem());
    }

    private IEnumerator SelectDropdownItem()
    {
        yield return null;

        GameObject dropdownList = GameObject.Find("Dropdown List");

        if (dropdownList == null)
            yield break;

        Toggle firstItem = dropdownList.GetComponentInChildren<Toggle>();

        if (firstItem != null)
            firstItem.Select();
    }
}