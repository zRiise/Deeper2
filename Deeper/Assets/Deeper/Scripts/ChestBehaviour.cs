using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChestBehaviour : MonoBehaviour
{
    [SerializeField] private Animator chestAnimation;
    [SerializeField] private ParticleSystem particles;
    [SerializeField] private Item item;
    
    private bool isTrigger, isOpened;

    private InventoryManager inventory;
    private UIManager ui;
    private GameManager gameManager;

    // Start is called before the first frame update
    void Start()
    {
        isTrigger = false;
        isOpened = false;
        particles.Stop();
        
        ui = FindAnyObjectByType<UIManager>();
        inventory = FindAnyObjectByType<InventoryManager>();
        gameManager = FindObjectOfType<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Interact") && isTrigger && !gameManager.gameIsPaused)
        {
            chestAnimation.SetTrigger("OpeningCondition");
            ui.HideInteractPopUp();
            isOpened = true;
            isTrigger = false;
            StartCoroutine(OpenDelay());
        }

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isOpened)
        {
            ui.ShowInteractPopUp();
            isTrigger = true;
            chestAnimation.SetBool("IdleCondition", true);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ui.HideInteractPopUp();
            chestAnimation.SetBool("IdleCondition", false);
            isTrigger = false;
        }
    }

    private IEnumerator OpenDelay()
    {
        yield return new WaitForSeconds(1.2f);
        inventory.AddItem(item, 1);
        particles.Play();
        ui.ShowChestAlert(item);
    }
}
