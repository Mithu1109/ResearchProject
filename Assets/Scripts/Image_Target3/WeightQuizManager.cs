using System.Collections;
using UnityEngine;
using TMPro;

public class WeightQuizManager : MonoBehaviour
{
    [Header("Quiz UI")]
    public GameObject quizPanel;
    public GameObject quizPanel2;
    public GameObject quizPanel3;
    public GameObject quizPanel4;
    public GameObject resultPanel;

    [Header("Quiz Question Texts (English / Sinhala)")]
    public TMP_Text questionText1Eng;
    public TMP_Text questionText1Sin;
    [Space(5)]
    public TMP_Text questionText2Eng;
    public TMP_Text questionText2Sin;
    [Space(5)]
    public TMP_Text questionText3Eng;
    public TMP_Text questionText3Sin;
    [Space(5)]
    public TMP_Text questionText4Eng;
    public TMP_Text questionText4Sin;

    [Header("Result UI")]
    public TMP_InputField answerInput;
    public TextMeshProUGUI resultText;         // English Result Text
    public TextMeshProUGUI resultTextSinhala;  // Sinhala Result Text
    public GameObject retryButton;

    [Header("Audio")]
    public AudioSource voiceSource;

    [Header("Quiz Start Audio")]
    public AudioClip quizStartEnglish;
    public AudioClip quizStartSinhala;

    [Header("Quiz 2 Start Audio")]
    public AudioClip quiz2StartEnglish;
    public AudioClip quiz2StartSinhala;

    [Header("Quiz 3 Start Audio")]
    public AudioClip quiz3StartEnglish;
    public AudioClip quiz3StartSinhala;

    [Header("Quiz 4 Start Audio")]
    public AudioClip quiz4StartEnglish;
    public AudioClip quiz4StartSinhala;

    [Header("Correct Audio")]
    public AudioClip correctVoiceEnglish;
    public AudioClip correctVoiceSinhala;

    [Header("Wrong Audio")]
    public AudioClip wrongVoiceEnglish;
    public AudioClip wrongVoiceSinhala;

    [Header("Marker Controller")]
    public WeightMarkerController markerController;

    [Header("Result Colors")]
    public Color correctColor = new Color32(46, 204, 113, 255);   // Green
    public Color wrongColor = new Color32(231, 76, 60, 255);      // Red

    private bool quizStarted = false;
    private int currentQuiz = 1;
    private int filledCupCount = 0;

    void Start()
    {
        quizPanel.SetActive(false);
        quizPanel2.SetActive(false);
        quizPanel3.SetActive(false);
        quizPanel4.SetActive(false);
        resultPanel.SetActive(false);
    }

    //==================================================
    // START QUIZ
    //==================================================

    public void StartQuiz()
    {
        if (quizStarted)
            return;

        quizStarted = true;

        StartCoroutine(ShowQuizAfterDelay());
    }

    IEnumerator ShowQuizAfterDelay()
    {
        yield return new WaitForSeconds(1f);

        currentQuiz = 1;

        quizPanel.SetActive(true);
        quizPanel2.SetActive(false);
        quizPanel3.SetActive(false);
        quizPanel4.SetActive(false);

        UpdateQuizTextLanguage(1);

        PlayLanguageAudio(
            quizStartEnglish,
            quizStartSinhala
        );
    }

    //==================================================
    // CORRECT SEQUENCE
    //==================================================

    IEnumerator CorrectSequence()
    {
        quizPanel.SetActive(false);
        quizPanel2.SetActive(false);
        quizPanel3.SetActive(false);
        quizPanel4.SetActive(false);

        resultPanel.SetActive(true);

        // Setup Result UI for Correct Answer
        SetResultText(
            englishMsg: "Correct!", 
            sinhalaMsg: "ksjeroshs", 
            textColor: correctColor
        );

        retryButton.SetActive(false);

        PlayLanguageAudio(
            correctVoiceEnglish,
            correctVoiceSinhala
        );

        yield return new WaitForSeconds(2f);

        resultPanel.SetActive(false);

        if (currentQuiz == 1)
        {
            currentQuiz = 2;

            quizPanel2.SetActive(true);
            UpdateQuizTextLanguage(2);

            PlayLanguageAudio(
                quiz2StartEnglish,
                quiz2StartSinhala
            );
        }
        else if (currentQuiz == 2)
        {
            if (markerController != null)
            {
                markerController.ActivatePhase3();
            }
        }
        else if (currentQuiz == 3)
        {
            currentQuiz = 4;

            answerInput.text = "";
            quizPanel4.SetActive(true);
            UpdateQuizTextLanguage(4);

            PlayLanguageAudio(
                quiz4StartEnglish,
                quiz4StartSinhala
            );
        }
        else if (currentQuiz == 4)
        {
            if (markerController != null)
            {
                markerController.ActivatePhase4();
            }

            Debug.Log("Phase 4 Activated");
        }
    }

    //==================================================
    // CORRECT ANSWER
    //==================================================

    public void CorrectAnswer()
    {
        StartCoroutine(CorrectSequence());
    }

    //==================================================
    // WRONG ANSWER
    //==================================================

    public void WrongAnswer()
    {
        quizPanel.SetActive(false);
        quizPanel2.SetActive(false);
        quizPanel3.SetActive(false);
        quizPanel4.SetActive(false);

        resultPanel.SetActive(true);

        // Setup Result UI for Wrong Answer
        SetResultText(
            englishMsg: "Oops! Try Again!", 
            sinhalaMsg: " kej;;a W;aidy lrkak", 
            textColor: wrongColor
        );

        retryButton.SetActive(true);

        PlayLanguageAudio(
            wrongVoiceEnglish,
            wrongVoiceSinhala
        );
    }

    //==================================================
    // RETRY
    //==================================================

    public void RetryQuiz()
    {
        resultPanel.SetActive(false);

        quizPanel.SetActive(currentQuiz == 1);
        quizPanel2.SetActive(currentQuiz == 2);
        quizPanel3.SetActive(currentQuiz == 3);
        quizPanel4.SetActive(currentQuiz == 4);

        UpdateQuizTextLanguage(currentQuiz);
    }

    //==================================================
    // QUIZ 3 -> START AFTER BOTH CUPS
    //==================================================

    public void CupFilled()
    {
        filledCupCount++;

        if (filledCupCount >= 2)
        {
            StartCoroutine(StartQuiz3Routine());
        }
    }

    IEnumerator StartQuiz3Routine()
    {
        yield return new WaitForSeconds(2f);

        currentQuiz = 3;

        quizPanel.SetActive(false);
        quizPanel2.SetActive(false);
        quizPanel4.SetActive(false);
        resultPanel.SetActive(false);

        quizPanel3.SetActive(true);
        UpdateQuizTextLanguage(3);

        PlayLanguageAudio(
            quiz3StartEnglish,
            quiz3StartSinhala
        );
    }

    //==================================================
    // QUIZ 4 SUBMIT
    //==================================================

    public void SubmitQuiz4()
    {
        string answer = answerInput.text.ToLower().Trim();

        // Remove spaces
        answer = answer.Replace(" ", "");

        if (answer == "2kg300g")
        {
            CorrectAnswer();
        }
        else
        {
            WrongAnswer();
        }
    }

    //==================================================
    // LANGUAGE & TEXT CONTROL
    //==================================================

    private void SetResultText(string englishMsg, string sinhalaMsg, Color textColor)
    {
        bool isSinhala = (LanguageManager.selectedLanguage == "Sinhala");

        if (isSinhala)
        {
            if (resultText != null) resultText.gameObject.SetActive(false);
            if (resultTextSinhala != null)
            {
                resultTextSinhala.gameObject.SetActive(true);
                resultTextSinhala.text = sinhalaMsg;
                resultTextSinhala.color = textColor;
            }
        }
        else
        {
            if (resultTextSinhala != null) resultTextSinhala.gameObject.SetActive(false);
            if (resultText != null)
            {
                resultText.gameObject.SetActive(true);
                resultText.text = englishMsg;
                resultText.color = textColor;
            }
        }
    }

    private void UpdateQuizTextLanguage(int quizIndex)
    {
        bool isSinhala = (LanguageManager.selectedLanguage == "Sinhala");

        switch (quizIndex)
        {
            case 1:
                if (questionText1Eng != null) questionText1Eng.gameObject.SetActive(!isSinhala);
                if (questionText1Sin != null) questionText1Sin.gameObject.SetActive(isSinhala);
                break;
            case 2:
                if (questionText2Eng != null) questionText2Eng.gameObject.SetActive(!isSinhala);
                if (questionText2Sin != null) questionText2Sin.gameObject.SetActive(isSinhala);
                break;
            case 3:
                if (questionText3Eng != null) questionText3Eng.gameObject.SetActive(!isSinhala);
                if (questionText3Sin != null) questionText3Sin.gameObject.SetActive(isSinhala);
                break;
            case 4:
                if (questionText4Eng != null) questionText4Eng.gameObject.SetActive(!isSinhala);
                if (questionText4Sin != null) questionText4Sin.gameObject.SetActive(isSinhala);
                break;
        }
    }

    //==================================================
    // AUDIO
    //==================================================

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

    void PlayVoice(AudioClip clip)
    {
        if (clip == null || voiceSource == null)
            return;

        voiceSource.Stop();
        voiceSource.clip = clip;
        voiceSource.Play();
    }
}