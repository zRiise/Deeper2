using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Medikit Object", menuName = "Inventory System/Items/Medikit")]
public class MedikitObject : ItemObject
{
    public int restoreHealthValue = 50;

    public override void useObject()
    {
        FindObjectOfType<GameManager>().Heal(restoreHealthValue);
    }
}
