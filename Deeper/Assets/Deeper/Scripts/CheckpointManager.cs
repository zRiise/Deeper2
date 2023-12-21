using System.Collections;
using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    [SerializeField] private new ParticleSystem particleSystem;
    [SerializeField] private Transform respawnPoint;

    private void Start()
    {
        if (GameManager.gameMode != 0)
        {
            gameObject.SetActive(false);
        }

        if (GameManager.lastCheckpoint != Vector3.zero && GameManager.lastCheckpoint == respawnPoint.position)
            particleSystem.Play();
        else
            particleSystem.Stop();
    }

    private void OnTriggerEnter(Collider col)
    {
        if(col.CompareTag("Player"))
        {
            particleSystem.Play();
            StartCoroutine(DelaySetCheckpoint());
        }
    }

    IEnumerator DelaySetCheckpoint()
    {
        yield return new WaitForSeconds(1);
        if (!FindObjectOfType<GameManager>().isDead)
            GameManager.lastCheckpoint = respawnPoint.position;
    }
}
