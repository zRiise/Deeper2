using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Slider healthBar;
    public Gradient healthGradient;
    public Image healthFill;
    public TMP_Text TimerTxt;
    public float TimeLeft;
    [SerializeField] public bool TimerOn = false;
    [SerializeField] private Animator showInventory;
    [SerializeField] private GameObject timerItem;

    [SerializeField] private GameObject interactPopUp;

    [SerializeField] private GameObject alert;
    [SerializeField] private TMP_Text alertTxt;
    [SerializeField] private Image alertItemImage;

    private bool inventoryOpen = false;
    private GameManager gameManager;

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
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
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                inventoryOpen = true;
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                inventoryOpen = false;
            }
        }

        if (TimerOn)
        {
            timerItem.SetActive(true);
            if (TimeLeft > 0)
            {
                TimeLeft -= Time.deltaTime;
                UpdateTimer(TimeLeft);
            }
            else
            {
                TimeLeft = 0;
                TimerOn = false;
                timerItem.SetActive(false);
            }
        }
    }

    void UpdateTimer(float currentTime)
    {
        NumberFormatInfo nfi = new NumberFormatInfo();
        nfi.NumberDecimalSeparator = ".";
        TimerTxt.text = currentTime.ToString("F1", nfi);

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

}
