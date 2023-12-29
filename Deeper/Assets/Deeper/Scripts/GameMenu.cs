using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Application = UnityEngine.Device.Application;
using Cursor = UnityEngine.Cursor;

public class GameMenu : MonoBehaviour
{
    public bool GameIsPaused = false;
    [SerializeField] private GameObject pauseMenuUI;
    [SerializeField] private GameObject deathMenuUI;
    [SerializeField] private GameObject endgameMenuUI;
    [SerializeField] private GameObject settingsMenuUI;
    [SerializeField] private GameObject gameUI;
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
        settingsMenuUI.transform.GetChild(0).gameObject.SetActive(true);
        settingsMenuUI.transform.GetChild(1).gameObject.SetActive(false);
        Time.timeScale = 1f;
        GameIsPaused = false;
        // hide cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

    }

    void Pause()
    {
        FindObjectOfType<UIManager>().HideDiary();
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
        GameIsPaused = true;
        // show cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Selectable.allSelectablesArray[0].Select();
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
        SceneManager.LoadScene(1);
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
    }

    public void EndgameMenu()
    {
        isDead = true;
        Time.timeScale = 0f;
        endgameMenuUI.SetActive(true);
        gameUI.SetActive(false);
        // show cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

}
