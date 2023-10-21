using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coin : MonoBehaviour
{
    //[SerializeField] private AudioSource audioSource;
    //[SerializeField] private AudioClip coinSound;
    
    /*private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }*/
    private void OnTriggerEnter(Collider other)
    {
        Inventory inventory = other.GetComponent<Inventory>();
        if (inventory != null)
        {
            inventory.CollectingDiamond();
            //StartCoroutine(WaitCoin());
            Destroy(gameObject);
        }
    }
    /*IEnumerator WaitCoin()
    {
        if (audioSource != null)
        {
            audioSource.PlayOneShot(coinSound);
        }
        yield return new WaitForSeconds(5f);
    }*/
}
