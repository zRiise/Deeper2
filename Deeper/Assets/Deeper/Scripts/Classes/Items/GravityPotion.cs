using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New GravityPotion", menuName = "Inventory System/GravityPotion")]
public class GravityPotion : Item
{


    public override void Use()
    {
        GameManager.activeGravityPotion = true;
        FindObjectOfType<GameManager>().ReduceGravityScale(this);

    }


}