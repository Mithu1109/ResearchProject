/*using UnityEngine;
using Vuforia;
using System.Collections;
using TMPro;

public class WeightMarkerController : MonoBehaviour
{
    [Header("Phases")]
    public GameObject phase1;
    public GameObject phase2;
    public GameObject phase3;
    public GameObject phase4;

    [Header("UI")]
    public GameObject instructionText;
   
    [Header("Audio")]
    public AudioSource voiceSource;

    [Header("Phase 3 Audio")]
    public AudioClip phase3English;
    public AudioClip phase3Sinhala;

    [Header("Phase 4 Audio")]
    public AudioClip phase4English;
    public AudioClip phase4Sinhala;

    public AudioClip instructionEnglish;
    public AudioClip instructionSinhala;

    [Header("Quiz")]
    public WeightQuizManager quizManager;

    [Header("Phase 4 Effects")]
    public ParticleSystem CakeSparkle;

    // 🔒 STATE LOCKS (VERY IMPORTANT)
    private bool phaseStarted = false;
    private bool instructionShown = false;

    private ObserverBehaviour observerBehaviour;

    void Start()
    {
        observerBehaviour = GetComponent<ObserverBehaviour>();

        if (observerBehaviour != null)
        {
            observerBehaviour.OnTargetStatusChanged += OnTargetStatusChanged;
        }

        // Initial safe state
        phase1.SetActive(false);
        phase2.SetActive(false);
        phase3.SetActive(false);
        phase4.SetActive(false);
        instructionText.SetActive(false);
        
    }

    private void OnTargetStatusChanged(
        ObserverBehaviour behaviour,
        TargetStatus status)
    {
        bool isTracked =
            status.Status == Status.TRACKED ||
            status.Status == Status.EXTENDED_TRACKED;

        if (isTracked)
        {
            // =========================
            // PHASE START (ONLY ONCE)
            // =========================
            if (!phaseStarted)
            {
                phaseStarted = true;

                phase1.SetActive(true);
                phase2.SetActive(false);

                Debug.Log("Phase1 activated ONCE");
            }

            // =========================
            // INSTRUCTION (ONLY ONCE)
            // =========================
            if (!instructionShown)
            {
                instructionShown = true;

                instructionText.SetActive(true);
                PlayInstructionVoice();

                
            }
        }
        else
        {
            // IMPORTANT:
            // Do NOT reset states here (prevents flicker bug)

            instructionText.SetActive(false);
            
        }
    }

    void PlayInstructionVoice()
    {
        if (voiceSource == null)
            return;

        voiceSource.Stop();

        if (LanguageManager.selectedLanguage == "Sinhala")
        {
            voiceSource.clip = instructionSinhala;
        }
        else
        {
            voiceSource.clip = instructionEnglish;
        }

        voiceSource.Play();
    }

    private void OnDestroy()
    {
        if (observerBehaviour != null)
        {
            observerBehaviour.OnTargetStatusChanged -= OnTargetStatusChanged;
        }
    }

    public void OnPhase2Activated()
{
    StartCoroutine(ShowQuizAfterDelay());
}

IEnumerator ShowQuizAfterDelay()
{
    yield return new WaitForSeconds(1.5f);

    if (quizManager != null)
    {
        quizManager.StartQuiz();
    }
}

public void ActivatePhase3()
{
    phase2.SetActive(false);
    phase3.SetActive(true);

    PlayPhase3Voice();

    Debug.Log("Phase 3 Activated");
}

void PlayPhase3Voice()
{
    if (voiceSource == null)
        return;

    voiceSource.Stop();

    if (LanguageManager.selectedLanguage == "Sinhala")
        voiceSource.clip = phase3Sinhala;
    else
        voiceSource.clip = phase3English;

    voiceSource.Play();
}

void PlayPhase4Voice()
{
    if (voiceSource == null)
        return;

    voiceSource.Stop();

    if (LanguageManager.selectedLanguage == "Sinhala")
    {
        voiceSource.clip = phase4Sinhala;
    }
    else
    {
        voiceSource.clip = phase4English;
    }

    voiceSource.Play();
}

public void ActivatePhase4()
{
    phase3.SetActive(false);
    phase4.SetActive(true);

    if (CakeSparkle != null)
    {
        CakeSparkle.gameObject.SetActive(true);
        CakeSparkle.Clear();
        CakeSparkle.Play();
    }

    PlayPhase4Voice();

    Debug.Log("Phase 4 Activated");
}
}*/

using UnityEngine;
using Vuforia;
using System.Collections;
using TMPro;

public class WeightMarkerController : MonoBehaviour
{
    [Header("Phases")]
    public GameObject phase1;
    public GameObject phase2;
    public GameObject phase3;
    public GameObject phase4;

    [Header("UI Instructions (English / Sinhala)")]
    public TMP_Text instructionTextEng;
    public TMP_Text instructionTextSin;

    [Header("Audio")]
    public AudioSource voiceSource;

    [Header("Phase 3 Audio")]
    public AudioClip phase3English;
    public AudioClip phase3Sinhala;

    [Header("Phase 4 Audio")]
    public AudioClip phase4English;
    public AudioClip phase4Sinhala;

    public AudioClip instructionEnglish;
    public AudioClip instructionSinhala;

    [Header("Quiz")]
    public WeightQuizManager quizManager;

    [Header("Phase 4 Effects")]
    public ParticleSystem CakeSparkle;

    // 🔒 STATE LOCKS
    private bool phaseStarted = false;
    private bool instructionShown = false;

    private ObserverBehaviour observerBehaviour;

    void Start()
    {
        observerBehaviour = GetComponent<ObserverBehaviour>();

        if (observerBehaviour != null)
        {
            observerBehaviour.OnTargetStatusChanged += OnTargetStatusChanged;
        }

        // Initial safe state
        phase1.SetActive(false);
        phase2.SetActive(false);
        phase3.SetActive(false);
        phase4.SetActive(false);

        HideInstructions();
    }

    private void OnTargetStatusChanged(
        ObserverBehaviour behaviour,
        TargetStatus status)
    {
        bool isTracked =
            status.Status == Status.TRACKED ||
            status.Status == Status.EXTENDED_TRACKED;

        if (isTracked)
        {
            // =========================
            // PHASE START (ONLY ONCE)
            // =========================
            if (!phaseStarted)
            {
                phaseStarted = true;

                phase1.SetActive(true);
                phase2.SetActive(false);

                Debug.Log("Phase1 activated ONCE");
            }

            // =========================
            // INSTRUCTION (ONLY ONCE)
            // =========================
            if (!instructionShown)
            {
                instructionShown = true;

                ShowInstructionTextByLanguage();
                PlayInstructionVoice();
            }
        }
        else
        {
            // Do NOT reset phase states here (prevents flicker bug)
            HideInstructions();
        }
    }

    void ShowInstructionTextByLanguage()
    {
        bool isSinhala = (LanguageManager.selectedLanguage == "Sinhala");

        if (instructionTextEng != null)
            instructionTextEng.gameObject.SetActive(!isSinhala);

        if (instructionTextSin != null)
            instructionTextSin.gameObject.SetActive(isSinhala);
    }

    public void HideInstructions()
    {
        if (instructionTextEng != null) instructionTextEng.gameObject.SetActive(false);
        if (instructionTextSin != null) instructionTextSin.gameObject.SetActive(false);
    }

    void PlayInstructionVoice()
    {
        if (voiceSource == null)
            return;

        voiceSource.Stop();

        if (LanguageManager.selectedLanguage == "Sinhala")
        {
            voiceSource.clip = instructionSinhala;
        }
        else
        {
            voiceSource.clip = instructionEnglish;
        }

        voiceSource.Play();
    }

    private void OnDestroy()
    {
        if (observerBehaviour != null)
        {
            observerBehaviour.OnTargetStatusChanged -= OnTargetStatusChanged;
        }
    }

    // Called when sugar bag is tapped
    public void OnPhase2Activated()
    {
        // Hide both instruction texts as soon as user interacts
        HideInstructions();

        StartCoroutine(ShowQuizAfterDelay());
    }

    IEnumerator ShowQuizAfterDelay()
    {
        yield return new WaitForSeconds(1.5f);

        if (quizManager != null)
        {
            quizManager.StartQuiz();
        }
    }

    public void ActivatePhase3()
    {
        phase2.SetActive(false);
        phase3.SetActive(true);

        PlayPhase3Voice();

        Debug.Log("Phase 3 Activated");
    }

    void PlayPhase3Voice()
    {
        if (voiceSource == null)
            return;

        voiceSource.Stop();

        if (LanguageManager.selectedLanguage == "Sinhala")
            voiceSource.clip = phase3Sinhala;
        else
            voiceSource.clip = phase3English;

        voiceSource.Play();
    }

    void PlayPhase4Voice()
    {
        if (voiceSource == null)
            return;

        voiceSource.Stop();

        if (LanguageManager.selectedLanguage == "Sinhala")
        {
            voiceSource.clip = phase4Sinhala;
        }
        else
        {
            voiceSource.clip = phase4English;
        }

        voiceSource.Play();
    }

    public void ActivatePhase4()
    {
        phase3.SetActive(false);
        phase4.SetActive(true);

        if (CakeSparkle != null)
        {
            CakeSparkle.gameObject.SetActive(true);
            CakeSparkle.Clear();
            CakeSparkle.Play();
        }

        PlayPhase4Voice();

        Debug.Log("Phase 4 Activated");
    }
}