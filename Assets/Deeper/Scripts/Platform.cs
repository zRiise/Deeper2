using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Platform : MonoBehaviour
{
    [SerializeField] private float updateInterval = 1f;
    // Start is called before the first frame update
    void Start()
    {
        InvokeRepeating("UpdateInterval",updateInterval,updateInterval);
    }

    // Update is called once per frame
    void UpdateInterval()
    {
        Renderer renderer = GetComponent<Renderer>();
        renderer.material.color = RandomColor();
    }

    // Generate a random color value.
    Color RandomColor()
    {
        return new Color(Random.value, Random.value, Random.value);
    }
}
