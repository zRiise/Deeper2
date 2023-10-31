using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class PlayerStats : CharacterStats
{
    //public GameObject healEffect;
    private bool exit1 = false;
    private float timeOfLastAttack;
    private int HealthFromLastAttack;
    private bool autoHeal = false;
    private Ragdoll ragdoll;


    //public SoundEffect healSound;

    public PlayerController playerController;

    //public Material material1;

    private void Start()
    {
        //healEffect.SetActive(false);
        initVariables();

    }

    public override void initVariables()
    {
        maxHealth = 100;
        SetHealthTo(maxHealth);
        isDead = false;
        ragdoll = GetComponent<Ragdoll>();

    }

    public override void Die()
    {
        
        ragdoll.EnableRagdoll();
        transform.GetComponent<CapsuleCollider>().isTrigger = false;
        transform.GetComponent<CapsuleCollider>().enabled = false;
        //avatar.GetComponent<CapsuleCollider>().enabled = false;
        transform.GetComponent<PlayerControllerNew>().enabled = false;


    }

    public override void CheckHealth()
    {
        base.CheckHealth();
    }

    private void Update()
    {
        if (tookDamage == true)
        {
            tookDamage = false;
            HealthFromLastAttack = health;
            timeOfLastAttack = Time.time;
            autoHeal = false;
            //playerController.RimFull();
            StartCoroutine("delayAutoHeal");

        }

        if (autoHeal == true && exit1 == false)
        {

            Heal(5);
            exit1 = true;
            //healEffect.SetActive(true);
            //healSound.PlayAudio();
            StartCoroutine("Healing");

        }

        if (health == 100)
        {
            autoHeal = false;
        }
    }



    IEnumerator StopRimPower()
    {
        yield return new WaitForSeconds(1f);
        //playerController.RimFull();
    }

    IEnumerator Healing()
    {
        yield return new WaitForSeconds(1.5f);
        exit1 = false;
        //healEffect.SetActive(false);


    }

    IEnumerator delayAutoHeal()
    {
        yield return new WaitForSeconds(5f);
        if ((timeOfLastAttack + 3f) <= Time.time)
        {
            autoHeal = true;

        }
    }

}