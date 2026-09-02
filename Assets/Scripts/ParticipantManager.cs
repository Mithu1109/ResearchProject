using UnityEngine;
using TMPro;

public class ParticipantManager : MonoBehaviour
{
    public TMP_InputField participantIDInput;

    public static string ParticipantID { get; private set; }

    public void SaveParticipantID()
    {
        string id = participantIDInput.text.Trim();

        if (string.IsNullOrEmpty(id))
        {
            Debug.LogWarning("Participant ID cannot be empty.");
            return;
        }

        ParticipantID = id;

        Debug.Log("Participant ID saved: " + ParticipantID);
    }
}