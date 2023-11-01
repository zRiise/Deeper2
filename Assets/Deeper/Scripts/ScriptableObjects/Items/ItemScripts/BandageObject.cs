using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Bandage Object", menuName = "Inventory System/Items/Bandage")]
public class BandageObject : ItemObject
{
    public int restoreHealthValue=25;

    public override void useObject()
    {
        FindObjectOfType<GameManager>().Heal(restoreHealthValue);
    }
}
