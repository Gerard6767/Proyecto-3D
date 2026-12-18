
using UnityEngine;

public class ParpadeoLuz : MonoBehaviour
{
    public float intensidadMaxima = 10f;
    public float intensidadMinima = 0.5f;
    public float velocidad = 12f;

    private Light luz;
    private float intensidadObjetivo;

    void Start()
    {
        luz = GetComponent<Light>();
        intensidadObjetivo = intensidadMaxima;
    }

    void Update()
    {
        if (luz == null) return;

        if (Random.value < 0.08f)
        {
            intensidadObjetivo = Random.Range(
                intensidadMinima,
                intensidadMaxima
            );
        }

        luz.intensity = Mathf.Lerp(
            luz.intensity,
            intensidadObjetivo,
            Time.deltaTime * velocidad
        );
    }
}
