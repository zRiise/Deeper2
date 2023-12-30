using System.Collections;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Endgame : MonoBehaviour
{
    private UIManager uiManager;
    private PlayableDirector director;
    private PlayerController playerController;

    [SerializeField] private Transform spawn;
    [SerializeField] private GameObject lifebar;
    [SerializeField] private GameObject inventory;

    // Start is called before the first frame update
    void Start()
    {
        uiManager = FindObjectOfType<UIManager>();
        director = FindObjectOfType<PlayableDirector>();
        playerController = FindObjectOfType<PlayerController>();
    }

    void OnTriggerEnter(Collider collider)
    {
        if(collider.CompareTag("Player"))
        {
            StartCoroutine(DelayCutscene());
        }
    }

    IEnumerator DelayCutscene()
    {
        yield return new WaitForSeconds(0.5f);
        if (!FindObjectOfType<GameManager>().isDead)
        {
            playerController.enabled = false;
            uiManager.enabled = false;
            for(int i = 0; i < lifebar.transform.childCount; i++)
            {
                lifebar.transform.GetChild(i).GetComponent<Image>().enabled = false;
            }
            inventory.SetActive(false);
            playerController.transform.SetPositionAndRotation(spawn.position, spawn.rotation);
            director.Play();
            StartCoroutine(TheEnd());
        }
    }

    IEnumerator TheEnd()
    {
        yield return new WaitForSeconds(107);
        SceneManager.LoadScene(0);
    }

}
