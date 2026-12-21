
using UnityEngine;

public class Llave : ObjetoInteractuable
{
    public static bool llaveConseguida = false;

    // Reiniciar la llave al iniciar una nueva partida.
    public static void ReiniciarLlave()
    {
        llaveConseguida = false;
    }

    public override void Interactuar()
    {
        llaveConseguida = true;

        Debug.Log("¡Has conseguido la llave!");

        Destroy(gameObject);
    }
}
