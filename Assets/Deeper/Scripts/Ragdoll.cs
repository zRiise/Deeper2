using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Ragdoll : MonoBehaviour
{
    public Rigidbody[] ragdollRigidbodies;
    public CapsuleCollider[] ragdollCapsulecollider;
    public Animator animator;
    public PlayerControllerNew playerControllerNew;



    // Start is called before the first frame update
    void Awake()
    {
        ragdollRigidbodies = GetComponentsInChildren<Rigidbody>();
        ragdollCapsulecollider = GetComponentsInChildren<CapsuleCollider>();
        animator = GetComponentInChildren<Animator>();
        playerControllerNew = GetComponent<PlayerControllerNew>();
        DisableRagdoll();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void DisableRagdoll()
    {
        foreach (var rigidbody in ragdollRigidbodies)
        {
            rigidbody.isKinematic = true;
        }
        foreach (var capsulecollider in ragdollCapsulecollider)
        {
            capsulecollider.GetComponent<CapsuleCollider>().enabled = false;
        }
        ragdollCapsulecollider[0].enabled = true;
        ragdollCapsulecollider[1].enabled = true;

        animator.enabled = true;
        playerControllerNew.enabled = true;
    }

    public void EnableRagdoll()
    {
        foreach (var rigidbody in ragdollRigidbodies)
        {
            rigidbody.isKinematic = false;
        }
        foreach (var capsulecollider in ragdollCapsulecollider)
        {
            capsulecollider.GetComponent<CapsuleCollider>().enabled = true;
        }
        animator.enabled = false;
        playerControllerNew.enabled = false;
    }

}

