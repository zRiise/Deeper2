using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private Slider volumeSlider;

    [SerializeField] private AudioManager audioManager;

    void Start()
    {
        // set the volume slider to the last volume value
        if (!PlayerPrefs.HasKey("musicVolume"))
            PlayerPrefs.SetFloat("musicVolume", 80); 
        volumeSlider.value = PlayerPrefs.GetFloat("musicVolume");
        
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
		audioMixer.SetFloat("volume", volume);
        PlayerPrefs.SetFloat("musicVolume", volume);
	}

    public void SetGraphics(int qualityIndex) {
		QualitySettings.SetQualityLevel(qualityIndex);
	}

}
