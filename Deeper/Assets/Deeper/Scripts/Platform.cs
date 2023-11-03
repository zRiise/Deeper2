using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Platform : MonoBehaviour, IEnumerable
{
    [SerializeField] private float updateInterval = 1f;

    //[SerializeField] private float speed = 5f;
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

    /*public float GetSpeed()
    {
        return speed;
    }
    
    public void SetSpeed(float speed)
    {
        this.speed = speed;
    }*/

    public IEnumerator GetEnumerator()
    {
        throw new System.NotImplementedException();
    }
}
