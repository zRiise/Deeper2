using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEditor.Progress;

[CreateAssetMenu(fileName = "New Inventory", menuName = "Inventory System/Inventory")]
public class InventoryObject : ScriptableObject
{
    public List<InventorySlot> Container;
    public List<InventorySlot> defaultContainer;

    public void DeleteItem(int index, int amount)
    {
        Container[index].RemoveAmount(amount);
        if(Container[index].amount == 0f)
        {
            Container[index].item = defaultContainer[index].item;
        }
    }
    public void AddItem(ItemObject item, int amount)
    {
        bool hasItem = false;
        for (int i = 0; i < Container.Count; i++) 
        {
            if (Container[i].item == item) 
            {
                Container[i].AddAmount(amount);
                hasItem = true;
                break;
            }
        }
        if (!hasItem)
        {
            for (int i = 0; i < Container.Count; i++)
            {
                if (Container[i].item.type == ItemType.Default)
                {
                    Container[i].item = item;
                    Container[i].amount = +amount;
                    //Container.Add(new InventorySlot(item, amount));
                    break;
                }
            }
        }
    }
}


[System.Serializable]
public class InventorySlot
{
    public ItemObject item;
    public int amount;
    public InventorySlot(ItemObject item, int amount)
    {
        this.item = item;
        this.amount = amount;
    }
    public void AddAmount(int value)
    {
        amount += value;
    }

    public void RemoveAmount(int value)
    {
        amount -= value;
    }
}

