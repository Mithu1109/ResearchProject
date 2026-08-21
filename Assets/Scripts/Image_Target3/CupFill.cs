using UnityEngine;
using UnityEngine.InputSystem;

public class CupFill : MonoBehaviour
{
    [Header("Fill Object")]
    public GameObject icing;

    [Header("Audio")]
    public AudioSource voiceSource;

    public AudioClip fillEnglish;
    public AudioClip fillSinhala;

    public WeightQuizManager quizManager;

    private bool filled = false;

    void Start()
    {
        if (icing != null)
            icing.SetActive(false);
    }

    void Update()
    {
        // Mouse input (Editor)
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            DetectTap(Mouse.current.position.ReadValue());
        }

        // Touch input (Android)
        if (Touchscreen.current != null &&
            Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            DetectTap(Touchscreen.current.primaryTouch.position.ReadValue());
        }
    }

    void DetectTap(Vector2 screenPosition)
    {
        Ray ray = Camera.main.ScreenPointToRay(screenPosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            if (hit.transform == transform && !filled)
            {
                FillCup();
            }
        }
    }

   void FillCup()
{
    filled = true;

    if (icing != null)
        icing.SetActive(true);

    PlayFillVoice();

    if (quizManager != null)
    {
        quizManager.CupFilled();
    }
}

void PlayFillVoice()
{
    if (voiceSource == null)
        return;

    voiceSource.Stop();

    if (LanguageManager.selectedLanguage == "Sinhala")
        voiceSource.clip = fillSinhala;
    else
        voiceSource.clip = fillEnglish;

    voiceSource.Play();
}
}