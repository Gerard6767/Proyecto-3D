
using UnityEngine;

public class Disparar3 : MonoBehaviour
{
    public Transform camara;
    public Transform puntoDisparo;
    public GameObject prefabBala;

    [Header("Sonido del disparo")]
    public AudioSource audioDisparo;
    public AudioClip sonidoDisparo;

    public float distancia = 100f;

    [Header("Capas")]
    public LayerMask capasDianas;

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
        // Reproducir sonido del disparo
        if (audioDisparo != null && sonidoDisparo != null)
        {
            audioDisparo.PlayOneShot(sonidoDisparo);
        }

        Camera cam = camara.GetComponent<Camera>();

        Ray rayo = cam.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );
        Vector3 objetivo = rayo.origin + rayo.direction * distancia;

        RaycastHit impacto;

        if (Physics.Raycast(rayo, out impacto, distancia, capasDianas))
        {
            objetivo = impacto.point;
            
        }

        Vector3 direccion =
            (objetivo - puntoDisparo.position).normalized;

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
