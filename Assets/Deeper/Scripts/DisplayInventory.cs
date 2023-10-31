using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.Progress;

public class DisplayInventory : MonoBehaviour
{
    [SerializeField] private Image favoriteItem;
    [SerializeField] private TextMeshProUGUI textFavoriteItem;
    [SerializeField] private InventoryObject inventory;
    [SerializeField] private List<TextMeshProUGUI> numberItems;
    [SerializeField] private List<Image> artworkImages;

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

}
