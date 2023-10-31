using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.Progress;

public class InventoryManager : MonoBehaviour
{
    [SerializeField] private Image favoriteItem;
    [SerializeField] private TextMeshProUGUI textFavoriteItem;
    [SerializeField] private List<TextMeshProUGUI> numberItems;
    [SerializeField] private List<Image> artworkImages;

    [SerializeField] private TextMeshProUGUI descriptionToDisplay;
    [SerializeField] private Image imageToDisplay;
    [SerializeField] private Image imageDescription;

    public InventoryObject inventory;

    public int indexFavoreItem;

    public void UpdateInventory()
    {
        for (int i = 0; i < inventory.Container.Count; i++)
        {
            if (inventory.Container[i].item.type != ItemType.Default)
            {
                numberItems[i].text = inventory.Container[i].amount.ToString();
                artworkImages[i].sprite = inventory.Container[i].item.sprite;
                artworkImages[i].transform.localScale = Vector3.one;
            }
            else
            {
                numberItems[i].text = "";
                artworkImages[i].sprite = inventory.Container[i].item.sprite;
                artworkImages[i].transform.localScale = Vector3.zero;
            }
        }
    }

    public void UpdateIconFavoriteItem(int index)
    {
        if (inventory.Container[index].item.type != ItemType.Default)
        {
            favoriteItem.transform.localScale = Vector3.one;
            favoriteItem.sprite = inventory.Container[index].item.sprite;
            textFavoriteItem.text = inventory.Container[index].amount.ToString();
            indexFavoreItem = index;
        }
        else 
        {
            favoriteItem.transform.localScale = Vector3.zero;
        }
    }


    public ItemObject GetItem(int index)
    {
        return inventory.Container[index].item;
    }

    public void HoverDetails(int index)
    {
        descriptionToDisplay.text = inventory.Container[index].item.description;
        imageToDisplay.sprite = inventory.Container[index].item.sprite;
        imageDescription.rectTransform.localScale = Vector3.one;
    }

    public void HideDetails()
    {
        imageDescription.rectTransform.localScale = Vector3.zero;
    }

    public void useItem(int index)
    {
        GetItem(index).useObject();
        inventory.DeleteItem(index, 1);
        UpdateInventory();

        if (index == indexFavoreItem)
        {
            UpdateIconFavoriteItem(indexFavoreItem);
        }
    }


}
