using UnityEngine;
using System;

[Serializable]
public class Item : ScriptableObject
{
    [SerializeField] protected Sprite sprite;
    [SerializeField] protected ItemType type;
    [SerializeField] [TextArea(15,20)] protected string description;

    public string GetDescription()
    {
        return description;
    }

    public Sprite GetSprite()
    {
        return sprite;
    }

    public ItemType GetItemType()
    {
        return type;
    }

    // abstract method to use the item
    public virtual void Use(){}
}

public enum ItemType
    {
        Bandage,
        Medikit,
        GravityPotion,
        FallPotion,
        Checkpoint,
        Empty,
    }