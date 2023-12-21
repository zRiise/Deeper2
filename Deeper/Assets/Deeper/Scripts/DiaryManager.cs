using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.ParticleSystem;

public class DiaryManager : MonoBehaviour
{
    [SerializeField] private GameObject diaryUI;

    private bool isTrigger;
    private GameManager gameManager;
    private UIManager ui;


    void Start()
    {
        isTrigger = false;

        ui = FindAnyObjectByType<UIManager>();
        gameManager = FindObjectOfType<GameManager>();
    }
    void Update()
    {
        if (Input.GetButtonDown("Interact") && isTrigger && !gameManager.gameIsPaused)
        {
            ui.HideInteractPopUp();
            ShowDiary();
            isTrigger = false;
        }

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ui.ShowInteractPopUp();
            isTrigger = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ui.HideInteractPopUp();
            isTrigger = false;
        }
    }

    public void ShowDiary()
    {
        diaryUI.SetActive(true);
        // show cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void HideDiary()
    {
        // hide cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        diaryUI.SetActive(false);
    }

}
