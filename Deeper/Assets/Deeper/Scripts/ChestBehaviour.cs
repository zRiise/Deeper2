using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class ChestBehaviour : MonoBehaviour
{
    [SerializeField] private Animator chestAnimation;
    [SerializeField] private GameObject popUp;
    [SerializeField] private ParticleSystem particles;
    [SerializeField] private GameObject alert;
    private bool isTrigger, isOpened;
    public TMP_Text AlertTxt;
    [SerializeField] private GameObject AlertItemImage;

    [SerializeField] private InventoryManager inventory;
    [SerializeField] private Item item;

    // Start is called before the first frame update
    void Start()
    {
        isTrigger = false;
        isOpened = false;
        particles.Stop();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Interact") && isTrigger)
        {
            chestAnimation.SetTrigger("OpeningCondition");
            popUp.SetActive(false);
            isOpened = true;
            StartCoroutine(OpenDelay());
        }

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isOpened)
        {
            popUp.SetActive(true);
            isTrigger = true;
            chestAnimation.SetBool("IdleCondition", true);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            popUp.SetActive(false);
            chestAnimation.SetBool("IdleCondition", false);
            isTrigger = false;
        }
    }

    private IEnumerator OpenDelay()
    {
        yield return new WaitForSeconds(1.2f);
        inventory.AddItem(item, 1);
        particles.Play();
        ShowChestAlert();
    }

    private void ShowChestAlert()
    {
        AlertTxt.text = item.GetItemType().ToString();
        AlertTxt.color = Color.green;
        AlertTxt.alignment = TextAlignmentOptions.Bottom;
        AlertTxt.alignment = TextAlignmentOptions.Center;
        AlertItemImage.GetComponent<SpriteRenderer>().sprite = item.GetSprite();
        AlertItemImage.GetComponent<SpriteRenderer>().transform.localScale = Vector3.one;
        alert.SetActive(true);
        StartCoroutine(DisableChestAlert());
    }

    private IEnumerator DisableChestAlert()
    {
        yield return new WaitForSeconds(2.5f);
        alert.SetActive(false);
    }
}
