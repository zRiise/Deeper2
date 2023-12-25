using System.Collections;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Slider healthBar;
    public Gradient healthGradient;
    public Image healthFill;

    public float TimeLeft;
    [SerializeField] public bool TimerOn = false;
    [SerializeField] private Animator showInventory;
    [SerializeField] private GameObject itemActiveBanner;
    [SerializeField] private Image itemActiveImage;
    [SerializeField] private GameObject timer;
    [SerializeField] private TMP_Text TimerTxt;

    [SerializeField] private GameObject interactPopUp;

    [SerializeField] private GameObject alert;
    [SerializeField] private TMP_Text alertTxt;
    [SerializeField] private Image alertItemImage;

    [SerializeField] private GameObject diaryUI;
    [SerializeField] private TMP_Text diaryText;
    public bool diaryOpen = false;

    public bool inventoryOpen = false;
    private GameManager gameManager;
    private CameraManager cameraManager;

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
        cameraManager = FindObjectOfType<CameraManager>();
    }
    
    void Update()
    {
        if (Input.GetButtonDown("Inventory") && !gameManager.gameIsPaused)
        {
            showInventory.SetTrigger("Show");
            Selectable.allSelectablesArray[0].Select();

            // cursor management
            if (!inventoryOpen)
            {
                cameraManager.SetSensitivity(0);
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                inventoryOpen = true;

                for(int i = 0; i < showInventory.transform.childCount; i++)
                {
                    GameObject itemCell = showInventory.transform.GetChild(i).transform.GetChild(1).gameObject;
                    if (itemCell.GetComponent<Image>().enabled)
                        itemCell.GetComponent<Button>().enabled = true;
                }
            }
            else
            {
                cameraManager.SetSensitivity(PlayerPrefs.GetFloat("sensitivity"));
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                inventoryOpen = false;

                for(int i = 0; i < showInventory.transform.childCount; i++)
                {
                    showInventory.transform.GetChild(i).transform.GetChild(1).GetComponent<Button>().enabled = false;
                }
            }
        }

        if (TimerOn)
        {
            timer.SetActive(true);
            if (TimeLeft > 0)
            {
                TimeLeft -= Time.deltaTime;
                UpdateTimer(TimeLeft);
            }
            else
            {
                TimeLeft = 0;
                TimerOn = false;
                timer.SetActive(false);
            }
        }

    }

    void UpdateTimer(float currentTime)
    {
        NumberFormatInfo nfi = new NumberFormatInfo();
        nfi.NumberDecimalSeparator = ".";
        TimerTxt.text = currentTime.ToString("F1", nfi);

    }

    public void ActiveItemBanner(Sprite itemImage)
    {
        itemActiveBanner.SetActive(true);
        itemActiveImage.sprite = itemImage;
    }

    public void DisactiveItemBanner()
    {
        itemActiveBanner.SetActive(false);
    }

    public void SetMaxHealth(int maxHealth)
    {
        healthBar.maxValue = maxHealth;
        healthBar.value = maxHealth;
        healthFill.color = healthGradient.Evaluate(1f);
    }

    public void SetHealth(int health)
    {
        healthBar.value = health;
        healthFill.color = healthGradient.Evaluate(healthBar.normalizedValue);
    }

    public void ShowInteractPopUp()
    {
        interactPopUp.SetActive(true);
    }

    public void HideInteractPopUp()
    {
        interactPopUp.SetActive(false);
    }

    public void ShowChestAlert(Item item)
    {
        alertTxt.text = item.GetItemType().ToString();
        alertItemImage.sprite = item.GetSprite();
        alert.SetActive(true);
        StartCoroutine(DisableChestAlert());
    }

    private IEnumerator DisableChestAlert()
    {
        yield return new WaitForSeconds(2.5f);
        alert.SetActive(false);
    }

    public void ShowDiary(string text)
    {
        diaryOpen = true;
        cameraManager.SetSensitivity(0);
        Selectable.allSelectablesArray[0].Select();
        diaryText.text = text;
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
        StartCoroutine(CloseDiaryDelay());
        cameraManager.SetSensitivity(PlayerPrefs.GetFloat("sensitivity"));
    }

    IEnumerator CloseDiaryDelay()
    {
        yield return new WaitForSeconds(0.01f);
        diaryOpen = false;
    }

}
