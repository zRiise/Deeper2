using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    [SerializeField] private List<TextMeshProUGUI> numberItems;
    [SerializeField] private List<Image> artworkImages;

    [SerializeField] private Image favoriteItem;
    [SerializeField] private TextMeshProUGUI textFavoriteItem;
    [SerializeField] private TextMeshProUGUI descriptionToDisplay;
    [SerializeField] private TextMeshProUGUI titleToDisplay;
    [SerializeField] private GameObject imageDescription;

    private int indexFavoriteItem = -1;
    private List<Slot> inventoryList = new();

    void Start()
    {
        // at start the inventory is filled by Empty items
        for (int i = 0; i < artworkImages.Count; i++) 
        {
            inventoryList.Add(new Slot());
            inventoryList[i].SetItem(ScriptableObject.CreateInstance<Empty>());
        }
        UpdateInventoryUI();
    }

    public void DeleteItem(int index, int amount)
    {
        inventoryList[index].DecreaseAmount(amount);

        // if there are no items anymore, empty the slot
        if(inventoryList[index].GetAmount() == 0)
        {
            inventoryList[index].SetItem(ScriptableObject.CreateInstance<Empty>());
        }

        UpdateInventoryUI();
    }

    public void AddItem(Item item, int amount)
    {
        bool hasItem = false;

        // search for the item type -> if it's already in the inventory increase the amount, otherwise add it at first Empty slot
        for (int i = 0; i < inventoryList.Count; i++) 
        {
            if (inventoryList[i].GetItem().GetItemType() == item.GetItemType()) 
            {
                inventoryList[i].IncreaseAmount(amount);
                hasItem = true;
                break;
            }
        }
        if (!hasItem)
        {
            for (int i = 0; i < inventoryList.Count; i++)
            {
                if (inventoryList[i].GetItem().GetItemType() == ItemType.Empty)
                {
                    inventoryList[i].SetItem(item);
                    inventoryList[i].IncreaseAmount(amount);
                    break;
                }
            }
        }

        UpdateInventoryUI();
    }

    // update inventory UI with new items
    private void UpdateInventoryUI()
    {
        for (int i = 0; i < inventoryList.Count; i++)
        {
            if (inventoryList[i].GetItem().GetItemType() != ItemType.Empty)
            {
                numberItems[i].text = inventoryList[i].GetAmount().ToString();
                artworkImages[i].sprite = inventoryList[i].GetItem().GetSprite();
                artworkImages[i].transform.localScale = Vector3.one;
            }
            else
            {
                numberItems[i].text = "";
                artworkImages[i].sprite = inventoryList[i].GetItem().GetSprite();
                artworkImages[i].transform.localScale = Vector3.zero;
            }
        }
    }

    // update favorite item UI with new favorite item
    public void UpdateFavoriteItemUI(int index)
    {
        if (inventoryList[index].GetItem().GetItemType() != ItemType.Empty)
        {
            favoriteItem.transform.localScale = Vector3.one;
            favoriteItem.sprite = inventoryList[index].GetItem().GetSprite();
            textFavoriteItem.text = inventoryList[index].GetAmount().ToString();
            indexFavoriteItem = index;
        }
        else 
        {
            favoriteItem.transform.localScale = Vector3.zero;
        }
    }

    // display description when hover the image
    public void HoverDetails(int index)
    {
        descriptionToDisplay.text = inventoryList[index].GetItem().GetDescription();
        titleToDisplay.text = inventoryList[index].GetItem().GetType().ToString();
        imageDescription.SetActive(true);
    }

    // hide description when mouse exits image
    public void HideDetails()
    {
        imageDescription.SetActive(false);
    }
    
    // use item when click the image
    public void UseItem(int index)
    {
        inventoryList[index].GetItem().Use();
        DeleteItem(index, 1);

        if (index == indexFavoriteItem)
        {
            UpdateFavoriteItemUI(indexFavoriteItem);
        }
    }

    
}

public class Slot 
{
    private Item item;
    private int amount;

    public Item GetItem()
    {
        return item;
    }

    public void SetItem(Item item)
    {
        this.item = item;
    }

    public int GetAmount()
    {
        return amount;
    }

    public void IncreaseAmount(int amount)
    {
        this.amount += amount;
    }

    public void DecreaseAmount(int amount)
    {
        this.amount -= amount;
    }
}
