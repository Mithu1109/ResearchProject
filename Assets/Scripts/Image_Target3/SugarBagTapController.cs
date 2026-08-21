using UnityEngine;
using UnityEngine.InputSystem;

public class SugarBagTapController : MonoBehaviour
{
    [Header("Phases")]
    public GameObject phase1;
    public GameObject phase2;

    [Header("Instruction UI")]
    public GameObject instructionText;

    private bool tapped = false;

    void Update()
    {
        // Mouse input (Editor testing)
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            DetectTap(Mouse.current.position.ReadValue());
        }

        // Touch input (Android / Quest / Mobile)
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
            if (hit.transform == transform && !tapped)
            {
                OnSugarBagTapped();
            }
        }
    }

    void OnSugarBagTapped()
    {
        tapped = true;

        // Hide instruction
        if (instructionText != null)
            instructionText.SetActive(false);

        // Switch phases
        if (phase1 != null)
            phase1.SetActive(false);

        if (phase2 != null)
            phase2.SetActive(true);

            WeightMarkerController controller = FindObjectOfType<WeightMarkerController>();

if (controller != null)
{
    controller.OnPhase2Activated();
}
    }
}