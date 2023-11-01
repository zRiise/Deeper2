using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum ItemType
{
    Bandage,
    Medikit,
    Grapple,
    Checkpoint,
    Default,
}
public abstract class ItemObject : ScriptableObject
{
    public Sprite sprite;
    public ItemType type;
    [TextArea(15,20)]
    public string description;


    public virtual void useObject(){}
}
