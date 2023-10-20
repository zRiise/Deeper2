using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Inventory : MonoBehaviour
{
    public int nDiamonds { get; private set; }
    public UnityEvent<Inventory> OnCoinCollected;
    public void CollectingDiamond()
    {
        nDiamonds++;
        OnCoinCollected.Invoke(this);
    }
}
