using UnityEngine;

public class Phase2Manager : MonoBehaviour
{
    [Header("References")]
    public QuizManager quizManager; // Drag your QuizManager object here in the Inspector

    [Header("UI")]
    public GameObject instructionText;

    private int filledGlassCount = 0;

    public void GlassFilled()
    {
        filledGlassCount++;

        if (filledGlassCount >= 2)
        {
            StartQuizPhase2();
        }
    }

    void StartQuizPhase2()
    {
        // Hide instruction
        instructionText.SetActive(false);

        // Tell the QuizManager to show Quiz 2 and update its internal index
        if (quizManager != null)
        {
            quizManager.ShowQuiz2();
        }
        else
        {
            Debug.LogError("QuizManager reference is missing on Phase2Manager!");
        }
    }
}