using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Medikit", menuName = "Inventory System/Medikit")]
public class Medikit : Item
{
    private int restoreHealthValue = 50;
    
    public override void Use()
    {
        FindObjectOfType<GameManager>().Heal(restoreHealthValue);
    }
}

