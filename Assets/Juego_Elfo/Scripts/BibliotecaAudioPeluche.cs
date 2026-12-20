using UnityEngine;

public class BibliotecaAudioPeluche : MonoBehaviour
{
    [Header("Tus 3 audios predeterminados")]
    public AudioClip audio1;
    public AudioClip audio2;
    public AudioClip audio3;

    [Header("Altavoz de apoyo (si aún no tocaste ningún peluche)")]
    public AudioSource altavozRespaldo;

    public void PonerAudio1() => AplicarAudio(audio1);
    public void PonerAudio2() => AplicarAudio(audio2);
    public void PonerAudio3() => AplicarAudio(audio3);

    private void AplicarAudio(AudioClip clip)
    {
        if (clip == null)
        {
            Debug.LogWarning("Falta asignar un AudioClip en BibliotecaAudioPeluche.");
            return;
        }

        if (PelucheAudioActivo.UltimoTocado != null)
        {
            PelucheAudioActivo.UltimoTocado.AsignarYReproducir(clip);
        }
        else if (altavozRespaldo != null)
        {
            altavozRespaldo.clip = clip;
            altavozRespaldo.Stop();
            altavozRespaldo.Play();
            Debug.Log("No hay peluche tocado aún; reproduciendo en respaldo: " + clip.name);
        }
    }
}