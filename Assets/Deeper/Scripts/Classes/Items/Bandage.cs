using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Bandage", menuName = "Inventory System/Bandage")]
public class Bandage : Item
{
    private int restoreHealthValue = 25;
    
    public override void Use()
    {
        FindObjectOfType<GameManager>().Heal(restoreHealthValue);
    }
}

