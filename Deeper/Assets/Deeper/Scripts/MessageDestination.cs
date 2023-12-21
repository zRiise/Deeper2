using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MessageDestination : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI metersText;
    [SerializeField] private GameObject currentPosition;
    [SerializeField] private GameObject destinationDestinationPosition;

    private float distance;
    void Update()
    {
        computeDistance();
        metersText.text = ((int)distance).ToString() + " m";
    }

    public void computeDistance()
    {
        distance = Vector3.Distance(currentPosition.transform.position, destinationDestinationPosition.transform.position);
        
    }
}
