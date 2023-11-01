using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class InventoryClicksManager : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private InventoryManager inventoryManager;

    public int indexInventory;

    public void OnPointerClick(PointerEventData eventData) 
    {
        if(eventData.button == PointerEventData.InputButton.Left) 
        {
            inventoryManager.UpdateIconFavoriteItem(indexInventory);    
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            useItem(indexInventory);
        }
    }

    public void useItem(int index)
    {
        inventoryManager.useItem(index);
    }


    public void HoverDetails()
    {
        inventoryManager.HoverDetails(indexInventory);
    }

    public void HideDetails()
    {
        inventoryManager.HideDetails();
    }

    public void UpdateIconFavorite()
    {
        inventoryManager.UpdateIconFavoriteItem(indexInventory);
    }


}
