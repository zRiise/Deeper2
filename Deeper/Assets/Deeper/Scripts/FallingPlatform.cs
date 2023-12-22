using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FallingPlatform : MonoBehaviour
{
    [SerializeField] private float timeToMove;
    [SerializeField] private float timeToFall;
    [SerializeField] private float Xshift;
    [SerializeField] private float Zshift;
    [SerializeField] private float timeToDespawn;

    private Vector3 rightPosition;
    private Vector3 leftPosition;

    private Vector3 initialPosition;
    private Quaternion initialRotation;

    private float elapsedTime;
    private Vector3 nextTarget;
    private Vector3 startPosition;

    private bool isShaking = false;
    private bool isTriggered = false;
    private Rigidbody body;

    // Start is called before the first frame update
    void Start()
    {
        initialPosition = transform.position;
        initialRotation = transform.rotation;
        elapsedTime = 0;
        startPosition = transform.position;
        rightPosition = transform.position + new Vector3(Xshift, 0, Zshift);
        leftPosition = transform.position + new Vector3(-Xshift, 0, -Zshift);
        nextTarget = rightPosition;
        body = GetComponent<Rigidbody>();
        isShaking = false;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (isShaking)
            StartShaking();
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.collider.CompareTag("Player") && !isTriggered)
        {
            isTriggered = true;
            body.isKinematic = true;
            isShaking = true;
            StartCoroutine(Fall());
        }
    }

    private void StartShaking()
    {
        elapsedTime += Time.deltaTime;

        float elapsedPercentage = elapsedTime / timeToMove;
        elapsedPercentage = Mathf.SmoothStep(0, 1, elapsedPercentage);
        
        transform.position = Vector3.Lerp(startPosition, nextTarget, elapsedPercentage); // move the platform 

        if (elapsedPercentage >= 1)
        {
            ChangeDirection();
        }
    }

    private void ChangeDirection()
    {
        elapsedTime = 0;
        startPosition = transform.position;

        if (nextTarget == rightPosition)
            nextTarget = leftPosition;
        else
            nextTarget = rightPosition;
    }

    private IEnumerator Fall()
    {
        yield return new WaitForSeconds(timeToFall);
        isShaking = false;
        body.isKinematic = false;
        body.useGravity = true;
        yield return new WaitForSeconds(timeToDespawn);
        // don't destroy because they can be respawned
        body.isKinematic = true;
        gameObject.GetComponent<Collider>().enabled = false;
        gameObject.GetComponent<MeshRenderer>().enabled = false;
        foreach (Collider col in transform.GetComponentsInChildren<Collider>())
        {
            col.enabled = false;
        }
        foreach (MeshRenderer mesh in transform.GetComponentsInChildren<MeshRenderer>())
        {
            mesh.enabled = false;
        }
        //Destroy(gameObject, timeToDespawn);
    }

    public void Respawn()
    {
        // stop the falling
        StopAllCoroutines();
        body.isKinematic = true;    
        
        // reset all variables
        body.useGravity = false;    
        isTriggered = false;
        transform.SetPositionAndRotation(initialPosition, initialRotation);
        gameObject.GetComponent<Collider>().enabled = true;
        gameObject.GetComponent<MeshRenderer>().enabled = true;
        foreach (Collider col in transform.GetComponentsInChildren<Collider>())
        {
            col.enabled = true;
        }
        foreach (MeshRenderer mesh in transform.GetComponentsInChildren<MeshRenderer>())
        {
            mesh.enabled = true;
        }
        elapsedTime = 0;
        body.isKinematic = false;
    }
}
