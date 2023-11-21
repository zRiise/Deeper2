using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private TMP_Dropdown qualityDropdown;

    [SerializeField] private AudioManager audioManager;

    void Start()
    {
        // set the volume slider to the last volume value
        if (!PlayerPrefs.HasKey("musicVolume"))
            PlayerPrefs.SetFloat("musicVolume", 80);
        volumeSlider.value = PlayerPrefs.GetFloat("musicVolume");

        // set the graphics level to the last graphics value
        if (!PlayerPrefs.HasKey("graphics"))
            PlayerPrefs.SetInt("graphics", 2);
        QualitySettings.SetQualityLevel(PlayerPrefs.GetInt("graphics"));
        qualityDropdown.value = PlayerPrefs.GetInt("graphics");

        //set fullscreen
        if (!PlayerPrefs.HasKey("fullscreen"))
            PlayerPrefs.SetInt("fullscreen", 1);

        if (PlayerPrefs.GetInt("fullscreen") == 1)
            Screen.fullScreen = true;
        else
            Screen.fullScreen = false;





        // play menu music from audio manager
        audioManager.Play("MenuMusic");
    }
    
    public void PlayGame()
    {
        SceneManager.LoadScene(1);
    }

    public void QuitGame()
    {
        Debug.Log("Quit");
        Application.Quit();
    }

    public void SetVolume(float volume) {
        if (volume <= -40f)
            volume = -80f;
		audioMixer.SetFloat("volume", volume);
        PlayerPrefs.SetFloat("musicVolume", volume);
	}

    public void SetGraphics(int qualityIndex) {
		QualitySettings.SetQualityLevel(qualityIndex);
        PlayerPrefs.SetInt("graphics", qualityIndex);
	}

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;

        if (isFullscreen)
            PlayerPrefs.SetInt("fullscreen", 1);
        else
            PlayerPrefs.SetInt("fullscreen", 0);
    }

}
