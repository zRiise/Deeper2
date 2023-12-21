using System.Collections;
using UnityEngine;

public class ChestBehaviour : MonoBehaviour
{
    [SerializeField] private Animator chestAnimation;
    [SerializeField] private ParticleSystem particles;
    [SerializeField] private Item item;
    [SerializeField] private int difficulty;
    
    private bool isTrigger, isOpened;

    private InventoryManager inventory;
    private UIManager ui;
    private GameManager gameManager;

    // Start is called before the first frame update
    void Start()
    {
        isTrigger = false;
        isOpened = false;
        particles.Stop();
        
        ui = FindAnyObjectByType<UIManager>();
        inventory = FindAnyObjectByType<InventoryManager>();
        gameManager = FindObjectOfType<GameManager>();

        // checkpoint chests allowed only in normal mode (=1)
        if(GameManager.gameMode != 1 && item.GetItemType() == ItemType.Checkpoint)
        {
            gameObject.SetActive(false);
        }

        // chests from lower difficulties aren't allowed
        if(difficulty < GameManager.gameMode)
        {
            gameObject.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Interact") && isTrigger && !gameManager.gameIsPaused)
        {
            chestAnimation.SetBool("OpeningCondition", true);
            ui.HideInteractPopUp();
            isOpened = true;
            isTrigger = false;
            StartCoroutine(OpenDelay());
        }

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isOpened)
        {
            ui.ShowInteractPopUp();
            isTrigger = true;
            chestAnimation.SetBool("IdleCondition", true);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && !isOpened)
        {
            ui.HideInteractPopUp();
            chestAnimation.SetBool("IdleCondition", false);
            isTrigger = false;
        }
    }

    private IEnumerator OpenDelay()
    {
        yield return new WaitForSeconds(1.2f);
        inventory.AddItem(item, 1);
        particles.Play();
        ui.ShowChestAlert(item);
    }
}
