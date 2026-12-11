using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class Settings : MonoBehaviour
{
    [Header("UI Refrences")]
    public Slider masterVolumeSlider;
    public Slider sfxVolumeSlider;
    public Slider musicVolumeSlider;
    public TMP_Dropdown resolutionDropdown;
    public TMP_Dropdown fullscreenModeDropdown;
    public Slider FOVslider;
    public TMP_InputField FOVText;
    public Slider SensitivitySlider;
    public TMP_InputField SensitivtyText;
    public Toggle holdToSprintToggle;

    [Header("Other Refrences")]
    public AudioMixer mixer;
    public Camera cam;
    public PlayerController player;

    private List<Resolution> resolutions = new List<Resolution>();

    FullScreenMode currentScreenMode = FullScreenMode.ExclusiveFullScreen;

    private void Start()
    {
        BuildResolutionDropdown();

        masterVolumeSlider.onValueChanged.AddListener(SetMasterVolume);
        sfxVolumeSlider.onValueChanged.AddListener(SetSFXVolume);
        musicVolumeSlider.onValueChanged.AddListener(SetMusicVolume);
        resolutionDropdown.onValueChanged.AddListener(SetResolution);
        fullscreenModeDropdown.onValueChanged.AddListener(SetWindowMode);
        FOVslider.onValueChanged.AddListener(AdjustFOV);
        FOVText.onSubmit.AddListener(AdjustFOV);
        SensitivitySlider.onValueChanged.AddListener(AdjustSensitivty);
        SensitivtyText.onSubmit.AddListener(AdjustSensitivty);
        holdToSprintToggle.onValueChanged.AddListener(ToggleSprintChange);
        LoadSettings();
        gameObject.SetActive(false);
    }

    void LoadSettings()
    {
        float masterVolume = PlayerPrefs.GetFloat("MasterVolume");
        SetMasterVolume(masterVolume);
        masterVolumeSlider.value = masterVolume;
        float SFXVolume = PlayerPrefs.GetFloat("SFXVolume");
        SetSFXVolume(SFXVolume);
        sfxVolumeSlider.value = SFXVolume;
        float musicVolume = PlayerPrefs.GetFloat("MusicVolume");
        SetMusicVolume(musicVolume);
        musicVolumeSlider.value = musicVolume;
        int resolutionIndex = PlayerPrefs.GetInt("Resolution");
        SetResolution(resolutionIndex);
        int screenModeIndex = PlayerPrefs.GetInt("FullscreenMode");
        SetWindowMode(screenModeIndex);
        float fov = PlayerPrefs.GetFloat("FOV");
        if(fov == 0)
        {
            fov = 75;
        }
        AdjustFOV(fov);
        FOVslider.value = fov;
        FOVText.text = System.MathF.Round(fov, 1).ToString();

        float sensitivity = PlayerPrefs.GetFloat("Sensetivity");
        if(sensitivity == 0)
        {
            sensitivity = 1;
            PlayerPrefs.SetFloat("Sensetivity", sensitivity);
        }
        SensitivitySlider.value = sensitivity;
        SensitivtyText.text = System.MathF.Round(sensitivity, 1).ToString();

        int toggleValue = PlayerPrefs.GetInt("ToggleToSprint");
        bool toggleBool;
        if(toggleValue == 1)
        {
            toggleBool = false;
        }
        else
        {
            toggleBool = true;
        }

        ToggleSprintChange(toggleBool);
        holdToSprintToggle.isOn = toggleBool;
    }

    void BuildResolutionDropdown()
    {
        resolutions.Clear();
        List<string> options = new List<string>();

        foreach(Resolution res in Screen.resolutions)
        {
            if(resolutions.Exists(r => r.width == res.width && r.height == res.height)) continue;

            resolutions.Add(res);
        }

        resolutions.Sort((a, b) =>
        {
            int areaA = a.width * a.height;
            int areaB = b.width * b.height;

            return areaB.CompareTo(areaA);
        });
        
        foreach (Resolution res in resolutions)
        {
            options.Add(res.width + " x " + res.height);
        }




        resolutionDropdown.ClearOptions();
        resolutionDropdown.AddOptions(options);
    }

    public void SetMasterVolume(float value)
    {
        mixer.SetFloat("MasterVolume", value);
        PlayerPrefs.SetFloat("MasterVolume", value);
    }

    public void SetSFXVolume(float value)
    {
        mixer.SetFloat("SFXVolume", value);
        PlayerPrefs.SetFloat("SFXVolume", value);
    }

    public void SetMusicVolume(float value)
    {
        mixer.SetFloat("MusicVolume", value);
        PlayerPrefs.SetFloat("MusicVolume", value);
    }

    public void SetResolution(int index)
    {
        Resolution res = resolutions[index];
        Screen.SetResolution(res.width, res.height, currentScreenMode);
        resolutionDropdown.value = index;

        PlayerPrefs.SetInt("Resolution", index);
    }

    public void SetWindowMode(int index)
    {
        switch (index)
        {
            case 0:
                setWindowed();
                break;
            case 1:
                setBorderless();
                break;
            case 2:
                setFullscreen();
                break;

        }
        fullscreenModeDropdown.value = index;
        PlayerPrefs.SetInt("FullscreenMode", index);
    }

    void setWindowed()
    {
        currentScreenMode = FullScreenMode.Windowed;
        resolutionDropdown.interactable = true;
        int res = PlayerPrefs.GetInt("Resolution");
        SetResolution(res);

    }

    void setBorderless()
    {
        resolutionDropdown.interactable = false;
        currentScreenMode = FullScreenMode.FullScreenWindow;
        int nativeWidth = Display.main.systemWidth;
        int nativeHeight = Display.main.systemHeight;
        Screen.SetResolution(nativeWidth, nativeHeight, currentScreenMode);


    }

    void setFullscreen()
    {
        currentScreenMode = FullScreenMode.ExclusiveFullScreen;
        resolutionDropdown.interactable = true;
        int res = PlayerPrefs.GetInt("Resolution");
        SetResolution(res);

    }

    public void AdjustFOV(float newFOV)
    {
        cam.fieldOfView = newFOV;
        FOVText.text = System.MathF.Round(newFOV, 1).ToString();
        PlayerPrefs.SetFloat("FOV", newFOV);
    }

    public void AdjustFOV(string newFOV)
    {
        if (float.TryParse(newFOV, out float result))
        {
            result = Mathf.Clamp(result, FOVslider.minValue, FOVslider.maxValue);
            cam.fieldOfView = result;
        }
        else
        {
            FOVText.text = PlayerPrefs.GetFloat("FOV").ToString();
        }

        FOVText.text = System.MathF.Round(result, 1).ToString();
        FOVslider.value = result;
        PlayerPrefs.SetFloat("FOV", result);
    }

    public void AdjustSensitivty(float newSense)
    {
        player.sensitivity = newSense;
        SensitivtyText.SetTextWithoutNotify(System.MathF.Round(newSense, 1).ToString());
        PlayerPrefs.SetFloat("Sensetivity", newSense);

    }

    public void AdjustSensitivty(string newSense)
    {

        if (float.TryParse(newSense, out float result))
        {
            result = Mathf.Clamp(result, SensitivitySlider.minValue, SensitivitySlider.maxValue);
            player.sensitivity = result;
        }
        else
        {
            SensitivtyText.SetTextWithoutNotify(System.MathF.Round(PlayerPrefs.GetFloat("Sensetivity"), 1).ToString());
        }

        SensitivtyText.SetTextWithoutNotify(System.MathF.Round(result, 1).ToString());

        SensitivitySlider.SetValueWithoutNotify(result);

        PlayerPrefs.SetFloat("Sensetivity", result);
    }

    public void ToggleSprintChange(bool newValue)
    {

        player.holdToSprint = !newValue;
        int storedValue;
        if (newValue == false) storedValue = 1;
        else storedValue = 2;
        PlayerPrefs.SetInt("ToggleToSprint", storedValue);
    }
}
