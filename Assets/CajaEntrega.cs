using UnityEngine;
using TMPro;

public class CajaEntrega : MonoBehaviour
{
    [Header("Detección")]
    public string tagPeluche = "Peluche";

    [Header("Contador")]
    public TMP_Text textoContador;
    public int puntuacionInicial = 0;

    private int peluchesEntregados;

    void Start()
    {
        peluchesEntregados = puntuacionInicial;
        ActualizarTexto();
    }

    private void OnTriggerEnter(Collider other)
    {
        // Buscamos si el objeto que entra (o alguno de sus padres) tiene el tag del peluche
        Transform objetivo = other.transform;
        while (objetivo != null)
        {
            if (objetivo.CompareTag(tagPeluche))
            {
                EntregarPeluche(objetivo.gameObject);
                break;
            }
            objetivo = objetivo.parent;
        }
    }

    private void EntregarPeluche(GameObject peluche)
    {
        peluchesEntregados++;
        ActualizarTexto();

        // Desaparece el peluche al entrar en la caja
        Destroy(peluche);
    }

    private void ActualizarTexto()
    {
        if (textoContador != null)
        {
            textoContador.text = peluchesEntregados.ToString();
        }
    }

    public void ReiniciarContador()
    {
        peluchesEntregados = puntuacionInicial;
        ActualizarTexto();
    }
}