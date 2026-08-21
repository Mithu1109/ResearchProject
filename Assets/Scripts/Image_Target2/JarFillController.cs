using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class JarFillController : MonoBehaviour
{
[Header("Water Layers")]
public GameObject[] waterLayers;

[Header("Audio")]
public AudioSource audioSource;

public AudioClip pourSound;
public AudioClip successSound;

[Header("Jar Full Voice")]
public AudioClip jarFullVoiceEnglish;
public AudioClip jarFullVoiceSinhala;

[Header("Quiz Voice")]
public AudioClip quizVoiceEnglish;
public AudioClip quizVoiceSinhala;

[Header("UI")]
public GameObject fullText;
public GameObject instructionText;

[Header("Materials")]
public Material normalMaterial;
public Material glowMaterial;

[Header("Managers")]
public QuizManager quizManager;
public MarkerUIController markerUIController;

private int currentFill = 0;

// =========================
// UPDATE
// =========================

void Update()
{
    // Mouse
    if (Mouse.current != null &&
        Mouse.current.leftButton.wasPressedThisFrame)
    {
        DetectTap(Mouse.current.position.ReadValue());
    }

    // Touch
    if (Touchscreen.current != null &&
        Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
    {
        DetectTap(Touchscreen.current.primaryTouch.position.ReadValue());
    }
}

// =========================
// DETECT TAP
// =========================

void DetectTap(Vector2 screenPosition)
{
    Ray ray = Camera.main.ScreenPointToRay(screenPosition);
    RaycastHit hit;

    if (Physics.Raycast(ray, out hit))
    {
        if (hit.transform.CompareTag("Glass"))
        {
            FillJar();
        }
    }
}

// =========================
// FILL JAR
// =========================

void FillJar()
{
    if (currentFill < waterLayers.Length)
    {
        // Show water layer
        waterLayers[currentFill].SetActive(true);

        // Pour sound
        audioSource.PlayOneShot(pourSound);

        currentFill++;

        // Final fill
        if (currentFill == waterLayers.Length)
        {
            StartCoroutine(JarFullSequence());
        }
    }
}

// =========================
// JAR FULL SEQUENCE
// =========================

IEnumerator JarFullSequence()
{
    // Wait after final fill
    yield return new WaitForSeconds(1f);

    // Show effects
    JarFullEffects();

    // Keep text visible briefly
    yield return new WaitForSeconds(1.5f);

    // Hide full text
    fullText.SetActive(false);

    markerUIController.activityFinished = true;

    // Show quiz
    quizManager.ShowQuiz();

    // Play quiz voice
    PlayLanguageVoice(quizVoiceEnglish, quizVoiceSinhala);
}

// =========================
// JAR FULL EFFECTS
// =========================

void JarFullEffects()
{
    // Hide instruction
    instructionText.SetActive(false);

    // Show full text
    fullText.SetActive(true);

    // Success sound
    audioSource.PlayOneShot(successSound);

    // Jar full voice
    PlayLanguageVoice(jarFullVoiceEnglish, jarFullVoiceSinhala);

    // Glow water layers
    foreach (GameObject layer in waterLayers)
    {
        Renderer rend = layer.GetComponent<Renderer>();

        if (rend != null)
        {
            rend.material = glowMaterial;
        }
    }
}

// =========================
// PLAY LANGUAGE VOICE
// =========================

void PlayLanguageVoice(AudioClip englishClip, AudioClip sinhalaClip)
{
    audioSource.Stop();

    if (LanguageManager.selectedLanguage == "Sinhala")
    {
        audioSource.clip = sinhalaClip;
    }
    else
    {
        audioSource.clip = englishClip;
    }

    audioSource.Play();
}
}