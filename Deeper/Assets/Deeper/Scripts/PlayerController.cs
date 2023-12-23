using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class PlayerController : MonoBehaviour
{
    [Header("Movement parameters")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private float sprintMultiplier;
    [SerializeField] private float jumpForce;
    [SerializeField] private float airFriction;
    [SerializeField] public float gravityScale;
    [SerializeField] private float rotateSpeed;
    [SerializeField] private float minFallDamage;
    [SerializeField] public float fallDamageMultiplier;
    [SerializeField] private float groundCheckHeight;

    [Header("Components")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private CharacterController controller;
    [SerializeField] private Animator anim;
    [SerializeField] private GameObject playerModel;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private LayerMask wallMask;
    [SerializeField] private LayerMask rocksMask;

    private float horizontalInput;
    private float verticalInput;
    private Vector3 moveDirection;
    [SerializeField] private float ySpeed;
    private float jumpHorizontalSpeed;
    private float sprint;
    private bool isGrounded;
    private bool isSliding;
    private Vector3 slopeSlideVelocity;

    private GameManager gameManager;
    private AudioManager audioManager;
    private UIManager ui;

    void Start()
    {
        // get main components
        audioManager = FindObjectOfType<AudioManager>();
        gameManager = FindObjectOfType<GameManager>();
        ui = FindObjectOfType<UIManager>();
    }

    void Update()
    {
        if (!gameManager.gameIsPaused && !ui.inventoryOpen && !ui.diaryOpen)
            DetectInput();
        else
        {
            horizontalInput = 0;
            verticalInput = 0;
        }

        CheckGround();
    }

    void FixedUpdate()
    {
        MovePlayer();
        OnLand();
        AnimatePlayer();
    }

    private void DetectInput()
    {
        // get the input
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        // if player is on the ground and press Space
        if(Input.GetButtonDown("Jump") && isGrounded && !isSliding)
        {
            Jump();
        }

        // sprint command
        if(Input.GetButton("Sprint"))
        {
            sprint = sprintMultiplier;
            anim.SetBool("isRunning", true);
        }
        else
        {
            sprint = 1f;
            anim.SetBool("isRunning", false);
        }
    }

    private void MovePlayer()
    {
        // compute grounded movement
        moveDirection = sprint * moveSpeed * (transform.forward * verticalInput + transform.right * horizontalInput).normalized;

        // if player is in mid-air speed decreases
        if(!isGrounded)
        {
            moveDirection *= jumpHorizontalSpeed;
            jumpHorizontalSpeed = jumpHorizontalSpeed > airFriction ? jumpHorizontalSpeed - 0.01f : airFriction;
        }
        else
        {
            // reset multiplier
            jumpHorizontalSpeed = 1;
        }

        // add vertical movement
        moveDirection += new Vector3(0, ySpeed, 0);
        
        // add gravity (decrease ySpeed)
        ySpeed += Physics.gravity.y * gravityScale * Time.deltaTime;

        // set a slope slide velocity if the character is on a sloped surface
        SetSlopeSlideVelocity();

        // if character is sliding on a sloped surface it can't move
        if (isSliding)
        {
            // move the character based on the slope slide angle
            Vector3 velocity = slopeSlideVelocity;
            velocity.y = ySpeed;
            controller.Move(Time.deltaTime * velocity);
        }
        else
        { 
            // move character controller
            controller.Move(Time.deltaTime * moveDirection);
            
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

    }

    public void Jump()
    {
        if (GameManager.activeGravityPotion)
        {
            FindObjectOfType<UIManager>().TimerOn = true;
            FindObjectOfType<UIManager>().TimeLeft = 3f;
            GameManager.activeGravityPotion = false;
            gameManager.RestoreGravity();
        }
        ySpeed = jumpForce;
        anim.SetBool("isJumping", true);
        int rand = Random.Range(0, 6);
        switch (rand)
        {
            case 0:
                audioManager.Play("huh1");
                break;
            case 1:
                audioManager.Play("huh2");
                break;
            case 2:
                audioManager.Play("huh3");
                break;
            case 3:
                audioManager.Play("huh4");
                break;
            case 4:
                audioManager.Play("huh5");
                break;
            case 5:
                audioManager.Play("huh6");
                break;
            case 6:
                break;
        }
    }

    private void AnimatePlayer()
    {
        if(controller.isGrounded)
        {
            anim.SetBool("isGrounded", true);
            anim.SetBool("isJumping", false);
            anim.SetBool("isFalling", false);
            anim.SetFloat("FallingSpeed", 0);
        }
        else
        {
            anim.SetBool("isGrounded", false);
            anim.SetFloat("FallingSpeed", -ySpeed);
            anim.SetBool("isFalling", true);
        }

        // set variable for animation
        anim.SetFloat("Speed", Mathf.Clamp01(Mathf.Abs(verticalInput) + Mathf.Abs(horizontalInput)));
    }

    private void OnLand()
    {
        if(controller.isGrounded && !isSliding)
        {
            // if ySpeed is lower than -3f when on ground means that player lands
            if (ySpeed < -3f)
            {
                audioManager.Play("Land");

                // compute fall damage based on ySpeed
                float fallDamage = MathF.Pow(-ySpeed, 2.5f) * fallDamageMultiplier * 0.003f;
                if (fallDamage >= minFallDamage)
                {
                    Debug.Log((fallDamage));
                    fallDamage = fallDamage > 45 ? 100 : fallDamage;
                    gameManager.TakeDamage((int)fallDamage);
                }
                if (GameManager.activeFallPotion && ySpeed<-10f)
                {
                    gameManager.RestoreDamage();
                }
                /*
                if (GameManager.activeGravityPotion)
                {
                    gameManager.RestoreGravity();
                }
                */
            }
            
            // when grounded ySpeed can't go lower than -0.5f
            if (!isSliding)
                ySpeed = ySpeed > -0.5f ? ySpeed : -0.5f;

        }
    }

    private void CheckGround()
    {
        Vector3 height = transform.position + new Vector3(0, groundCheckHeight);
        isGrounded = Physics.CheckCapsule(transform.position, height, controller.radius, groundMask);
    }

    // function to avoid climbing on sloped walls
    private void SetSlopeSlideVelocity()
    {
        // if a collision is detected with an abyss wall
        if (Physics.Raycast(groundCheck.GetChild(0).position + Vector3.up, Vector3.down, out RaycastHit hitInfo, 1.5f, wallMask) ||
            Physics.Raycast(groundCheck.GetChild(1).position + Vector3.up, Vector3.down, out hitInfo, 1.5f, wallMask) ||
            Physics.Raycast(groundCheck.GetChild(2).position + Vector3.up, Vector3.down, out hitInfo, 1.5f, wallMask) ||
            Physics.Raycast(groundCheck.GetChild(3).position + Vector3.up, Vector3.down, out hitInfo, 1.5f, wallMask) ||
            Physics.Raycast(groundCheck.GetChild(4).position + Vector3.up, Vector3.down, out hitInfo, 1.5f, wallMask) ||
            Physics.Raycast(groundCheck.GetChild(5).position + Vector3.up, Vector3.down, out hitInfo, 1.5f, wallMask) ||
            Physics.Raycast(groundCheck.GetChild(6).position + Vector3.up, Vector3.down, out hitInfo, 1.5f, wallMask) ||
            Physics.Raycast(groundCheck.GetChild(7).position + Vector3.up, Vector3.down, out hitInfo, 1.5f, wallMask))
        {
            // take the angle of the collided object
            float angle = Vector3.Angle(hitInfo.normal, Vector3.up);
            float minAngle = 5;
            if (angle >= minAngle)
            {
                // compute the slope slide velocity based on the angle of the sloped surface
                slopeSlideVelocity = Vector3.ProjectOnPlane(new Vector3(0, ySpeed, 0), hitInfo.normal);
                
                // avoid to get stuck in rocks
                if(controller.velocity.y != 0)
                    isSliding = true;
                else
                    isSliding = false;
                return;
            }
        }

        // if a collision is detected with a rock
        if (Physics.Raycast(groundCheck.GetChild(0).position + Vector3.up, Vector3.down, out RaycastHit hitInfo2, 1.5f, rocksMask) ||
            Physics.Raycast(groundCheck.GetChild(1).position + Vector3.up, Vector3.down, out hitInfo2, 1.5f, rocksMask) ||
            Physics.Raycast(groundCheck.GetChild(2).position + Vector3.up, Vector3.down, out hitInfo2, 1.5f, rocksMask) ||
            Physics.Raycast(groundCheck.GetChild(3).position + Vector3.up, Vector3.down, out hitInfo2, 1.5f, rocksMask) ||
            Physics.Raycast(groundCheck.GetChild(4).position + Vector3.up, Vector3.down, out hitInfo2, 1.5f, rocksMask) ||
            Physics.Raycast(groundCheck.GetChild(5).position + Vector3.up, Vector3.down, out hitInfo2, 1.5f, rocksMask) ||
            Physics.Raycast(groundCheck.GetChild(6).position + Vector3.up, Vector3.down, out hitInfo2, 1.5f, rocksMask) ||
            Physics.Raycast(groundCheck.GetChild(7).position + Vector3.up, Vector3.down, out hitInfo2, 1.5f, rocksMask))
        {
            // take the angle of the collided object
            float angle = Vector3.Angle(hitInfo2.normal, Vector3.up);
            float minAngle = 75;
            if (angle >= minAngle)
            {
                // compute the slope slide velocity based on the angle of the sloped surface
                slopeSlideVelocity = Vector3.ProjectOnPlane(new Vector3(0, ySpeed, 0), hitInfo2.normal);
                
                // avoid to get stuck in rocks
                if(controller.velocity.y != 0)
                    isSliding = true;
                else
                    isSliding = false;
                return;
            }
        }

        // if there isn't a sloped surface the slopeSlideVelocity is zero
        slopeSlideVelocity = Vector3.zero;
        isSliding = false;
    }

    private void OnTriggerEnter(Collider col)
    {
        if (col.CompareTag("Lava"))
        {
            gameManager.TakeDamage(101);
        }

        if (col.CompareTag("LavaRock"))
        {
            gameManager.TakeDamage(5);
        }
    }

    private void OnParticleCollision(GameObject other)
    {
        if (other.CompareTag("LavaRock"))
        {
            gameManager.TakeDamage(5);
        }
    }
    
}
