using UnityEngine;

public class Phase3Manager : MonoBehaviour
{
    [Header("References")]
    public QuizManager quizManager;

    [Header("UI")]
    public GameObject instructionText;

    private int filledGlassCount = 0;

    public void GlassFilled()
    {
        filledGlassCount++;

        // After 2 glasses → jar empty → open quiz 3
        if (filledGlassCount >= 2)
        {
            StartQuizPhase3();
        }
    }

    void StartQuizPhase3()
    {
        instructionText.SetActive(false);

        if (quizManager != null)
        {
            quizManager.ShowQuiz3();
        }
        else
        {
            Debug.LogError("QuizManager missing in Phase3Manager!");
        }
    }
}