
using UnityEngine;

public class ObjetoDestruible : MonoBehaviour
{
    public int puntos = 10;

    public void Romper()
    {
        if (GestorRondasMultijugador.instancia != null)
        {
            GestorRondasMultijugador.instancia.SumarPuntos(puntos);
        }

        gameObject.SetActive(false);
    }
}
