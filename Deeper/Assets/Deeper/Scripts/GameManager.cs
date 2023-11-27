using System.Collections;
using System.Collections.Generic;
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
    private Vector3 checkpoint;
    [SerializeField] private GameObject checkpointPrefab;
    private GameObject checkpointObject;
   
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
        audioManager.Play("GameMusicOwl");
        
        InvokeRepeating("UpdateInterval", 40f,240f);

        // initialization
        InitVariables();
    }

    void Update()
    {
        DetectInput();
    }

    private void DetectInput()
    {
        // test
        if(Input.GetKeyDown(KeyCode.H))
            Heal(20);
        //test
        if(Input.GetKeyDown(KeyCode.R))
            gameMenu.PlayAgain();
    }

    public void TakeDamage(int damage)
    {
        int healthAfterDamage = health - damage;
        health = healthAfterDamage > 0 ? healthAfterDamage : 0;
        ui.SetHealth(health);

        if (health == 0){
            Die();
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
        ragdoll.EnableRagdoll();

        if (!checkpointSet)
            gameMenu.DeathMenu();
        else
            StartCoroutine(Respawn());
    }

    private void InitVariables()
    {
        health = maxHealth;
        ui.SetMaxHealth(maxHealth);
    }

    public void CancelFallDamage()
    {
        inventory.canUse = false;
        float fallDamage = controller.fallDamageMultiplier;
        controller.fallDamageMultiplier = 0;
        StartCoroutine(RestoreDamage(fallDamage));
    }

    public void ReduceGravityScale()
    {
        inventory.canUse = false;
        float gravity = controller.gravityScale;
        controller.gravityScale = 2f;
        StartCoroutine(RestoreGravity(gravity));
    }

    public void SetCheckpoint()
    {
        if (checkpointSet)
            Destroy(checkpointObject);
        
        checkpoint = controller.transform.position;
        checkpointSet = true;
        checkpointObject = Instantiate(checkpointPrefab, checkpoint, controller.transform.rotation);
    }

    private IEnumerator RestoreDamage(float fallDamage)
    {
        yield return new WaitForSeconds(3f);
        controller.fallDamageMultiplier = fallDamage;
        inventory.canUse = true;
    }

    private IEnumerator RestoreGravity(float gravity)
    {
        yield return new WaitForSeconds(4f);
        controller.gravityScale = gravity;
        inventory.canUse = true;
    }

    private IEnumerator Respawn()
    {
        yield return new WaitForSeconds(2f);
        Destroy(checkpointObject);
        ragdoll.DisableRagdoll();
        controller.transform.SetPositionAndRotation(checkpoint, Quaternion.Euler(0,0,0));
        health = maxHealth;
        ui.SetHealth(health);
        checkpointSet = false;
    }

    private IEnumerator Owl()
    {
        owlTime = Random.Range(20f, 200f);
        owlTime = Random.Range(owlTime + audioManager.GetComponent<AudioSource>().clip.length, 239f) - audioManager.GetComponent<AudioSource>().clip.length;
        //Debug.Log(owlTime);
        yield return new WaitForSeconds(owlTime);
        audioManager.Play("GameMusicOwl");
    }
    
    void UpdateInterval()
    {
        StartCoroutine(Owl());
    }
    
}
