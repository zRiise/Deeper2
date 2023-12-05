using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MessageForPlayer : MonoBehaviour
{
    

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameMenu menu = FindObjectOfType<GameMenu>();
            menu.EndgameMenu();
        }
    }

    
}
