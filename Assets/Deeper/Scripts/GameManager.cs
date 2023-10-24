using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private int coins;
    private int health;
    [SerializeField] private int maxHealth;
    public bool isDead;
    private UIManager ui;
    
    
    void Start()
    {
        Time.timeScale = 1f;
        // hide cursor
        Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;

        // get components
        ui = FindObjectOfType<UIManager>();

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
    }

    public void AddCoin() 
    {
        coins++;
        ui.UpdateCoinText(coins);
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
        isDead = true;
    }

    private void InitVariables()
    {
        coins = 0;
        
        maxHealth = 10;
        health = maxHealth;
        ui.SetMaxHealth(maxHealth);

        isDead = false;
    }
}
