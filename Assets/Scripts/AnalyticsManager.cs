using System.Collections;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class AnalyticsManager : MonoBehaviour
{
    public static AnalyticsManager Instance { get; private set; }

    [Header("Firebase Settings")]
    [Tooltip("Your Firebase Realtime Database URL")]
    public string firebaseDatabaseURL = "https://ardataset-586e9-default-rtdb.asia-southeast1.firebasedatabase.app/";

    private string currentParticipantID;
    private string currentMarker;
    private string sessionLanguage = "English";
    private float sessionStartTime;
    private string deviceId;

    // AR Time Tracking
    private float arTimerStart = 0f;
    private float arTotalTime = 0f;
    private bool arTimerRunning = false;

    // Quiz Time Tracking
    private float quizTimerStart = 0f;
    private float quizTotalTime = 0f;
    private bool quizTimerRunning = false;

    // Quiz Metrics
    private int totalQuizErrors = 0;
    private const int TOTAL_QUIZ_QUESTIONS = 4; // Static count
    private int totalRetries = 0;

    private bool sessionStarted = false;
    private bool sessionSubmitted = false;
    private string csvFilePath;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        deviceId = SystemInfo.deviceUniqueIdentifier;
        csvFilePath = Path.Combine(Application.persistentDataPath, "AR_TimeLesson_analytics.csv");

        CreateCSVIfNeeded();
        ResetSession();
    }

    private void Start()
    {
        FlushOfflineData();
    }

    public void StartMarkerSession(string markerName)
    {
        currentParticipantID = ParticipantManager.ParticipantID;
        currentMarker = markerName;
        sessionStartTime = Time.realtimeSinceStartup;

        arTotalTime = 0f;
        quizTotalTime = 0f;
        arTimerRunning = false;
        quizTimerRunning = false;

        totalQuizErrors = 0;
        totalRetries = 0;

        sessionStarted = true;
        sessionSubmitted = false;
    }

    public void SetLanguage(string language)
    {
        if (sessionSubmitted) ResetSession();
        sessionLanguage = language;
    }

    // ================= AR TRACKING TIME =================
    public void StartARTimer()
    {
        if (!sessionStarted || arTimerRunning) return;

        arTimerStart = Time.realtimeSinceStartup;
        arTimerRunning = true;
    }

    public void StopARTimer()
    {
        if (!arTimerRunning) return;

        float elapsed = Time.realtimeSinceStartup - arTimerStart;
        arTotalTime += elapsed;
        arTimerRunning = false;
    }

    // ================= QUIZ ATTEMPT TIME =================
    public void StartQuizTimer()
    {
        if (!sessionStarted || quizTimerRunning) return;

        quizTimerStart = Time.realtimeSinceStartup;
        quizTimerRunning = true;
    }

    public void StopQuizTimer()
    {
        if (!quizTimerRunning) return;

        quizTotalTime += (Time.realtimeSinceStartup - quizTimerStart);
        quizTimerRunning = false;
    }

    public void DiscardQuizTimer()
    {
        quizTimerRunning = false;
    }

    public void RecordQuizSuccess()
    {
        StopQuizTimer();
    }

    public void RecordQuizError()
    {
        totalQuizErrors++;
        DiscardQuizTimer();
    }

    public void RecordRetry()
    {
        totalRetries++;
        StartQuizTimer();
    }

    public void CompleteMarkerSession()
    {
        SubmitSession();
    }

    // ================= SUBMISSION =================
    public void SubmitSession(System.Action onComplete = null)
    {
        if (!sessionStarted || sessionSubmitted)
        {
            onComplete?.Invoke();
            return;
        }

        if (arTimerRunning) StopARTimer();
        if (quizTimerRunning) DiscardQuizTimer();

        sessionSubmitted = true;
        SaveToCSV();
        StartCoroutine(PostToFirebase(BuildJSON(), onComplete));
    }

    public void ResetSession()
    {
        currentParticipantID = "";
        currentMarker = "";
        sessionLanguage = "English";
        sessionStartTime = Time.realtimeSinceStartup;

        arTotalTime = 0f;
        quizTotalTime = 0f;
        arTimerRunning = false;
        quizTimerRunning = false;

        totalQuizErrors = 0;
        totalRetries = 0;
        sessionStarted = false;
        sessionSubmitted = false;
    }

    private string BuildJSON()
    {
        // Interaction Time = Total wall-clock elapsed time
        float interactionTime = Time.realtimeSinceStartup - sessionStartTime;

        // Session Duration = Sum of active AR tracking time + Successful Quiz attempts
        float sessionDuration = arTotalTime + quizTotalTime;

        float errorRate = (float)totalQuizErrors / TOTAL_QUIZ_QUESTIONS;
        string timestamp = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        return "{"
            + $"\"timestamp\":\"{timestamp}\","
            + $"\"participant_id\":\"{EscapeJSON(currentParticipantID)}\","
            + $"\"lesson_name\":\"Time Lesson\","
            + $"\"marker\":\"{EscapeJSON(currentMarker)}\","
            + $"\"device_id\":\"{EscapeJSON(deviceId)}\","
            + $"\"language\":\"{EscapeJSON(sessionLanguage)}\","
            + $"\"ar_time\":{arTotalTime:F1},"
            + $"\"quiz_time\":{quizTotalTime:F1},"
            + $"\"interaction_time\":{interactionTime:F1},"
            + $"\"quiz_errors\":{totalQuizErrors},"
            + $"\"quiz_total_questions\":{TOTAL_QUIZ_QUESTIONS},"
            + $"\"quiz_error_rate\":{errorRate:F2},"
            + $"\"session_duration\":{sessionDuration:F1},"
            + $"\"retry_count\":{totalRetries}"
            + "}";
    }

    private void SaveToCSV()
    {
        // Interaction Time = Total wall-clock elapsed time
        float interactionTime = Time.realtimeSinceStartup - sessionStartTime;

        // Session Duration = Sum of active AR tracking time + Successful Quiz attempts
        float sessionDuration = arTotalTime + quizTotalTime;

        float errorRate = (float)totalQuizErrors / TOTAL_QUIZ_QUESTIONS;
        string timestamp = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        string row = $"{EscapeCSV(timestamp)},{EscapeCSV(currentParticipantID)},{EscapeCSV(deviceId)},{EscapeCSV(currentMarker)},{EscapeCSV(sessionLanguage)},{arTotalTime:F1},{quizTotalTime:F1},{interactionTime:F1},{totalQuizErrors},{TOTAL_QUIZ_QUESTIONS},{errorRate:F2},{sessionDuration:F1},{totalRetries}\n";

        try { File.AppendAllText(csvFilePath, row); }
        catch (System.Exception ex) { Debug.LogError("[Analytics] CSV error: " + ex.Message); }
    }

    private void CreateCSVIfNeeded()
    {
        if (File.Exists(csvFilePath)) return;
        string header = "Timestamp,Participant ID,Device ID,Marker,Language,AR Time (s),Quiz Time (s),Interaction Time (s),Quiz Errors,Quiz Total Questions,Quiz Error Rate,Session Duration (s),Retry Count\n";
        File.WriteAllText(csvFilePath, header);
    }

    private void FlushOfflineData()
    {
        string cached = PlayerPrefs.GetString("TimeFirebaseOfflineCache", "");
        if (string.IsNullOrEmpty(cached)) return;

        string[] entries = cached.Split(new string[] { "|||" }, System.StringSplitOptions.RemoveEmptyEntries);
        PlayerPrefs.DeleteKey("TimeFirebaseOfflineCache");
        PlayerPrefs.Save();

        foreach (string entry in entries) StartCoroutine(PostToFirebase(entry));
    }

    private IEnumerator PostToFirebase(string json, System.Action onComplete = null)
    {
        if (string.IsNullOrEmpty(firebaseDatabaseURL) || firebaseDatabaseURL.Contains("https://ardataset-586e9-default-rtdb.asia-southeast1.firebasedatabase.app/"))
        {
            SaveFirebaseOffline(json);
            onComplete?.Invoke();
            yield break;
        }

        string url = firebaseDatabaseURL.TrimEnd('/') + "/sessions.json";
        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);

        using (UnityWebRequest request = new UnityWebRequest(url, "POST"))
        {
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.timeout = 10;

            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                SaveFirebaseOffline(json);
            }
        }
        onComplete?.Invoke();
    }

    private void SaveFirebaseOffline(string json)
    {
        string existing = PlayerPrefs.GetString("TimeFirebaseOfflineCache", "");
        if (!string.IsNullOrEmpty(existing)) existing += "|||";
        existing += json;
        PlayerPrefs.SetString("TimeFirebaseOfflineCache", existing);
        PlayerPrefs.Save();
    }

    private string EscapeCSV(string value) => string.IsNullOrEmpty(value) ? "" : (value.Contains(",") || value.Contains("\"") || value.Contains("\n")) ? $"\"{value.Replace("\"", "\"\"")}\"" : value;
    private string EscapeJSON(string value) => string.IsNullOrEmpty(value) ? "" : value.Replace("\\", "\\\\").Replace("\"", "\\\"");

    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus && sessionStarted && !sessionSubmitted) SubmitSession();
    }

    private void OnApplicationQuit()
    {
        if (sessionStarted && !sessionSubmitted) SubmitSession();
    }
}