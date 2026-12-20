using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(AudioSource))]
public class PelucheAudioActivo : MonoBehaviour
{
    public static PelucheAudioActivo UltimoTocado { get; private set; }

    private AudioSource audioSource;
    private XRGrabInteractable grabInteractable;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        grabInteractable = GetComponent<XRGrabInteractable>();
    }

    private void OnEnable()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.AddListener(OnAgarrado);
            grabInteractable.hoverEntered.AddListener(OnTocado);
        }
    }

    private void OnDisable()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.RemoveListener(OnAgarrado);
            grabInteractable.hoverEntered.RemoveListener(OnTocado);
        }
    }

    private void OnAgarrado(SelectEnterEventArgs args)
    {
        MarcarComoUltimo();
    }

    private void OnTocado(HoverEnterEventArgs args)
    {
        MarcarComoUltimo();
    }

    // Por si pruebas con clic de ratón en Play Mode
    private void OnMouseDown()
    {
        MarcarComoUltimo();
    }

    public void MarcarComoUltimo()
    {
        UltimoTocado = this;
        Debug.Log("Último peluche tocado: " + gameObject.name);
    }

    public void AsignarYReproducir(AudioClip clip)
    {
        if (clip == null) return;

        audioSource.clip = clip;
        audioSource.Stop();
        audioSource.Play();
        Debug.Log($"Audio '{clip.name}' asignado a '{gameObject.name}'");
    }
}