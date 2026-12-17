using UnityEngine;
using UnityEngine.Events;

public class BotonToqueFisico : MonoBehaviour
{
    public float tiempoEspera = 0.5f;
    public UnityEvent alPulsar;

    private float ultimoToque = -10f;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Hand")) return;
        EjecutarPulsacion();
    }

    // Esto te permite probar el botón haciendo clic con el ratón en Play Mode
    private void OnMouseDown()
    {
        EjecutarPulsacion();
    }

    private void EjecutarPulsacion()
    {
        if (Time.time - ultimoToque < tiempoEspera) return;

        ultimoToque = Time.time;
        alPulsar.Invoke();
        Debug.Log("Botón pulsado: " + gameObject.name);
    }
}