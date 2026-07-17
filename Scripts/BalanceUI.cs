using TMPro;
using UnityEngine;

public class BalanceUI : MonoBehaviour
{
    [SerializeField] private TMP_Text balanceText;

    private void Start()
    {
        UpdateBalanceText();
    }

    private void Update()
    {
        UpdateBalanceText();
    }

    private void UpdateBalanceText()
    {
        int balance = PlayerPrefs.GetInt("Balance", 0);
        balanceText.text = "Balance: " + balance.ToString("N0") + " SAR";
    }
}