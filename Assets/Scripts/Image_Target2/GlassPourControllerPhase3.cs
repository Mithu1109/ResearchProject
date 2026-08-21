using UnityEngine;
using UnityEngine.InputSystem;

public class GlassPourControllerPhase3 : MonoBehaviour
{
    public GameObject juiceObject;

    public GameObject[] jarLayers;

    public Phase3Manager phase3Manager;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip pourSound;

    private bool isFilled = false;

    // Shared tracker for all 5 glasses
    private static int currentLayerIndex = 0;

    void Update()
    {
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            DetectTap(Mouse.current.position.ReadValue());
        }

        if (Touchscreen.current != null &&
            Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            DetectTap(Touchscreen.current.primaryTouch.position.ReadValue());
        }
    }

    void DetectTap(Vector2 screenPosition)
    {
        Ray ray = Camera.main.ScreenPointToRay(screenPosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            if (hit.transform == transform)
            {
                HandleTap();
            }
        }
    }

    void HandleTap()
    {
        if (isFilled)
            return;

             // Play sound
        if (audioSource != null && pourSound != null)
        {
            audioSource.PlayOneShot(pourSound);
        }


        // Fill this glass
        juiceObject.SetActive(true);
        isFilled = true;

        // Remove one juice layer from jar
        RemoveJarLayer();

        // Notify manager
        phase3Manager.GlassFilled();
    }

    void RemoveJarLayer()
    {
        if (jarLayers == null || jarLayers.Length == 0)
            return;

        // Only remove the 2 existing layers
        if (currentLayerIndex < jarLayers.Length)
        {
            jarLayers[currentLayerIndex].SetActive(false);
            currentLayerIndex++;
        }
    }

    // Reset static tracker when Phase 3 starts
    private void OnEnable()
    {
        currentLayerIndex = 0;
    }
}