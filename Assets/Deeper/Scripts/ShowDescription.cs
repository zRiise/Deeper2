using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShowDescription : MonoBehaviour
{

    public InventoryObject inventory;
    public Image imageDescription;
    public int indexInventory;
    [SerializeField] private TextMeshProUGUI descriptionToDisplay;
    [SerializeField] private Image imageToDisplay;
    [SerializeField] private DisplayInventory displayInventory;


    public void HoverDetails()
    {
        descriptionToDisplay.text = inventory.Container[indexInventory].item.description;
        imageToDisplay.sprite = inventory.Container[indexInventory].item.sprite;
        imageDescription.rectTransform.localScale = Vector3.one;
    }

    public void HideDetails()
    {
        imageDescription.rectTransform.localScale = Vector3.zero;
    }

    public void UpdateIconFavorite()
    {
        displayInventory.UpdateIconFavoriteItem(indexInventory);
    }
}
