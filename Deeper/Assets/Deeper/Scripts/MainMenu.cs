using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Slider sensitivitySlider;
    [SerializeField] private TMP_Dropdown qualityDropdown;
    [SerializeField] private Toggle fullscreenToggle;

    [SerializeField] private GameObject loadingScreen;
    [SerializeField] private TMP_Text loadingProgress;

    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject background;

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
        {
            Screen.fullScreen = true;
            fullscreenToggle.isOn = true;
        }
        else
        {
            Screen.fullScreen = false;
            fullscreenToggle.isOn = false;
        }

        // set the sensitivity to the last sensitivity value
        if (!PlayerPrefs.HasKey("sensitivity"))
            PlayerPrefs.SetInt("sensitivity", 50);
        sensitivitySlider.value = PlayerPrefs.GetFloat("sensitivity");

        // play menu music from audio manager
        audioManager.Play("MenuMusic");
    }

    private void Update()
    {
        GameObject selectedObject = EventSystem.current.currentSelectedGameObject;
        if((selectedObject == null || selectedObject.activeInHierarchy == false) && Input.GetAxis("Vertical") != 0)
        {
            Selectable.allSelectablesArray[0].Select();
        }
    }
    
    public void PlayGame(int mode)
    {
        //SceneManager.LoadScene(1);
        mainMenu.SetActive(false);
        background.SetActive(false);
        loadingScreen.SetActive(true);
        GameManager.gameMode = mode;
        GameManager.lastCheckpoint = Vector3.zero;
        StartCoroutine(LoadAsynchronously());
    }

    IEnumerator LoadAsynchronously()
    {
        AsyncOperation op = SceneManager.LoadSceneAsync(1);

        op.allowSceneActivation = false;

        while (!op.isDone)
        {
            //loadingProgress.SetText(Mathf.Clamp01(op.progress)/.9f * 100f + "%");
            if (op.progress >= 0.9f)
            {
                loadingProgress.SetText("Press any key to continue");
                if (Input.anyKeyDown)
                {
                    op.allowSceneActivation = true;
                }

            }
            yield return null;

        }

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

    public void SetSensitivity(float sensitivity)
    {
        FindObjectOfType<CameraManager>().SetSensitivity(sensitivity);
        PlayerPrefs.SetFloat("sensitivity", sensitivity);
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
