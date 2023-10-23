using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    public void PlayGame()
    {
        SceneManager.LoadScene(1);
    }

    public void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void QuitGame()
    {
        Debug.Log("Quit");
        Application.Quit();
    }

}
