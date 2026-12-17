
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GestorRondasMultijugador : MonoBehaviour
{
    public static GestorRondasMultijugador instancia;

    [Header("Interfaz")]
    public TMP_Text textoJugador;
    public TMP_Text textoTiempo;
    public TMP_Text textoPuntos;
    public GameObject panelFinal;
    public TMP_Text textoResultado;

    [Header("Transicion de dianas")]
    public CanvasGroup pantallaNegra;
    public float tiempoTransicion = 1f;

    [Header("Pantalla de inicio de turno")]
    public CanvasGroup pantallaCambioJugador;
    public TMP_Text textoCambioJugador;

    [Header("Menu")]
    public string nombreEscenaMenu = "Menu Inicial";

    [Header("Configuracion")]
    public float tiempoRonda = 120f;

    [Header("Dianas aleatorias")]
    public GameObject prefabDiana;
    public Transform[] puntosSpawn;
    public int minimoDianas = 1;
    public int maximoDianas = 5;

    private float tiempoRestante;

    private int puntosJugador1 = 0;
    private int puntosJugador2 = 0;

    private int jugadorActual = 1;
    private int dianasVivas = 0;

    private bool rondaActiva = false;
    private bool cambiandoJugador = false;
    private bool esperandoInicio = false;

    private List<GameObject> dianasActuales = new List<GameObject>();

    public bool RondaActiva
    {
        get { return rondaActiva; }
    }

    void Start()
    {
        instancia = this;

        if (panelFinal != null)
            panelFinal.SetActive(false);

        if (pantallaNegra != null)
        {
            pantallaNegra.alpha = 0f;
            pantallaNegra.interactable = false;
            pantallaNegra.blocksRaycasts = false;
        }

        if (pantallaCambioJugador != null)
        {
            pantallaCambioJugador.alpha = 0f;
            pantallaCambioJugador.interactable = false;
            pantallaCambioJugador.blocksRaycasts = false;
        }

        IniciarPartida();
    }

    void Update()
    {
        if (!rondaActiva || cambiandoJugador)
            return;

        tiempoRestante -= Time.deltaTime;

        if (tiempoRestante <= 0)
        {
            tiempoRestante = 0;
            TerminarTurno();
        }

        ActualizarInterfaz();
    }

    void IniciarPartida()
    {
        puntosJugador1 = 0;
        puntosJugador2 = 0;

        jugadorActual = 1;

        EliminarDianas();
        CrearTandaAleatoria();

        MostrarPantallaInicio("JUGADOR 1");
    }

    void MostrarPantallaInicio(string jugador)
    {
        esperandoInicio = true;
        rondaActiva = false;

        if (textoCambioJugador != null)
            textoCambioJugador.text = jugador;

        if (pantallaCambioJugador != null)
        {
            pantallaCambioJugador.alpha = 1f;
            pantallaCambioJugador.interactable = true;
            pantallaCambioJugador.blocksRaycasts = true;
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        ActualizarInterfaz();
    }

    public void ComenzarTurnoDesdePantalla()
{
    if (!esperandoInicio)
        return;

    esperandoInicio = false;

    if (pantallaCambioJugador != null)
    {
        pantallaCambioJugador.alpha = 0f;
        pantallaCambioJugador.interactable = false;
        pantallaCambioJugador.blocksRaycasts = false;
    }

    StartCoroutine(PrepararCamara());
}

IEnumerator PrepararCamara()
{
    Cursor.lockState = CursorLockMode.None;
    Cursor.visible = true;

   yield return null;

    Cursor.lockState = CursorLockMode.Locked;
    Cursor.visible = false;

    yield return null;

    IniciarTurno();
}

    void IniciarTurno()
    {
        tiempoRestante = tiempoRonda;
        rondaActiva = true;

        ActualizarInterfaz();
    }

    void TerminarTurno()
    {
        if (cambiandoJugador || esperandoInicio)
            return;

        rondaActiva = false;

        if (jugadorActual == 1)
        {
            CambiarJugador();
        }
        else
        {
            FinalizarPartida();
        }
    }

    void CambiarJugador()
    {
        cambiandoJugador = true;

        jugadorActual = 2;

        // Eliminar las dianas del jugador 1
        EliminarDianas();

        // Crear nuevas dianas para el jugador 2
        CrearTandaAleatoria();

        cambiandoJugador = false;

        // Mostrar la pantalla hasta que el jugador pulse el boton
        MostrarPantallaInicio("JUGADOR 2");
    }

    void CrearTandaAleatoria()
    {
        if (prefabDiana == null || puntosSpawn == null ||
            puntosSpawn.Length == 0)
        {
            Debug.LogWarning("Falta configurar el prefab o los puntos Spawn.");
            return;
        }

        int maximo = Mathf.Min(maximoDianas, puntosSpawn.Length);
        int minimo = Mathf.Clamp(minimoDianas, 1, maximo);

        int cantidad = Random.Range(minimo, maximo + 1);

        dianasVivas = 0;

        List<Transform> puntosDisponibles =
            new List<Transform>(puntosSpawn);

        for (int i = 0; i < cantidad; i++)
        {
            int indice = Random.Range(0, puntosDisponibles.Count);

            Transform punto = puntosDisponibles[indice];

            puntosDisponibles.RemoveAt(indice);

            GameObject nuevaDiana = Instantiate(
                prefabDiana,
                punto.position,
                prefabDiana.transform.rotation
            );

            ObjetoDestruible objeto =
                nuevaDiana.GetComponent<ObjetoDestruible>();

            if (objeto != null)
            {
                objeto.ConfigurarMultijugador(this);

                dianasActuales.Add(nuevaDiana);
                dianasVivas++;
            }
            else
            {
                Debug.LogWarning("La diana no tiene ObjetoDestruible.");
            }
        }

        Debug.Log("Tanda del jugador " + jugadorActual +
                  ": " + dianasVivas + " dianas.");
    }

    public void DianaDestruida(GameObject diana)
    {
        if (!rondaActiva || cambiandoJugador)
            return;

        dianasActuales.Remove(diana);

        dianasVivas--;

        if (dianasVivas <= 0)
        {
            StartCoroutine(NuevaTanda());
        }
    }

    IEnumerator NuevaTanda()
    {
        cambiandoJugador = true;

        // Mostrar pantalla negra
        if (pantallaNegra != null)
        {
            pantallaNegra.alpha = 1f;
        }

        // Esperar un segundo
        yield return new WaitForSecondsRealtime(tiempoTransicion);

        // Crear una nueva tanda aleatoria
        if (rondaActiva)
            CrearTandaAleatoria();

        // Ocultar pantalla negra
        if (pantallaNegra != null)
        {
            pantallaNegra.alpha = 0f;
        }

        cambiandoJugador = false;
    }

    void EliminarDianas()
    {
        foreach (GameObject diana in dianasActuales)
        {
            if (diana != null)
                Destroy(diana);
        }

        dianasActuales.Clear();
        dianasVivas = 0;
    }

    public void SumarPuntos(int puntos)
    {
        if (!rondaActiva)
            return;

        if (jugadorActual == 1)
            puntosJugador1 += puntos;
        else
            puntosJugador2 += puntos;

        ActualizarInterfaz();
    }

    void ActualizarInterfaz()
    {
        int minutos = Mathf.FloorToInt(tiempoRestante / 60);
        int segundos = Mathf.FloorToInt(tiempoRestante % 60);

        if (textoJugador != null)
            textoJugador.text = "JUGADOR " + jugadorActual;

        if (textoTiempo != null)
            textoTiempo.text = minutos.ToString("00") + ":" +
                               segundos.ToString("00");

        if (textoPuntos != null)
        {
            textoPuntos.text =
                "PUNTOS\n\n" +
                "Jugador 1: " + puntosJugador1 + "\n\n" +
                "Jugador 2: " + puntosJugador2;
        }
    }

    void FinalizarPartida()
    {
        rondaActiva = false;

        if (panelFinal != null)
            panelFinal.SetActive(true);

        if (textoResultado != null)
        {
            if (puntosJugador1 > puntosJugador2)
                textoResultado.text = "¡GANA EL JUGADOR 1!";
            else if (puntosJugador2 > puntosJugador1)
                textoResultado.text = "¡GANA EL JUGADOR 2!";
            else
                textoResultado.text = "¡EMPATE!";

            textoResultado.text +=
                "\nJugador 1: " + puntosJugador1 +
                "\nJugador 2: " + puntosJugador2;
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ReiniciarPartida()
    {
        if (panelFinal != null)
            panelFinal.SetActive(false);

        if (pantallaNegra != null)
            pantallaNegra.alpha = 0f;

        if (pantallaCambioJugador != null)
            pantallaCambioJugador.alpha = 0f;

        cambiandoJugador = false;
        esperandoInicio = false;

        EliminarDianas();
        IniciarPartida();
    }

    public void VolverAlMenu()
    {
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SceneManager.LoadScene(nombreEscenaMenu);
    }
}
