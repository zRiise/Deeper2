using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Platform : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Renderer renderer = GetComponent<Renderer>();
        double randomFloat = Random.Range(0, 1);
        
        if (randomFloat < 0.2)
        {
            renderer.material.color = Color.black;
        }else if (randomFloat < 0.4)
        {
            renderer.material.color = Color.black;
        }else if (randomFloat < 0.6)
        {
            renderer.material.color = Color.yellow;
        }else if (randomFloat < 0.8)
        {
            renderer.material.color = Color.blue;
        }else if (randomFloat < 1)
        {
            renderer.material.color = Color.magenta;
        }
    }
}
