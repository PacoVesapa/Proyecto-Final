using UnityEngine;

public class Inicio : MonoBehaviour
{
    public GameObject BarreraSpawn;
    public GeneradorDeOleadas waveManager;
    void Start()
    {
        waveManager = FindFirstObjectByType<GeneradorDeOleadas>();
        BarreraSpawn.SetActive(false);
        waveManager.enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            BarreraSpawn.SetActive(true);
            waveManager.enabled = true;
            gameObject.SetActive(false);
        }
    }
}
