using System.Collections;
using Cinemachine;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private int health;
    [SerializeField] private int maxHealth;
    private UIManager ui;
    private GameMenu gameMenu;
    private Ragdoll ragdoll;
    private AudioManager audioManager;
    private PlayerController controller;
    private InventoryManager inventory;
    private float owlTime;

    private bool checkpointSet = false;
    private bool isRespawning = false;
    private Vector3 checkpoint;
    [SerializeField] private GameObject checkpointPrefab;
    private GameObject checkpointObject;
    
    public bool gameIsPaused = false;
    public static int gameMode = 1;
    public static Vector3 lastCheckpoint = Vector3.zero;
    public bool isDead;
    public static bool activeFallPotion = false;
    private float fallDamage;
    public static bool activeGravityPotion = false;
    private float gravityScale;
   
    void Start()
    {
        Time.timeScale = 1f;

        // hide cursor
        Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;

        // get components
        ui = FindObjectOfType<UIManager>();
        gameMenu = FindObjectOfType<GameMenu>();
        ragdoll = FindObjectOfType<Ragdoll>();
        audioManager = FindObjectOfType<AudioManager>();
        controller = FindObjectOfType<PlayerController>();
        inventory = FindObjectOfType<InventoryManager>();

        // play music from audio manager
        audioManager.Play("GameMusic");
        InvokeRepeating("UpdateInterval", 0f,100f);

        // initialization
        InitVariables();      

        if (lastCheckpoint != Vector3.zero)
        {
            FindObjectOfType<CameraManager>().transform.SetParent(controller.transform);
            FindObjectOfType<CinemachineVirtualCamera>().transform.SetParent(controller.transform);
            controller.transform.position = lastCheckpoint;
            FindObjectOfType<CameraManager>().transform.SetParent(null);
            FindObjectOfType<CinemachineVirtualCamera>().transform.SetParent(null);
        }
    }

    void Update()
    {
        gameIsPaused = gameMenu.GameIsPaused;
        DetectInput();
    }

    private void DetectInput()
    {
        /* GODMODE

        if(Input.GetKeyDown(KeyCode.H))
            Heal(20);
        if(Input.GetKeyDown(KeyCode.R))
            gameMenu.PlayAgain();
            
        */
    }

    public void TakeDamage(int damage)
    {
        int healthAfterDamage = health - damage;
        health = healthAfterDamage > 0 ? healthAfterDamage : 0;
        ui.SetHealth(health);

        if (health == 0){
            if (!isRespawning)
            {
                Die();
            }
        }
    }

    public void Heal(int heal)
    {
        int healthAfterHeal = health + heal;
        health = healthAfterHeal < maxHealth ? healthAfterHeal : maxHealth;
        ui.SetHealth(health);
    }

    private void Die()
    {
        Debug.Log("Sorry, I'm dead");
        isDead = true;
        ragdoll.EnableRagdoll();

        if (!checkpointSet)
            gameMenu.DeathMenu();
        else
        {
            isRespawning = true;
            StartCoroutine(Respawn());
        }  
    }

    private void InitVariables()
    {
        health = maxHealth;
        isDead = false;
        ui.SetMaxHealth(maxHealth);
    }

    public void ReduceFallDamage(Item item)
    {
        ui.ActiveItemBanner(item.GetSprite());
        inventory.canUse = false;
        fallDamage = controller.fallDamageMultiplier;
        controller.fallDamageMultiplier = fallDamage / 4 * 3;
    }

    public void ReduceGravityScale(Item item)
    {
        ui.ActiveItemBanner(item.GetSprite());
        inventory.canUse = false;
        gravityScale = controller.gravityScale;
        controller.gravityScale = 2f;

    }

    public void SetCheckpoint()
    {
        if (checkpointSet)
            Destroy(checkpointObject);
        
        checkpoint = controller.transform.position;
        checkpointSet = true;
        checkpointObject = Instantiate(checkpointPrefab, checkpoint, controller.transform.rotation);
    }

    public void RestoreDamage()
    {
        activeFallPotion = false;
        controller.fallDamageMultiplier = fallDamage;
        inventory.canUse = true;
        ui.DisactiveItemBanner();
    }

    public void RestoreGravity()
    {
        StartCoroutine(ResetGravity());
    }

    private IEnumerator ResetGravity()
    {
        yield return new WaitForSeconds(3f);
        controller.gravityScale = gravityScale;
        activeGravityPotion = false;
        controller.gravityScale = gravityScale;
        inventory.canUse = true;
        ui.DisactiveItemBanner();
    }

    private IEnumerator Respawn()
    {
        yield return new WaitForSeconds(2f);

        // respawn all falling platforms
        foreach(FallingPlatform fallingPlatform in FindObjectsOfType<FallingPlatform>())
        {
            fallingPlatform.Respawn();
        }

        checkpoint = checkpointObject.transform.position;
        Destroy(checkpointObject);
        ragdoll.DisableRagdoll();
        controller.transform.SetPositionAndRotation(checkpoint, Quaternion.Euler(0,0,0));
        yield return new WaitForSeconds(0.1f);
        health = maxHealth / 2;
        ui.SetHealth(health);
        checkpointSet = false;
        isRespawning = false;
        isDead = false;
    }

    private IEnumerator Owl()
    {
        owlTime = Random.Range(0f, 60f);
        yield return new WaitForSeconds(owlTime);
        audioManager.Play("GameMusicOwl");
    }
    
    void UpdateInterval()
    {
        StartCoroutine(Owl());
    }
    
}
