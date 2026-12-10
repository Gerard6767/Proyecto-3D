
using UnityEngine;

public class SonidosMenu : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip sonidoBoton;

    public void ReproducirClick()
    {
        audioSource.PlayOneShot(sonidoBoton);
    }
}
