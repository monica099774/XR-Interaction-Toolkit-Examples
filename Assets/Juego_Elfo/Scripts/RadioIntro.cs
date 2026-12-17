using UnityEngine;

public class RadioIntro : MonoBehaviour
{
    [Header("Referencias")]
    public AudioSource audioRadio;
    public GameTimer gameTimer;

    private bool timerIniciado = false;

    void Start()
    {
        if (audioRadio == null)
        {
            audioRadio = GetComponent<AudioSource>();
        }

        if (audioRadio != null && !audioRadio.isPlaying && audioRadio.clip != null)
        {
            audioRadio.Play();
        }
    }

    void Update()
    {
        if (timerIniciado || audioRadio == null || audioRadio.clip == null) return;

        // Cuando el audio deja de sonar porque ha llegado al final
        if (!audioRadio.isPlaying && audioRadio.time >= audioRadio.clip.length - 0.1f)
        {
            timerIniciado = true;
            if (gameTimer != null)
            {
                gameTimer.IniciarTimer();
            }
        }
    }
}