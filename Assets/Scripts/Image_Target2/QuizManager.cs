using System.Collections;
using UnityEngine;
using TMPro;

public class QuizManager : MonoBehaviour
{
    [Header("Quiz UI")]
    public GameObject quizPanel;
    public GameObject quizPanel2;
    public GameObject quizPanel3;
    public GameObject quizPanel4;

    public GameObject resultPanel;

    public TextMeshProUGUI resultText;
    public TextMeshProUGUI resultTextSinhala;

    public GameObject retryButton;

    [Header("Instruction Text")]
    public TextMeshProUGUI instructionText;

    [Header("Result Colors")]
    public Color correctColor = new Color32(46, 204, 113, 255);   // Green
    public Color wrongColor = new Color32(231, 76, 60, 255);      // Red

    [Header("Quiz 1 Question")]
public TextMeshProUGUI questionText;
public TextMeshProUGUI questionTextSinhala;

[Header("Quiz 2 Question")]
public TextMeshProUGUI questionText2;
public TextMeshProUGUI questionTextSinhala2;

[Header("Quiz 3 Question")]
public TextMeshProUGUI questionText3;
public TextMeshProUGUI questionTextSinhala3;

[Header("Quiz 4 Question")]
public TextMeshProUGUI questionText4;
public TextMeshProUGUI questionTextSinhala4;


    [Header("Audio Source")]
    public AudioSource voiceSource;

    // =========================
    // AUDIO CLIPS
    // =========================

    [Header("Correct / Wrong Audio")]
    public AudioClip correctVoiceEnglish;
    public AudioClip correctVoiceSinhala;

    public AudioClip wrongVoiceEnglish;
    public AudioClip wrongVoiceSinhala;

    [Header("Phase Audio")]
    public AudioClip phase2StartEnglish;
    public AudioClip phase2StartSinhala;

    public AudioClip phase3StartEnglish;
    public AudioClip phase3StartSinhala;

    [Header("Quiz Audio")]
    public AudioClip quiz2StartEnglish;
    public AudioClip quiz2StartSinhala;

    public AudioClip quiz3StartEnglish;
    public AudioClip quiz3StartSinhala;

    public AudioClip quiz4StartEnglish;
    public AudioClip quiz4StartSinhala;

    // =========================
    // PHASE OBJECTS
    // =========================

    [Header("Phase Transition")]
    public GameObject phase1Setup;
    public GameObject phase2Setup;
    public GameObject phase3Setup;

    private int currentQuiz = 1;

    // =========================
    // START
    // =========================

    void Start()
    {
        Debug.Log("Selected Language: " + LanguageManager.selectedLanguage);
    }

    // =========================
    // SHOW QUIZ 1
    // =========================

    public void ShowQuiz()
    {
        currentQuiz = 1;

        quizPanel.SetActive(true);
        quizPanel2.SetActive(false);
        quizPanel3.SetActive(false);
        quizPanel4.SetActive(false);

        resultPanel.SetActive(false);

        SetLanguageTexts();
    }

    // =========================
    // SHOW QUIZ 2
    // =========================

    public void ShowQuiz2()
    {
        currentQuiz = 2;

        quizPanel.SetActive(false);
        quizPanel2.SetActive(true);
        quizPanel3.SetActive(false);
        quizPanel4.SetActive(false);

        resultPanel.SetActive(false);

        SetLanguageTexts();

        PlayLanguageAudio(quiz2StartEnglish, quiz2StartSinhala);
    }

    // =========================
    // SHOW QUIZ 3
    // =========================

    public void ShowQuiz3()
    {
        currentQuiz = 3;

        quizPanel.SetActive(false);
        quizPanel2.SetActive(false);
        quizPanel3.SetActive(true);
        quizPanel4.SetActive(false);

        resultPanel.SetActive(false);

        SetLanguageTexts();

        PlayLanguageAudio(quiz3StartEnglish, quiz3StartSinhala);
    }

    // =========================
    // SHOW QUIZ 4
    // =========================

    public void ShowQuiz4()
    {
        currentQuiz = 4;

        quizPanel.SetActive(false);
        quizPanel2.SetActive(false);
        quizPanel3.SetActive(false);
        quizPanel4.SetActive(true);

        resultPanel.SetActive(false);

        SetLanguageTexts();

        PlayLanguageAudio(quiz4StartEnglish, quiz4StartSinhala);
    }

    // =========================
    // CORRECT ANSWER
    // =========================

    public void CorrectAnswer()
    {
        StartCoroutine(CorrectSequence());

        instructionText.gameObject.SetActive(false);
    }

    IEnumerator CorrectSequence()
    {
        // Hide quizzes
        quizPanel.SetActive(false);
        quizPanel2.SetActive(false);
        quizPanel3.SetActive(false);
        quizPanel4.SetActive(false);

        // Show result panel
        resultPanel.SetActive(true);

        resultText.text = "Correct!";
        resultTextSinhala.text = "ksjeroshs";
        resultText.color = correctColor;
        retryButton.SetActive(false);

        PlayLanguageAudio(correctVoiceEnglish, correctVoiceSinhala);

        yield return new WaitForSeconds(2f);

        resultPanel.SetActive(false);

        // =========================
        // QUIZ 1 → PHASE 2
        // =========================

        if (currentQuiz == 1)
        {
            phase1Setup.SetActive(false);
            phase2Setup.SetActive(true);

            PlayLanguageAudio(phase2StartEnglish, phase2StartSinhala);

            instructionText.text = "Tap each glass to pour juice";
            instructionText.gameObject.SetActive(true);
        }

        // =========================
        // QUIZ 2 → PHASE 3
        // =========================

        else if (currentQuiz == 2)
        {
            phase2Setup.SetActive(false);
            phase3Setup.SetActive(true);

            PlayLanguageAudio(phase3StartEnglish, phase3StartSinhala);

            instructionText.text = "Tap each glass to pour juice";
            instructionText.gameObject.SetActive(true);
        }

        // =========================
        // QUIZ 3 COMPLETE
        // =========================

        else if (currentQuiz == 3)
        {
            phase3Setup.SetActive(false);

            ShowQuiz4();
        }
    }

    // =========================
    // WRONG ANSWER
    // =========================

    public void WrongAnswer()
    {
        quizPanel.SetActive(false);
        quizPanel2.SetActive(false);
        quizPanel3.SetActive(false);
        quizPanel4.SetActive(false);

        resultPanel.SetActive(true);

        resultText.text = "Oops Try Again!";
        resultTextSinhala.text = "kej;;a W;aidy lrkak";
        resultText.color = wrongColor;
        retryButton.SetActive(true);

        PlayLanguageAudio(wrongVoiceEnglish, wrongVoiceSinhala);
    }

    // =========================
    // RETRY QUIZ
    // =========================

    public void RetryQuiz()
    {
        Debug.Log("Retry clicked. Current Quiz index is: " + currentQuiz);

        resultPanel.SetActive(false);

        quizPanel.SetActive(currentQuiz == 1);
        quizPanel2.SetActive(currentQuiz == 2);
        quizPanel3.SetActive(currentQuiz == 3);
        quizPanel4.SetActive(currentQuiz == 4);

        SetLanguageTexts();
    }

    // =========================
    // PLAY LANGUAGE AUDIO
    // =========================

    void PlayLanguageAudio(AudioClip englishClip, AudioClip sinhalaClip)
    {
        if (LanguageManager.selectedLanguage == "Sinhala")
        {
            PlayVoice(sinhalaClip);
        }
        else
        {
            PlayVoice(englishClip);
        }
    }

    // =========================
    // PLAY AUDIO
    // =========================

    void PlayVoice(AudioClip clip)
    {
        if (clip == null || voiceSource == null)
            return;

        voiceSource.Stop();
        voiceSource.clip = clip;
        voiceSource.Play();
    }

    void SetLanguageTexts()
{
    bool isSinhala = LanguageManager.selectedLanguage == "Sinhala";

    // =========================
    // QUIZ 1
    // =========================
    if (questionText != null)
        questionText.gameObject.SetActive(!isSinhala);

    if (questionTextSinhala != null)
        questionTextSinhala.gameObject.SetActive(isSinhala);

    // =========================
    // QUIZ 2
    // =========================
    if (questionText2 != null)
        questionText2.gameObject.SetActive(!isSinhala);

    if (questionTextSinhala2 != null)
        questionTextSinhala2.gameObject.SetActive(isSinhala);

    // =========================
    // QUIZ 3
    // =========================
    if (questionText3 != null)
        questionText3.gameObject.SetActive(!isSinhala);

    if (questionTextSinhala3 != null)
        questionTextSinhala3.gameObject.SetActive(isSinhala);

    // =========================
    // QUIZ 4
    // =========================
    if (questionText4 != null)
        questionText4.gameObject.SetActive(!isSinhala);

    if (questionTextSinhala4 != null)
        questionTextSinhala4.gameObject.SetActive(isSinhala);

    // =========================
    // RESULT TEXT
    // =========================
    if (resultText != null)
        resultText.gameObject.SetActive(!isSinhala);

    if (resultTextSinhala != null)
        resultTextSinhala.gameObject.SetActive(isSinhala);
}
}



   


