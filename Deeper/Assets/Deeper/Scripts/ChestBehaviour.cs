using System;
using System.Collections;
using UnityEngine;

public class ChestBehaviour : MonoBehaviour
{
    [SerializeField] private Animator chestAnimation;
    [SerializeField] private GameObject popUp;
    [SerializeField] private ParticleSystem particles;
    private bool isTrigger, isOpened;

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
            isTrigger = false;
            chestAnimation.SetBool("IdleCondition", false);
        }
    }

    private IEnumerator OpenDelay()
    {
        yield return new WaitForSeconds(1.2f);
        inventory.AddItem(item, 1);
        particles.Play();
    }
}
