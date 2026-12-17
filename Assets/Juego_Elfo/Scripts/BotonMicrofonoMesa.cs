using UnityEngine;

public class BotonMicrofonoMesa : MonoBehaviour
{
    public void PulsarGrabar()
    {
        if (GrabadorPeluche.pelucheActivo != null)
        {
            GrabadorPeluche.pelucheActivo.EmpezarAGrabar();
        }
    }

    public void PulsarParar()
    {
        if (GrabadorPeluche.pelucheActivo != null)
        {
            GrabadorPeluche.pelucheActivo.PararDeGrabar();
        }
    }

    public void PulsarReproducir()
    {
        if (GrabadorPeluche.pelucheActivo != null)
        {
            GrabadorPeluche.pelucheActivo.ReproducirVoz();
        }
    }
}