using TMPro;
using UnityEngine;

public class WorkCheckIn : MonoBehaviour
{
    [SerializeField] private GameObject interactionMessage;
    [SerializeField] private TMP_Text interactionText;

    private bool playerInside;

    private void Start()
    {
        PlayerPrefs.SetInt("CheckedIn", 0);
        PlayerPrefs.Save();

        interactionMessage.SetActive(false);
    }

    private void Update()
    {
        if (playerInside && Input.GetKeyDown(KeyCode.E))
        {
            PlayerPrefs.SetInt("CheckedIn", 1);
            PlayerPrefs.Save();

            interactionText.text = "Attendance registered successfully";
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInside = true;
        interactionMessage.SetActive(true);

        if (PlayerPrefs.GetInt("CheckedIn", 0) == 1)
            interactionText.text = "Attendance already registered";
        else
            interactionText.text = "Press E to check in";
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInside = false;
        interactionMessage.SetActive(false);
    }
}