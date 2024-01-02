using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New FallPotion", menuName = "Inventory System/FallPotion")]
public class FallPotion : Item
{


    public override void Use()
    {
        GameManager gameManager = FindObjectOfType<GameManager>();
        gameManager.activeFallPotion = true;
        gameManager.ReduceFallDamage(this);
    }


}