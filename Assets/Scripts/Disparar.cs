
using UnityEngine;

public class Disparar : MonoBehaviour
{
    public Transform camara;
    public Transform puntoDisparo;
    public GameObject prefabBala;

    public float distancia = 100f;

    [Header("Tiempo entre disparos")]
    public float cooldownDisparo = 1f;

    private float siguienteDisparo = 0f;

    void Update()
    {
        if (GestorRondasMultijugador.instancia != null &&
            !GestorRondasMultijugador.instancia.RondaActiva)
        {
            return;
        }

        if (Input.GetMouseButtonDown(0) &&
            Time.time >= siguienteDisparo)
        {
            DispararBala();
            siguienteDisparo = Time.time + cooldownDisparo;
        }
    }

    
void DispararBala()
{
    // Punto exacto al que apunta el centro de la cámara
    Vector3 objetivo = camara.position + camara.forward * distancia;

    // Dirección desde el arma hasta el objetivo
    Vector3 direccion = (objetivo - puntoDisparo.position).normalized;

    GameObject nuevaBala = Instantiate(
        prefabBala,
        puntoDisparo.position,
        Quaternion.LookRotation(direccion)
    );

    Bala scriptBala = nuevaBala.GetComponent<Bala>();

    if (scriptBala != null)
    {
        scriptBala.Configurar(transform.root);
    }
}

}
