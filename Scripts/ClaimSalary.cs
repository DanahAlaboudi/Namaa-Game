using TMPro;
using UnityEngine;

public class ClaimSalary : MonoBehaviour
{
    [SerializeField] private GameObject interactionMessage;
    [SerializeField] private TMP_Text interactionText;
    [SerializeField] private int salaryAmount = 6000;

    private bool playerInside;

    private void Start()
    {
        interactionMessage.SetActive(false);
    }

    private void Update()
    {
        if (!playerInside || !Input.GetKeyDown(KeyCode.E))
            return;

        bool checkedIn = PlayerPrefs.GetInt("CheckedIn", 0) == 1;
        bool salaryClaimed = PlayerPrefs.GetInt("SalaryClaimed", 0) == 1;

        if (!checkedIn)
        {
            interactionText.text = "Check in at work first";
            return;
        }

        if (salaryClaimed)
        {
            interactionText.text = "Salary already claimed";
            return;
        }

        int currentBalance = PlayerPrefs.GetInt("Balance", 0);
        currentBalance += salaryAmount;

        PlayerPrefs.SetInt("Balance", currentBalance);
        PlayerPrefs.SetInt("SalaryClaimed", 1);
        PlayerPrefs.Save();

        interactionText.text = "Salary deposited: +6,000 SAR";
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInside = true;
        interactionMessage.SetActive(true);

        bool checkedIn = PlayerPrefs.GetInt("CheckedIn", 0) == 1;

        if (checkedIn)
            interactionText.text = "Press E to claim salary";
        else
            interactionText.text = "Check in at work first";
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInside = false;
        interactionMessage.SetActive(false);
    }
}