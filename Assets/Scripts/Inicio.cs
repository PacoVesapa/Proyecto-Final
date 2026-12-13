using UnityEngine;

public class Inicio : MonoBehaviour
{
    public GameObject BarreraSpawn;
    public GeneradorDeOleadas waveManager;
    void Start()
    {
        waveManager = FindFirstObjectByType<GeneradorDeOleadas>();
        BarreraSpawn.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            BarreraSpawn.SetActive(true);
        }
        waveManager.enabled = true;
    }
}
