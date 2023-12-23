using UnityEngine;

public class DiaryManager : MonoBehaviour
{
    [SerializeField] private Diary diary;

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
            ui.ShowDiary(diary.GetText());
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

}
