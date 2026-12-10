
using UnityEngine;

public class ObjetoDestruible : MonoBehaviour
{
    public int puntos = 10;

    private GestorDianas gestorDianas;
    private GestorRondasMultijugador gestorMultijugador;

    private bool destruido = false;

    public void ConfigurarSpawner(GestorDianas gestor)
    {
        gestorDianas = gestor;
    }

    public void ConfigurarMultijugador(GestorRondasMultijugador gestor)
    {
        gestorMultijugador = gestor;
    }

    public void Romper()
    {
        if (destruido)
            return;

        destruido = true;

        if (gestorMultijugador != null)
        {
            gestorMultijugador.SumarPuntos(puntos);
            gestorMultijugador.DianaDestruida(gameObject);
        }
        else if (gestorDianas != null)
        {
            gestorDianas.DianaDestruida();
        }
        else if (GestorRondasMultijugador.instancia != null)
        {
            GestorRondasMultijugador.instancia.SumarPuntos(puntos);
        }

        Destroy(gameObject);
    }
}
