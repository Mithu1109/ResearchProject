using UnityEngine;
using Vuforia;
using System.Collections;

public class ClockMarkerUIController : MonoBehaviour
{
    [Header("Quiz Manager")]
    public ClockQuizManager quizManager;

    [Header("Activity State")]
    public bool activityFinished = false;

    private bool quizStarted = false;

    private ObserverBehaviour observerBehaviour;

    void Start()
    {
        observerBehaviour = GetComponent<ObserverBehaviour>();

        if (observerBehaviour != null)
        {
            observerBehaviour.OnTargetStatusChanged += OnTargetStatusChanged;
        }
    }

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
            if (!quizStarted)
            {
                quizStarted = true;
                StartCoroutine(StartQuizAfterDelay());
            }
        }
    }

    IEnumerator StartQuizAfterDelay()
    {
        yield return new WaitForSeconds(1f);

        if (quizManager != null)
        {
            quizManager.StartQuiz();
        }
        else
        {
            Debug.LogError("ClockQuizManager is NOT assigned in Inspector!");
        }
    }

    private void OnDestroy()
    {
        if (observerBehaviour != null)
        {
            observerBehaviour.OnTargetStatusChanged -= OnTargetStatusChanged;
        }
    }
}