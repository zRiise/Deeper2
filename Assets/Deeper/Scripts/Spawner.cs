using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    Vector3 position = Vector3.zero;
    private bool isThere = false;
    private bool changeVerse = false;
    [SerializeField] private float speed = 5f;
    [SerializeField] private Platform platform1, platform2, platform3, platform4, platform5;
    [SerializeField] private Platform block1, block2, block3, block4, block5;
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
        //Platform platform;
        //platform = Instantiate(block, position, Quaternion.identity);
    }

    // Update is called once per frame
    void Update()
    {
        if (PlayerController.GetPlayerController().transform.position.y < 16f)
        {
            
            //if (Vector3.Distance(position, PlayerController.GetPlayerController().transform.position) < 10){
            if (!isThere)
            {
                position.x = 7;
                position.y = 11.2f;
                position.z = 113.6f;
                platform1 = Instantiate(block1, position, Quaternion.identity);
                position.x = 7;
                position.y = 9.1f;
                position.z = 121.4f;
                platform2 = Instantiate(block2, position, Quaternion.identity);
                position.x = 7;
                position.y = 7.1f;
                position.z = 129.6f;
                platform3 = Instantiate(block3, position, Quaternion.identity);
                position.x = 7;
                position.y = 4.8f;
                position.z = 137.9f;
                platform4 = Instantiate(block4, position, Quaternion.identity);
                position.x = 7;
                position.y = 2.6f;
                position.z = 147;
                platform5 = Instantiate(block5, position, Quaternion.identity);

                isThere = true;
            }
        }
        else if (block1 != null && block2 != null && block3 != null && block4 != null && block5 != null &&
                 platform1 != null && platform2 != null && platform3 != null && platform4 != null &&
                 platform5 != null)
        {
            Destroy(platform1.gameObject);
            Destroy(platform2.gameObject);
            Destroy(platform3.gameObject);
            Destroy(platform4.gameObject);
            Destroy(platform5.gameObject);

            isThere = false;
        }

        if (isThere)
        {
            if (!changeVerse)
            {
                platform1.transform.position += speed * Time.deltaTime * Vector3.left;
                platform2.transform.position += speed * Time.deltaTime * Vector3.right;
                platform3.transform.position += speed * Time.deltaTime * Vector3.left;
                platform4.transform.position += speed * Time.deltaTime * Vector3.right;
                platform5.transform.position += speed * Time.deltaTime * Vector3.left;
            }
            if (changeVerse)
            {
                platform1.transform.position += speed * Time.deltaTime * Vector3.right;
                platform2.transform.position += speed * Time.deltaTime * Vector3.left;
                platform3.transform.position += speed * Time.deltaTime * Vector3.right;
                platform4.transform.position += speed * Time.deltaTime * Vector3.left;
                platform5.transform.position += speed * Time.deltaTime * Vector3.right;
            }

            if (platform1.transform.position.x >= -0.1f && platform1.transform.position.x <= 0.1f)
            {
                changeVerse = true;
            }else if (platform1.transform.position.x >= 13.9f && platform1.transform.position.x <= 14.1f)
            {
                changeVerse = false;
            }
        }
    }
}