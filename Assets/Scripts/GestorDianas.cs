

using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GestorDianas : MonoBehaviour
{
    [Header("Dianas")]
    public GameObject prefabDiana;
    public Transform[] puntosSpawn;

    [Header("Interfaz")]
    public CanvasGroup pantallaNegra;
    public TMP_Text textoRecuerdo;
    public float tiempoTransicion = 2.5f;

    [Header("Sonido de los recuerdos")]
    public AudioSource audioRecuerdo;
    public AudioClip sonidoRecuerdo;

    [Header("Recuerdos del protagonista")]
    [TextArea(2, 3)]
    public string[] pensamientos =
    {
        "Esto... me recuerda a algo.",
        "¿Por qué siento que ya he estado aquí?",
        "Hay algo que debería recordar...",
        "¿Por qué me resulta tan familiar este lugar?",
        "Tengo la sensación de que algo salió mal...",
        "Esa sensación... no es la primera vez.",
        "¿Y si todo esto ya ocurrió antes?",
        "Necesito recordar qué pasó..."
    };

    private int indicePensamiento = 0;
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
            SceneManager.LoadScene("Trastienda");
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

        // Mostrar pensamiento del protagonista
        if (textoRecuerdo != null &&
            pensamientos != null &&
            pensamientos.Length > 0)
        {
            textoRecuerdo.text = pensamientos[indicePensamiento];

            indicePensamiento =
                (indicePensamiento + 1) % pensamientos.Length;
        }

        // Reproducir sonido del recuerdo
       if (audioRecuerdo != null && sonidoRecuerdo != null)
{
    audioRecuerdo.PlayOneShot(sonidoRecuerdo);
    Debug.Log("SONIDO DEL RECUERDO REPRODUCIDO");
}
else
{
    Debug.LogError("FALTA AUDIO SOURCE O AUDIO CLIP");
}

        // Esperar durante la transición
        yield return new WaitForSecondsRealtime(tiempoTransicion);

        // Aumentar número de dianas
        cantidadDianas++;

        // Crear siguiente tanda
        CrearTanda();

        // Ocultar pantalla negra
        if (pantallaNegra != null)
        {
            pantallaNegra.alpha = 0f;
        }

        cambiandoRonda = false;
    }
}
