using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float forwardMovement;
    [SerializeField] private float horizontalMovement;
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpForce = 10;
    [SerializeField] private Rigidbody playerRB;
    
    // Start is called before the first frame update
    void Start()
    {
        playerRB = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        GetComponent<Renderer>().material.color = Color.red;
        // x = x + speed * delta_time
        horizontalMovement = Input.GetAxis("Horizontal");
        forwardMovement = Input.GetAxis("Vertical");
        transform.position += speed * horizontalMovement * Time.deltaTime * Vector3.right +
                              speed * forwardMovement * Time.deltaTime * Vector3.forward;
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (playerRB.velocity.y > -0.5 && playerRB.velocity.y < 0.5)
            {
                playerRB.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            }
        }
    }

    /*private void OnTriggerEnter(Collider col)
    {
        if (col.CompareTag("Increase"))
        {
            float volume1 = transform.localScale.x * transform.localScale.y;
            float volume2 = col.gameObject.transform.localScale.x * col.gameObject.transform.localScale.y;

            float scale = Mathf.Sqrt(volume1 + 2*volume2);

            transform.localScale = new Vector3(scale, scale, 0);
            Destroy(col.gameObject);
        }else if (col.CompareTag("Decrease"))
        {
            float volume1 = transform.localScale.x * transform.localScale.y;
            float volume2 = col.gameObject.transform.localScale.x * col.gameObject.transform.localScale.y;

            float scale = Mathf.Sqrt(Mathf.Abs(volume1 - 2*volume2));

            transform.localScale = new Vector3(scale, scale, 0);
            Destroy(col.gameObject);
        }else if (col.CompareTag("Death"))
        {
            Destroy(gameObject);
            Destroy(col.gameObject);
        }
    }*/
}
