
using System.Collections;
using UnityEngine;

public class GestorDianas : MonoBehaviour
{
    [Header("Dianas")]
    public GameObject prefabDiana;
    public Transform[] puntosSpawn;

    [Header("Interfaz")]
    public CanvasGroup pantallaNegra;
    public float tiempoTransicion = 1f;

    private int dianasVivas = 0;
    private int cantidadDianas = 1;
    private bool cambiandoRonda = false;

    void Start()
    {
        if (pantallaNegra != null)
        {
            pantallaNegra.alpha = 0f;
            pantallaNegra.interactable = false;
            pantallaNegra.blocksRaycasts = false;
        }

        CrearTanda();
    }

    void CrearTanda()
    {
        if (puntosSpawn.Length < cantidadDianas)
        {
            Debug.LogWarning("No hay suficientes puntos Spawn.");
            return;
        }

        dianasVivas = 0;

        bool[] usados = new bool[puntosSpawn.Length];

        for (int i = 0; i < cantidadDianas; i++)
        {
            int indice;

            do
            {
                indice = Random.Range(0, puntosSpawn.Length);
            }
            while (usados[indice]);

            usados[indice] = true;

            GameObject nuevaDiana = Instantiate(
                prefabDiana,
                puntosSpawn[indice].position,
                prefabDiana.transform.rotation
            );

            ObjetoDestruible objeto =
                nuevaDiana.GetComponent<ObjetoDestruible>();

            if (objeto != null)
            {
                objeto.ConfigurarSpawner(this);
                dianasVivas++;
            }
            else
            {
                Debug.LogWarning("La diana no tiene ObjetoDestruible.");
            }
        }

        if (dianasVivas == 0)
        {
            Debug.LogWarning("No se han creado dianas correctamente.");
        }
    }

    public void DianaDestruida()
    {
        if (cambiandoRonda)
        {
            return;
        }

        dianasVivas--;

        if (dianasVivas <= 0)
        {
            StartCoroutine(SiguienteRonda());
        }
    }

    IEnumerator SiguienteRonda()
    {
        cambiandoRonda = true;

        // Mostrar pantalla negra
        if (pantallaNegra != null)
        {
            pantallaNegra.alpha = 1f;
        }

        // Esperar un segundo
        yield return new WaitForSecondsRealtime(tiempoTransicion);

        // Aumentar el número de dianas
        cantidadDianas++;

        // Crear la siguiente tanda
        CrearTanda();

        // Ocultar pantalla negra
        if (pantallaNegra != null)
        {
            pantallaNegra.alpha = 0f;
        }

        cambiandoRonda = false;
    }
}
