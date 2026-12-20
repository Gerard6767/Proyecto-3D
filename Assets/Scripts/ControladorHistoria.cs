
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class ControladorHistoria : MonoBehaviour
{
    public GameObject menuPrincipal;
    public GameObject panelModos;
    public GameObject panelVideoHistoria;

    public VideoPlayer videoPlayer;

    public string nombreEscenaJuego = "GaleriaTiro";

    public void IniciarHistoria()
    {
        menuPrincipal.SetActive(false);
        panelModos.SetActive(false);

        panelVideoHistoria.SetActive(true);

        panelVideoHistoria.transform.SetAsLastSibling();

        videoPlayer.prepareCompleted -= ReproducirVideo;
        videoPlayer.prepareCompleted += ReproducirVideo;

        videoPlayer.Prepare();
    }

    void ReproducirVideo(VideoPlayer vp)
    {
        vp.prepareCompleted -= ReproducirVideo;
        vp.Play();
    }

    void TerminarVideo(VideoPlayer vp)
    {
        SceneManager.LoadScene(nombreEscenaJuego);
    }

    void OnEnable()
    {
        if (videoPlayer != null)
            videoPlayer.loopPointReached += TerminarVideo;
    }

    void OnDisable()
    {
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= TerminarVideo;
            videoPlayer.prepareCompleted -= ReproducirVideo;
        }
    }
}
