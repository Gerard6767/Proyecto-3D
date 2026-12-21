
using UnityEngine;
using System.Collections;

public class Puerta : ObjetoInteractuable
{
    [Header("Apertura")]
    public float anguloApertura = 90f;
    public float velocidad = 180f;

    [Header("Obstaculos")]
    public Transform hierbas;

    [Header("Llave")]
    public bool necesitaLlave = false;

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
    Debug.Log("PUERTA INTERACTUADA");
    Debug.Log("Necesita llave: " + necesitaLlave);
    Debug.Log("Llave conseguida: " + Llave.llaveConseguida);

    if (moviendose)
        return;

    if (!abierta && QuedanHierbas())
    {
        Debug.Log("Destruye las hierbas primero");
        return;
    }

    if (!abierta && necesitaLlave && !Llave.llaveConseguida)
    {
        Debug.Log("NO PUEDES ABRIR: FALTA LA LLAVE");
        return;
    }

    StartCoroutine(AbrirCerrar());
}

    bool QuedanHierbas()
    {
        if (hierbas == null)
            return false;

        ObjetoDestruible[] objetos =
            hierbas.GetComponentsInChildren<ObjetoDestruible>();

        return objetos.Length > 0;
    }

    IEnumerator AbrirCerrar()
    {
        moviendose = true;

        Quaternion destino;

        if (abierta)
            destino = rotacionCerrada;
        else
            destino = rotacionAbierta;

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
