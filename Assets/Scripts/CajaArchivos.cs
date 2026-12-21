
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class CajaArchivos : ObjetoInteractuable
{
    [Header("Imagen y panel")]
    public GameObject panelArchivo;
    public Image imagenArchivo;

    private bool abierto = false;
    private Coroutine temporizador;

    void Start()
    {
        panelArchivo.SetActive(false);
    }

    public override void Interactuar()
    {
        if (abierto)
            return;

        abierto = true;
        panelArchivo.SetActive(true);

        Debug.Log("Has encontrado una fotografía");

        temporizador = StartCoroutine(CerrarImagen());
    }

    IEnumerator CerrarImagen()
    {
        yield return new WaitForSeconds(3f);

        panelArchivo.SetActive(false);
        abierto = false;

        temporizador = null;
    }
}
