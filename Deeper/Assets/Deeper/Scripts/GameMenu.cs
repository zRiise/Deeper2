using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.HID;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using Application = UnityEngine.Device.Application;
using Button = UnityEngine.UI.Button;
using Cursor = UnityEngine.Cursor;

public class GameMenu : MonoBehaviour
{
    private bool GameIsPaused = false;
    [SerializeField] private GameObject pauseMenuUI;
    [SerializeField] private GameObject deathMenuUI;
    [SerializeField] private GameObject settingsMenuUI;
    [SerializeField] private GameObject gameUI;
    [SerializeField] private GameObject resumeButton;
    [SerializeField] private GameObject playAgainButton;
    private bool isDead = false;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Escape") && !isDead)
        {
            if (GameIsPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    public void Resume()
    {
        pauseMenuUI.SetActive(false);
        settingsMenuUI.SetActive(false);
        Time.timeScale = 1f;
        GameIsPaused = false;
        // hide cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

    }

    void Pause()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
        GameIsPaused = true;
        // show cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        EventSystem.current.SetSelectedGameObject(resumeButton);

    }

    public void LoadMenu()
    {
        SceneManager.LoadScene(0);
    }

    public void QuitGame()
    {
        Debug.Log("Quit");
        Application.Quit();
    }

    public void PlayAgain()
    {
        SceneManager.LoadScene(2);
    }

    public void DeathMenu()
    {
        isDead = true;
        Time.timeScale = 0.5f;
        deathMenuUI.SetActive(true);
        gameUI.SetActive(false);
        // show cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        EventSystem.current.SetSelectedGameObject(playAgainButton);
    }

}
