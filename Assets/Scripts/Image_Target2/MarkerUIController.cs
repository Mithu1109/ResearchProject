using UnityEngine;
using Vuforia;

public class MarkerUIController : MonoBehaviour
{
    [Header("UI")]
    public GameObject instructionText;

    [Header("Audio")]
    public AudioSource voiceSource;

    public AudioClip introVoiceEnglish;
    public AudioClip introVoiceSinhala;

    [Header("Activity State")]
    public bool activityFinished = false;

    private bool introPlayed = false;

    private ObserverBehaviour observerBehaviour;

    // =========================
    // START
    // =========================

    void Start()
    {
        observerBehaviour = GetComponent<ObserverBehaviour>();

        if (observerBehaviour != null)
        {
            observerBehaviour.OnTargetStatusChanged += OnTargetStatusChanged;
        }
    }

    // =========================
    // TRACKING
    // =========================

    private void OnTargetStatusChanged(
        ObserverBehaviour behaviour,
        TargetStatus status)
    {
        if (activityFinished)
            return;

        bool isTracked =
            status.Status == Status.TRACKED ||
            status.Status == Status.EXTENDED_TRACKED;

        if (isTracked)
        {
            instructionText.SetActive(true);

            if (!introPlayed)
            {
                PlayIntroVoice();
                introPlayed = true;
            }
        }
        else
        {
            instructionText.SetActive(false);
        }
    }

    // =========================
    // PLAY INTRO VOICE
    // =========================

    void PlayIntroVoice()
    {
        voiceSource.Stop();

        if (LanguageManager.selectedLanguage == "Sinhala")
        {
            voiceSource.clip = introVoiceSinhala;
        }
        else
        {
            voiceSource.clip = introVoiceEnglish;
        }

        voiceSource.Play();
    }
}