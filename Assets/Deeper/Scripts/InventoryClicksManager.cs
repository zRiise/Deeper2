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
            useItem(showDescription.indexInventory);
        }
    }

    private void useItem(int index)
    {
        displayInventory.GetItem(index).useObject();
        showDescription.inventory.DeleteItem(index, 1);
        displayInventory.UpdateInventory();

        if(index == displayInventory.indexFavoreItem)
        {
            displayInventory.UpdateIconFavoriteItem(displayInventory.indexFavoreItem);
        }
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            useItem(displayInventory.indexFavoreItem);
        }
    }
}
