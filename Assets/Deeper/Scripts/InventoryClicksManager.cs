using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class InventoryClicksManager : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private DisplayInventory displayInventory;
    [SerializeField] private ShowDescription showDescription;
    public void OnPointerClick(PointerEventData eventData) 
    {
        if(eventData.button == PointerEventData.InputButton.Left) 
        {
            showDescription.UpdateIconFavorite();
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            showDescription.inventory.DeleteItem(showDescription.indexInventory, 1);
            displayInventory.UpdateInventory();

            if(showDescription.indexInventory == displayInventory.indexFavoreItem)
            {
                displayInventory.UpdateIconFavoriteItem(displayInventory.indexFavoreItem);
            }

            // use the item: here you will put the code of what the specific item does
        }
    }
    
}
