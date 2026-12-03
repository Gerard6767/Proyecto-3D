using UnityEngine;

public class ObjetoDestruible : MonoBehaviour
{
    public int puntos = 10;

    private GestorDianas gestorDianas;

    public void ConfigurarSpawner(GestorDianas gestor)
    {
        gestorDianas = gestor;
    }


    public void Romper()
    {
        if (GestorRondasMultijugador.instancia != null)
        {
            GestorRondasMultijugador.instancia.SumarPuntos(puntos);
        }

        if (gestorDianas != null)
        {
            gestorDianas.DianaDestruida();
        }

        Destroy(gameObject);

        gameObject.SetActive(false);
    }
}
