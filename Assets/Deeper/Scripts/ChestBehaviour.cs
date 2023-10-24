using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.UI;

public class ChestBehaviour : MonoBehaviour
{
    [SerializeField] private Animator chestAnimation;
    [SerializeField] private GameObject popUp;
    private bool isTrigger, isOpened;


    // Start is called before the first frame update
    void Start()
    {
        isTrigger = false;
        isOpened = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && isTrigger)
        {
            chestAnimation.SetTrigger("OpeningCondition");
            popUp.SetActive(false);
            isOpened = true;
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
}
