using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class GrabadorPeluche : MonoBehaviour
{
    public static GrabadorPeluche pelucheActivo;

    public AudioSource audioSource;
    public int duracionMaximaSegundos = 5;

    private string microfonoActivo;
    private AudioClip grabacion;
    private bool grabando = false;

    void Start()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (Microphone.devices.Length > 0)
            microfonoActivo = Microphone.devices[0];

        XRGrabInteractable grab = GetComponent<XRGrabInteractable>();
        if (grab != null)
        {
            grab.selectEntered.AddListener(AlAgarrar);
        }
    }

    private void AlAgarrar(SelectEnterEventArgs args)
    {
        pelucheActivo = this;
        Debug.Log("Peluche seleccionado para audio: " + gameObject.name);
    }

    public void EmpezarAGrabar()
    {
        if (string.IsNullOrEmpty(microfonoActivo) || grabando) return;
        grabando = true;
        grabacion = Microphone.Start(microfonoActivo, false, duracionMaximaSegundos, 44100);
        Debug.Log("GRABANDO en: " + gameObject.name);
    }

    public void PararDeGrabar()
    {
        if (!grabando) return;
        int muestras = Microphone.GetPosition(microfonoActivo);
        Microphone.End(microfonoActivo);
        grabando = false;

        if (muestras > 0 && audioSource != null)
        {
            audioSource.clip = grabacion;
            Debug.Log("Audio guardado en: " + gameObject.name);
        }
    }

    public void ReproducirVoz()
    {
        if (audioSource != null && audioSource.clip != null && !grabando)
        {
            audioSource.Play();
        }
    }
}