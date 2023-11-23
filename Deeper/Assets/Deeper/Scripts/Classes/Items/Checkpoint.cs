using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Checkpoint", menuName = "Inventory System/Checkpoint")]
public class CheckPoint : Item
{
    private int restoreHealthValue = 50;
    
    public override void Use()
    {
        FindObjectOfType<GameManager>().Heal(restoreHealthValue);
    }
}
