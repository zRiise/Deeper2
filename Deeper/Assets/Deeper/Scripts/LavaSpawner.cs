using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LavaSpawner : MonoBehaviour
{
    public GameObject lavaRock;
    private Vector3 position;
    private int upperBound;
    private int lowerBound;
    [SerializeField] private float spawnTime = 0.01f;
    
    
    // Start is called before the first frame update
    void Start()
    {
        upperBound = -117;
        lowerBound = -182;
        InvokeRepeating("UpdateInterval", 0,spawnTime);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    void UpdateInterval()
    {
        if (FindObjectOfType<PlayerController>().transform.position.y < upperBound &&
            FindObjectOfType<PlayerController>().transform.position.y > lowerBound)
        {
            position = new Vector3(Random.Range(-92.5f, -120f), -110f, Random.Range(115f, 52.5f));
            GameObject newLavaRock = Instantiate(lavaRock, position, Quaternion.identity);
        }

        //spawnTime = Random.Range(0.1f, 1f);
    }
    
}
