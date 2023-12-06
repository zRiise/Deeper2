using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New FallPotion", menuName = "Inventory System/FallPotion")]
public class FallPotion : Item
{

    public override void Use()
    {
        FindObjectOfType<GameManager>().CancelFallDamage();
        FindObjectOfType<UIManager>().TimerOn = true;
        FindObjectOfType<UIManager>().TimeLeft = 2f;
    }


}

