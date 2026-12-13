using UnityEngine;
using UnityEngine.InputSystem;

public class Especial : MonoBehaviour
{
    public GameObject LanzallamasTrigger;
    public ParticleSystem Fuego;
    public AudioSource audioSource;
    void Update()
    {
        bool estaPresionado = Mouse.current.leftButton.isPressed;
        LanzallamasTrigger.SetActive(estaPresionado);
        if (estaPresionado)
        {

            if (!Fuego.isPlaying)
            {
                Fuego.Play();
                audioSource.Play();
            }
        }
        else if (Fuego.isPlaying)
        {
            Fuego.Stop();
            audioSource.Stop();
        }
    }
}
