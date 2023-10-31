using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEditor.Progress;

public class PlayerControllerNew : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private CharacterController controller;
    [SerializeField] private Animator anim;
    [SerializeField] private GameObject playerModel;
    [SerializeField] private float moveSpeed;
    [SerializeField] private float jumpForce;
    [SerializeField] private float jumpHorizontalSpeed;
    [SerializeField] private float gravityScale;
    [SerializeField] private float rotateSpeed;
    [SerializeField] private float minFallDamage;
    [SerializeField] private float fallDamageMultiplier;

    private AudioSource audioSource;
    [SerializeField] private AudioClip stepsAudio;
    [SerializeField] private AudioClip landingAudio;
    [SerializeField] private AudioClip jumpAudio;

    private float originalStepOffSet;
    private float horizontalInput;
    private float verticalInput;
    private Vector3 moveDirection;
    private float ySpeed;
    private bool isJumping;

    private GameManager gameManager;

    private Ragdoll ragdoll;
    public InventoryObject inventory;
    public InventoryManager inventoryManager;
    private bool canPick = true;
    private PauseMenu pauseMenuUI;
    [SerializeField] private Animator showInventory;

    void Start()
    {
        originalStepOffSet = controller.stepOffset;
        audioSource = GetComponent<AudioSource>();
        gameManager = FindObjectOfType<GameManager>();
        ragdoll = GetComponent<Ragdoll>();
        pauseMenuUI = FindObjectOfType<PauseMenu>();
    }

    void Update()
    {
        DetectInput();

        // fix controller stepOffset
        if (controller.isGrounded)
            controller.stepOffset = originalStepOffSet;
        else
            controller.stepOffset = 0;
            
        // set variable for animation
        anim.SetFloat("Speed", Mathf.Clamp01(Mathf.Abs(verticalInput) + Mathf.Abs(horizontalInput)));

        if (gameManager.isDead)
        {
            Debug.Log("morto");
            ragdoll.EnableRagdoll();
            //transform.GetComponent<CapsuleCollider>().isTrigger = false;
            //transform.GetComponent<CapsuleCollider>().enabled = false;
            //avatar.GetComponent<CapsuleCollider>().enabled = false;
            transform.GetComponent<PlayerControllerNew>().enabled = false;
            pauseMenuUI.DeathMenu();
        }
    }

    void FixedUpdate()
    {
        MovePlayer();
        OnLand();
        AnimatePlayer();
        ManageCursor();
    }

    private void DetectInput()
    {
        // get the input
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        // if player is on the ground and press Space
        if(Input.GetKeyDown(KeyCode.Space) && controller.isGrounded)
        {
            Jump();
        }

        if (Input.GetKeyDown(KeyCode.I))
        {
            showInventory.SetTrigger("Show");

        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            inventoryManager.useItem(inventoryManager.indexFavoreItem);
        }

    }

    private void ManageCursor()
    {
        if (showInventory.GetCurrentAnimatorStateInfo(0).IsName("ShowInventory"))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    private void MovePlayer()
    {
        // compute grounded movement
        moveDirection = moveSpeed * (transform.forward * verticalInput + transform.right * horizontalInput).normalized;

        // add vertical movement
        moveDirection += new Vector3(0, ySpeed, 0);
        
        // add gravity (decrease ySpeed)
        ySpeed += Physics.gravity.y * gravityScale * Time.deltaTime;

        // speed change based on ground or mid air
        if(controller.isGrounded) 
            controller.Move(Time.deltaTime * moveDirection);
        else
            controller.Move(Time.deltaTime * jumpHorizontalSpeed * moveDirection);

        // add animation and rotation of the player
        if(Mathf.Abs(moveDirection.x) >= 0.5f || Mathf.Abs(moveDirection.z) >= 0.5f)
        {
            anim.SetBool("isMoving", true);
            transform.rotation = Quaternion.Euler(0f, cameraTransform.rotation.eulerAngles.y, 0f);
            Quaternion newRotation = Quaternion.LookRotation(new Vector3(moveDirection.x, 0f, moveDirection.z));
            playerModel.transform.rotation = Quaternion.Slerp(playerModel.transform.rotation, newRotation, rotateSpeed * Time.deltaTime);
        }
        else
        {
            anim.SetBool("isMoving", false);
        }
    }

    private void Jump()
    {
        ySpeed = jumpForce;
        anim.SetBool("isJumping", true);
        if (audioSource != null)
        {
            audioSource.PlayOneShot(jumpAudio);
        }
        isJumping = true;
    }

    private void AnimatePlayer()
    {
        if(controller.isGrounded)
        {
            anim.SetBool("isGrounded", true);
            anim.SetBool("isJumping", false);
            anim.SetBool("isFalling", false);
        }
        else
        {
            anim.SetBool("isGrounded", false);
            anim.SetBool("isFalling", true);
        }
    }

    private void OnLand()
    {
        if(controller.isGrounded)
        {
            // if ySpeed is lower than -3f when on ground means that player lands
            if (ySpeed < -3f)
            {
                if (audioSource != null)
                    audioSource.PlayOneShot(landingAudio);

                // compute fall damage based on ySpeed
                float fallDamage = -(ySpeed * fallDamageMultiplier * 0.1f);       
                if (fallDamage >= minFallDamage)
                {
                    gameManager.TakeDamage((int)fallDamage);
                    Debug.Log("Damage: " + fallDamage);
                }
            }
            
            // when grounded ySpeed can't go lower than -0.5f
            ySpeed = ySpeed > -0.5f ? ySpeed : -0.5f;       
        }
    }


    private void OnTriggerEnter(Collider other)
    {
        //var itemTaken = other.GetComponent<Item>();
        if (other.CompareTag("Item"))
        {
            if (canPick) 
            {
                canPick = false;
                inventory.AddItem(other.GetComponent<Item>().item, 1);
                inventoryManager.UpdateInventory();
                Destroy(other.gameObject);
                StartCoroutine("cannotPick");
            }
            
        }

    }

    
    public void OpenChest(ItemObject item)
    {
        
        if (canPick)
        {
            canPick = false;
            inventory.AddItem(item, 1);
            inventoryManager.UpdateInventory();
            StartCoroutine("cannotPick");
        }
    }
    

    IEnumerator cannotPick()
    {
        yield return new WaitForSeconds(0.2f);
        canPick = true;

    }


    
    public void OnApplicationQuit()
    {
        inventory.Container.Clear();

        for (int i = 0; i < inventory.defaultContainer.Count; i++)
        {
            inventory.Container.Add(inventory.defaultContainer[i]);
        }

    }
    
    
    


}
