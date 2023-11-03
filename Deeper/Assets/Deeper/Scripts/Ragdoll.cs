using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ragdoll : MonoBehaviour
{
    private Rigidbody[] ragdollRigidbodies;
    private CapsuleCollider[] ragdollCapsulecollider;
    private Animator animator;
    private PlayerController playerController;

    void Awake()
    {
        ragdollRigidbodies = GetComponentsInChildren<Rigidbody>();
        ragdollCapsulecollider = GetComponentsInChildren<CapsuleCollider>();
        animator = GetComponentInChildren<Animator>();
        playerController = GetComponent<PlayerController>();
        DisableRagdoll();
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
        playerController.enabled = true;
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
        playerController.enabled = false;
    }

}

