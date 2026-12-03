using UnityEngine;

public class GestorDianas : MonoBehaviour
{
    public GameObject prefabDiana;
    public Transform[] puntosSpawn;
    public int cantidadInicial = 3;

    private int dianasVivas = 0;
    private int ultimoPunto = -1;

    void Start()
    {
        CrearTanda();
    }

    void CrearTanda()
    {
        if (puntosSpawn.Length < cantidadInicial)
        {
            Debug.LogWarning("Necesitas más puntos Spawn que dianas iniciales.");
            return;
        }

        dianasVivas = 0;

        bool[] usados = new bool[puntosSpawn.Length];

        for (int i = 0; i < cantidadInicial; i++)
        {
            int indice;

            do
            {
                indice = Random.Range(0, puntosSpawn.Length);
            }
            while (usados[indice] || 
                   (indice == ultimoPunto && puntosSpawn.Length > cantidadInicial));

            usados[indice] = true;
            ultimoPunto = indice;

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
        }
    }

    public void DianaDestruida()
    {
        dianasVivas--;

        if (dianasVivas <= 0)
        {
            CrearTanda();
        }
    }
}