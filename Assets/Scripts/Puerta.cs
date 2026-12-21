
using UnityEngine;
using System.Collections;

public class Puerta : ObjetoInteractuable
{
    public float anguloApertura = 90f;
    public float velocidad = 180f;

    private Quaternion rotacionCerrada;
    private Quaternion rotacionAbierta;

    private bool abierta = false;
    private bool moviendose = false;

    void Start()
    {
        rotacionCerrada = transform.localRotation;

        rotacionAbierta = rotacionCerrada *
            Quaternion.Euler(0, -anguloApertura, 0);
    }

    public override void Interactuar()
    {
        if (!moviendose)
        {
            Debug.Log("ABRIENDO O CERRANDO PUERTA");
            StartCoroutine(AbrirCerrar());
        }
    }

    IEnumerator AbrirCerrar()
    {
        moviendose = true;

        Quaternion destino;

        if (abierta)
        {
            destino = rotacionCerrada;
        }
        else
        {
            destino = rotacionAbierta;
        }

        while (Quaternion.Angle(transform.localRotation, destino) > 0.1f)
        {
            transform.localRotation = Quaternion.RotateTowards(
                transform.localRotation,
                destino,
                velocidad * Time.deltaTime
            );

            yield return null;
        }

        transform.localRotation = destino;

        abierta = !abierta;
        moviendose = false;
    }
}
