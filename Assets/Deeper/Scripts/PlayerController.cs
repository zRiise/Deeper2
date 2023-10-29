using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float timer = 0;
    [SerializeField] private float stepDelay = 0.2f;
    [SerializeField] private static PlayerController instance;
    [SerializeField] private static Rigidbody rigidbody;
    [SerializeField] private Rigidbody rigidbodyCollider;
    [SerializeField]
    private Transform cameraTransform;
    [SerializeField]
    private CharacterController controller;
    [SerializeField]
    private Animator anim;
    [SerializeField]
    private Transform pivot;
    [SerializeField]
    private GameObject playerModel;
    [SerializeField]
    private float moveSpeed;
    [SerializeField]
    private float jumpForce;
    [SerializeField]
    private Vector3 moveDirection;
    [SerializeField]
    private float gravityScale;
    [SerializeField]
    private float rotateSpeed;
    [SerializeField]
    private float originalStepOffSet;
    [SerializeField]
    private float ySpeed;
    [SerializeField]
    private bool isJumping;
    [SerializeField]
    private bool isGrounded;
    [SerializeField]
    private float jumpHorizontalSpeed;
    [SerializeField] private AudioClip steps;
    [SerializeField] private AudioClip landing;
    [SerializeField] private AudioClip jump;
    [SerializeField] private AudioSource audioSource;

    [SerializeField] private PlayerStats playerStats;

    [SerializeField] private float heightDamage;
    [SerializeField] private bool canTakeDamage;
    [SerializeField] private CharacterStats characterStats;
    [SerializeField] private bool movingOnPlatforms = false;





    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Start is called before the first frame update
    void Start()
    {
        rigidbody = GetComponent<Rigidbody>();
        //controller = GetComponent<CharacterController>();
        originalStepOffSet = controller.stepOffset;
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        float yStore = moveDirection.y;
        moveDirection = (transform.forward * Input.GetAxisRaw("Vertical")) + (transform.right * Input.GetAxisRaw("Horizontal"));
        moveDirection.Normalize();
        moveDirection = moveDirection * moveSpeed;
        moveDirection.y = yStore;


        ySpeed = ySpeed + (Physics.gravity.y * gravityScale * Time.deltaTime);


        if (controller.isGrounded)
        {
            if (canTakeDamage)
            {
                heightDamage = heightDamage - controller.transform.position.y;
                if (heightDamage > 10)
                {
                    Debug.Log("damage: " + heightDamage);
                    characterStats.TakeDamage((int)heightDamage);
                    
                }
                if (heightDamage > 0.22f || heightDamage < 0f)
                {
                    if (audioSource != null)
                    {
                        audioSource.PlayOneShot(landing);
                    }
                }

                canTakeDamage = false;
                

            }


            controller.stepOffset = originalStepOffSet;
            ySpeed = -0.5f;
            anim.SetBool("isGrounded", true);
            isGrounded = true;
            anim.SetBool("isJumping", false);
            isJumping = false;
            anim.SetBool("isFalling", false);
            /*if (audioSource != null)
            {
                audioSource.PlayOneShot(landing);
            }*/
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.J))
            {
                ySpeed = jumpForce;
                anim.SetBool("isJumping", true);
                if (audioSource != null)
                {
                    audioSource.PlayOneShot(jump);
                }
                isJumping = true;
            }
        }
        else
        {
            if (!canTakeDamage)
            {
                heightDamage = controller.transform.position.y;
                canTakeDamage = true;
            }
            

            controller.stepOffset = 0;
            anim.SetBool("isGrounded", false);
            isGrounded = false;
            if ((isJumping && ySpeed < 0) || ySpeed > -1f)
            {
                anim.SetBool("isFalling", true);
            }
        }

        if (isGrounded == false)
        {
            Vector3 velocity2 = moveDirection * jumpHorizontalSpeed;
            velocity2.y = ySpeed;
            controller.Move(velocity2 * Time.deltaTime);
        }
        else
        {
            Vector3 velocity = moveDirection;
            velocity.y = ySpeed;
            controller.Move(velocity * Time.deltaTime);
        }


        if (Input.GetAxisRaw("Horizontal") != 0 || Input.GetAxisRaw("Vertical") != 0)
        {
            anim.SetBool("isMoving", true);
            transform.rotation = Quaternion.Euler(0f, cameraTransform.rotation.eulerAngles.y, 0f);
            Quaternion newRotation = Quaternion.LookRotation(new Vector3(moveDirection.x, 0f, moveDirection.z));
            playerModel.transform.rotation = Quaternion.Slerp(playerModel.transform.rotation, newRotation, rotateSpeed * Time.deltaTime);
            if (isGrounded)
            {
                if (timer > stepDelay && audioSource != null)
                {
                    audioSource.PlayOneShot(steps);
                    timer = 0;
                }
            }
        }
        else
        {
            anim.SetBool("isMoving", false);
        }


        anim.SetFloat("Speed", Mathf.Clamp01(Mathf.Abs(Input.GetAxisRaw("Vertical")) + Mathf.Abs(Input.GetAxisRaw("Horizontal"))));
        
        /*if (controller.isGrounded)
        {
            rigidbodyCollider = col.GetComponent<Rigidbody>();
            Debug.Log("diomerda");
            controller.Move(moveDirection += 5f * Time.deltaTime * Vector3.left);
        }*/



    }
    /*private void OnCollisionEnter(Collision other)
    {
        if (audioSource != null)
        {
            audioSource.PlayOneShot(landing);
        }
    }*/
    
    public static Rigidbody GetPlayerController()
    {
        return rigidbody;
    }

    /*private void OnTriggerEnter(Collider col)
    {
        rigidbodyCollider = col.GetComponent<Rigidbody>();
        movingOnPlatforms = true;
        //col.transform.SetParent(transform);
    }*/

    /*private void OnCollisionEnter(Collision col)
    {
        rigidbodyCollider = col.collider.GetComponent<Rigidbody>();
        movingOnPlatforms = true;
        //col.collider.transform.SetParent(transform);
    }*/
    
    /*private void OnCollisionExit(Collision col)
    {
        col.collider.transform.SetParent(transform);
        movingOnPlatforms = false;
    }*/
}