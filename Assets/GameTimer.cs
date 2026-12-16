using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    [Header("Ajustes del Timer")]
    public float tiempoTotal = 60f;
    public bool iniciarAlEmpezar = true;

    [Header("Referencia UI")]
    public TMP_Text textoTimer;

    private float tiempoRestante;
    private bool corriendo;

    void Start()
    {
        ReiniciarTimer(iniciarAlEmpezar);
    }

    void Update()
    {
        if (!corriendo) return;

        tiempoRestante -= Time.deltaTime;

        if (tiempoRestante <= 0f)
        {
            tiempoRestante = 0f;
            corriendo = false;
            ActualizarTexto();
            AlTerminarTiempo();
        }
        else
        {
            ActualizarTexto();
        }
    }

    public void IniciarTimer()
    {
        corriendo = true;
    }

    public void PausarTimer()
    {
        corriendo = false;
    }

    public void ReiniciarTimer(bool empezarAutomaticamente = true)
    {
        tiempoRestante = tiempoTotal;
        corriendo = empezarAutomaticamente;
        ActualizarTexto();
    }

    private void ActualizarTexto()
    {
        if (textoTimer == null) return;

        int segundos = Mathf.CeilToInt(tiempoRestante);
        int minutos = segundos / 60;
        int segs = segundos % 60;
        textoTimer.text = $"{minutos:00}:{segs:00}";
    }

    private void AlTerminarTiempo()
    {
        Debug.Log("¡Se acabó el tiempo!");
    }
}