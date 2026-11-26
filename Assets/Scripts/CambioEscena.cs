
using UnityEngine;
using UnityEngine.SceneManagement;

public class CambioEscena : MonoBehaviour
{
    public void GaleriaTiroEscena()
    {
        SceneManager.LoadScene("GaleriaTiro");
    }

     public void MultijugadorEscena()
    {
        SceneManager.LoadScene("Multijugador");
    }
}
