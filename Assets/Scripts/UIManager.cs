using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header("English Panels")]
    public GameObject openingPanel;
    public GameObject languageSelectionPanel;
    public GameObject loginPanel;
    public GameObject dashboardPanel;

    [Header("Sinhala Panels")]
    public GameObject sinhalaLoginPanel;
    public GameObject sinhalaDashboardPanel;

    // Opening → Language Selection
    public void ShowLanguageSelection()
    {
        openingPanel.SetActive(false);
        languageSelectionPanel.SetActive(true);

        loginPanel.SetActive(false);
        dashboardPanel.SetActive(false);

        sinhalaLoginPanel.SetActive(false);
        sinhalaDashboardPanel.SetActive(false);
    }

    // =========================
    // ENGLISH FLOW
    // =========================

    // Language Selection → English Login
    public void ShowEnglishLogin()
    {
        languageSelectionPanel.SetActive(false);

        loginPanel.SetActive(true);

        dashboardPanel.SetActive(false);
        sinhalaLoginPanel.SetActive(false);
        sinhalaDashboardPanel.SetActive(false);
    }

    // English Login → English Dashboard
    public void ShowEnglishDashboard()
    {
        loginPanel.SetActive(false);

        dashboardPanel.SetActive(true);
    }

    // =========================
    // SINHALA FLOW
    // =========================

    // Language Selection → Sinhala Login
    public void ShowSinhalaLogin()
    {
        languageSelectionPanel.SetActive(false);

        sinhalaLoginPanel.SetActive(true);

        loginPanel.SetActive(false);
        dashboardPanel.SetActive(false);
        sinhalaDashboardPanel.SetActive(false);
    }

    // Sinhala Login → Sinhala Dashboard
    public void ShowSinhalaDashboard()
    {
        sinhalaLoginPanel.SetActive(false);

        sinhalaDashboardPanel.SetActive(true);
    }

   /* // Load AR Scene
    public void LoadARScene()
    {
        SceneManager.LoadScene("Marker_Scene");
    }*/

    // Load English AR Scene
public void LoadEnglishARScene()
{
    LanguageManager.selectedLanguage = "English";

    SceneManager.LoadScene("Marker_Scene");
}

// Load Sinhala AR Scene
public void LoadSinhalaARScene()
{
    LanguageManager.selectedLanguage = "Sinhala";

    SceneManager.LoadScene("Marker_Scene");
}

private void Start()
{
    if (LanguageManager.returnToDashboard)
    {
        // Reset the flag so future launches start normally
        LanguageManager.returnToDashboard = false;

        // Hide all panels
        openingPanel.SetActive(false);
        languageSelectionPanel.SetActive(false);
        loginPanel.SetActive(false);
        dashboardPanel.SetActive(false);
        sinhalaLoginPanel.SetActive(false);
        sinhalaDashboardPanel.SetActive(false);

        // Show the correct dashboard
        if (LanguageManager.selectedLanguage == "English")
        {
            dashboardPanel.SetActive(true);
        }
        else
        {
            sinhalaDashboardPanel.SetActive(true);
        }
    }
}
}