using System.Collections;
using UnityEngine;
using TMPro;

public class ClockQuizManager : MonoBehaviour
{
    [Header("Quiz UI Panels")]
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

    [Header("Clock Models")]
    public GameObject clockModel;
    public GameObject digitalWatchModel; // Added 3D Digital Watch field

    [Header("Result UI")]
    public TextMeshProUGUI resultText;         // English Result Text
    public TextMeshProUGUI resultTextSinhala;  // Sinhala Result Text
    public GameObject retryButton;

    [Header("Quiz Inputs")]
    public TMP_InputField answerInput;
    public TMP_InputField answerInput4;

    [Header("Completion Object")]
    public GameObject fruitBasket;

    [Header("Audio Source")]
    public AudioSource voiceSource;

    [Header("Audio Clips - English")]
    public AudioClip quizStartEnglish;
    public AudioClip quiz2StartEnglish;
    public AudioClip quiz3StartEnglish;
    public AudioClip quiz4StartEnglish;
    public AudioClip correctVoiceEnglish;
    public AudioClip wrongVoiceEnglish;
    public AudioClip fruitBasketEnglish;

    [Header("Audio Clips - Sinhala")]
    public AudioClip quizStartSinhala;
    public AudioClip quiz2StartSinhala;
    public AudioClip quiz3StartSinhala;
    public AudioClip quiz4StartSinhala;
    public AudioClip correctVoiceSinhala;
    public AudioClip wrongVoiceSinhala;
    public AudioClip fruitBasketSinhala;

    [Header("Result Colors")]
    public Color correctColor = new Color32(46, 204, 113, 255);   // Green
    public Color wrongColor = new Color32(231, 76, 60, 255);      // Red

    [Header("Completion Effects")]
    public ParticleSystem fruitBasketSparkle;

    private bool quizStarted = false;
    private int currentQuiz = 1;

    void Start()
    {
        // Hide UI Panels initially
        quizPanel.SetActive(false);
        quizPanel2.SetActive(false);
        quizPanel3.SetActive(false);
        quizPanel4.SetActive(false);
        resultPanel.SetActive(false);

        // Hide Digital Watch model initially
        if (digitalWatchModel != null)
        {
            digitalWatchModel.SetActive(false);
        }

        if (fruitBasket != null)
        {
            fruitBasket.SetActive(false);

            if (fruitBasketSparkle != null)
            {
                fruitBasketSparkle.gameObject.SetActive(true);
                fruitBasketSparkle.Play();
            }
        }
    }

    // Call this when marker is detected
    public void StartQuiz()
    {
        if (quizStarted) return;

        quizStarted = true;
        StartCoroutine(ShowQuizAfterDelay());
    }

    IEnumerator ShowQuizAfterDelay()
    {
        yield return new WaitForSeconds(1f);

        currentQuiz = 1;
        
        quizPanel.SetActive(true);
        quizPanel2.SetActive(false);
        UpdateQuizTextLanguage(1);

        PlayLanguageAudio(quizStartEnglish, quizStartSinhala);
    }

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

        PlayLanguageAudio(correctVoiceEnglish, correctVoiceSinhala);

        yield return new WaitForSeconds(2f);

        resultPanel.SetActive(false);

        // Quiz 1 -> Quiz 2
        if (currentQuiz == 1)
        {
            currentQuiz = 2;
            quizPanel2.SetActive(true);
            UpdateQuizTextLanguage(2);

            PlayLanguageAudio(quiz2StartEnglish, quiz2StartSinhala);
        }
        // Quiz 2 -> Quiz 3
        else if (currentQuiz == 2)
        {
            currentQuiz = 3;
            answerInput.text = "";

            if (clockModel != null)
                clockModel.SetActive(false);

            quizPanel3.SetActive(true);
            UpdateQuizTextLanguage(3);

            PlayLanguageAudio(quiz3StartEnglish, quiz3StartSinhala);
        }
        // Quiz 3 -> Quiz 4
        else if (currentQuiz == 3)
        {
            currentQuiz = 4;
            answerInput4.text = "";

            // Show Digital Watch 3D Model when Quiz 4 starts
            if (digitalWatchModel != null)
            {
                digitalWatchModel.SetActive(true);
            }

            quizPanel4.SetActive(true);
            UpdateQuizTextLanguage(4);

            PlayLanguageAudio(quiz4StartEnglish, quiz4StartSinhala);
        }
        // Quiz 4 completed
        else if (currentQuiz == 4)
        {
            // Hide Digital Watch 3D Model when Quiz 4 ends
            if (digitalWatchModel != null)
            {
                digitalWatchModel.SetActive(false);
            }

            yield return new WaitForSeconds(1f);

            if (fruitBasket != null)
                fruitBasket.SetActive(true);

            PlayLanguageAudio(fruitBasketEnglish, fruitBasketSinhala);

            Debug.Log("All quizzes completed!");
        }
    }

    public void CorrectAnswer()
    {
        StartCoroutine(CorrectSequence());
    }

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

        PlayLanguageAudio(wrongVoiceEnglish, wrongVoiceSinhala);
    }

    public void RetryQuiz()
    {
        resultPanel.SetActive(false);

        quizPanel.SetActive(currentQuiz == 1);
        quizPanel2.SetActive(currentQuiz == 2);
        quizPanel3.SetActive(currentQuiz == 3);
        quizPanel4.SetActive(currentQuiz == 4);

        UpdateQuizTextLanguage(currentQuiz);
    }

    // =========================
    // LANGUAGE & TEXT CONTROL
    // =========================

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

    private void PlayLanguageAudio(AudioClip englishClip, AudioClip sinhalaClip)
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

    private void PlayVoice(AudioClip clip)
    {
        if (clip == null || voiceSource == null) return;

        voiceSource.Stop();
        voiceSource.clip = clip;
        voiceSource.Play();
    }

    // =========================
    // SUBMISSIONS
    // =========================

    public void SubmitQuiz3()
    {
        string answer = answerInput.text.Trim().ToLower();
        answer = System.Text.RegularExpressions.Regex.Replace(answer, @"\s+", " ");

        if (answer == "24 hours" || answer == "24" || answer == "24 hrs" || answer == "24 hr" || answer == "24 hour")
        {
            CorrectAnswer();
        }
        else
        {
            WrongAnswer();
        }
    }

    public void SubmitQuiz4()
{
    string answer = answerInput4.text.Trim().ToLower();
    
    // Normalize spaces so "9.16 pm" becomes "9.16pm"
    answer = answer.Replace(" ", "");

    if (answer == "9.16" || answer == "9.16pm" || answer == "9:16" || answer == "9:16pm")
    {
        CorrectAnswer();
    }
    else
    {
        WrongAnswer();
    }
}
}