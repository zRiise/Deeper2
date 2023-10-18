using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    Vector3 position = Vector3.zero;
    private bool isThere = false;
    Platform platform;
    [SerializeField] private Platform block;
    [SerializeField] private float increaseProbability = 0.5f;
    [SerializeField] private float decreaseProbability = 0.25f;
    [SerializeField] private float minWait = 0.2f;
    [SerializeField] private float maxWait = 0.5f;


    public enum MovingObjectType
    {
        Block
    }
    // Start is called before the first frame update
    void Start()
    {
        position.x = 7;
        position.y = 20;
        position.z = 91;
        //Platform platform;
        //platform = Instantiate(block, position, Quaternion.identity);
    }

    // Update is called once per frame
    void Update()
    {
        if (Vector3.Distance(position, PlayerController.GetPlayerController().transform.position) < 10){
            if (!isThere)
            {
                platform = Instantiate(block, position, Quaternion.identity);
                isThere = true;
            }
        }
        else if (block != null && platform != null)
        {
            Destroy(platform.gameObject);
            isThere = false;
        }
    }
}
