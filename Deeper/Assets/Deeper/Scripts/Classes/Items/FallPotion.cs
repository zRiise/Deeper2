using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New FallPotion", menuName = "Inventory System/FallPotion")]
public class FallPotion : Item
{


    public override void Use()
    {
        GameManager.activeFallPotion = true;
        FindObjectOfType<GameManager>().ReduceFallDamage(this);
    }


}