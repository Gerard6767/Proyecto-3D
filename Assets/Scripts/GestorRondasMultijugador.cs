
using UnityEngine;
using TMPro;

public class GestorRondasMultijugador : MonoBehaviour
{
    public static GestorRondasMultijugador instancia;

    [Header("Interfaz")]
    public TMP_Text textoJugador;
    public TMP_Text textoTiempo;
    public TMP_Text textoPuntos;
    public GameObject panelFinal;
    public TMP_Text textoResultado;

    [Header("Configuracion")]
    public float tiempoRonda = 120f;

    private float tiempoRestante;

    private int puntosJugador1 = 0;
    private int puntosJugador2 = 0;

    private int jugadorActual = 1;

    private bool rondaActiva = false;

    public ObjetoDestruible[] dianas;

    public bool RondaActiva
    {
        get { return rondaActiva; }
    }

    void Start()
    {
        instancia = this;

        if (panelFinal != null)
            panelFinal.SetActive(false);

        IniciarPartida();
    }

    void Update()
    {
        if (rondaActiva == false)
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
        rondaActiva = false;

        if (jugadorActual == 1)
        {
            jugadorActual = 2;

            ReiniciarDianas();

            IniciarTurno();
        }
        else
        {
            FinalizarPartida();
        }
    }

    public void SumarPuntos(int puntos)
    {
        if (rondaActiva == false)
            return;

        if (jugadorActual == 1)
            puntosJugador1 += puntos;
        else
            puntosJugador2 += puntos;

        ActualizarInterfaz();
    }

    void ReiniciarDianas()
    {
        foreach (ObjetoDestruible diana in dianas)
        {
            if (diana != null)
                diana.gameObject.SetActive(true);
        }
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
        textoPuntos.text =
            "PUNTOS\n\n" +
            "Jugador 1: " + puntosJugador1 + "\n\n" +
            "Jugador 2: " + puntosJugador2;
                           
}

    void FinalizarPartida()
    {
        rondaActiva = false;

        panelFinal.SetActive(true);

        if (puntosJugador1 > puntosJugador2)
        {
            textoResultado.text = "¡GANA EL JUGADOR 1!";
        }
        else if (puntosJugador2 > puntosJugador1)
        {
            textoResultado.text = "¡GANA EL JUGADOR 2!";
        }
        else
        {
            textoResultado.text = "¡EMPATE!";
        }

        textoResultado.text += "\nJugador 1: " + puntosJugador1 +
                               "\nJugador 2: " + puntosJugador2;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ReiniciarPartida()
    {
        if (panelFinal != null)
            panelFinal.SetActive(false);

        ReiniciarDianas();

        IniciarPartida();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
