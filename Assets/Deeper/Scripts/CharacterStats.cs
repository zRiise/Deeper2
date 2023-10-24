using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class CharacterStats : MonoBehaviour
{
    [SerializeField] protected int health;
    [SerializeField] protected int maxHealth;
    [SerializeField] protected bool isDead;
    [SerializeField] protected bool tookDamage;
    public HealthBar healthBarFixed;

    private void Start()
    {
        initVariables();

    }

    public virtual void CheckHealth()
    {
        if (health <= 0)
        {
            health = 0;
            Die();

        }
        if (health >= maxHealth)
        {
            health = maxHealth;
        }
    }


    public virtual void Die()
    {
        isDead = true;
    }

    public void SetHealthTo(int healthToSetTo)
    {
        health = healthToSetTo;
        healthBarFixed.SetHealth(healthToSetTo);
        CheckHealth();
    }

    public void TakeDamage(int damage)
    {

        int healthAfterDamage = health - damage;
        SetHealthTo(healthAfterDamage);
        healthBarFixed.SetHealth(healthAfterDamage);
        tookDamage = true;
    }

    public void Heal(int heal)
    {
        int healthAfterHeal = health + heal;
        SetHealthTo(healthAfterHeal);
    }

    public virtual void initVariables()
    {
        maxHealth = 100;
        SetHealthTo(maxHealth);
        isDead = false;
        healthBarFixed.SetMaxHealth(maxHealth);
        tookDamage = false;

    }

}