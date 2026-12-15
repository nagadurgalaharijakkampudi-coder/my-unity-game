// SlotMachine.cs
// Main controller for Slot Game - Handles Spin, Balance, Bet & Win Check
// Author: Naga Durga Lahari Jakkampudi

using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SlotMachine : MonoBehaviour
{
    // UI References - Unity lo drag chesi pettali
    public Text balanceText;
    public Text betText;
    public Text winText;
    public Button spinButton;

    // Game Settings
    public int balance = 1000; // Starting balance
    public int betAmount = 10; // Oka spin ki bet
    public int[] reelResults = new int[3]; // 3 reels result

    // Symbols: 0=Cherry, 1=Lemon, 2=Bell, 3=Bar, 4=Seven, 5=Diamond
    public string[] symbols = { "Cherry", "Lemon", "Bell", "Bar", "Seven", "Diamond" };

    private bool isSpinning = false;

    void Start()
    {
        UpdateUI();
        winText.text = "Good Luck! Press SPIN";
        spinButton.onClick.AddListener(Spin);
    }

    // SPIN button nokkinappudu run avuthundi
    public void Spin()
    {
        if (isSpinning) return;

        if (balance < betAmount)
        {
            winText.text = "Not Enough Balance!";
            return;
        }

        balance -= betAmount;
        UpdateUI();
        StartCoroutine(SpinReels());
    }

    // Reels ni okkoti okkoti aapi result chupinche function
    IEnumerator SpinReels()
    {
        isSpinning = true;
        spinButton.interactable = false;
        winText.text = "Spinning...";

        for (int i = 0; i < 3; i++)
        {
            yield return new WaitForSeconds(0.5f);
            reelResults[i] = Random.Range(0, symbols.Length);
            Debug.Log("Reel " + (i + 1) + ": " + symbols[reelResults[i]]);
        }

        CheckWin();
        isSpinning = false;
        spinButton.interactable = true;
    }

    // Win ayyindo ledo check chese function
    void CheckWin()
    {
        int winAmount = Paytable.GetWinAmount(reelResults, betAmount);

        if (winAmount > 0)
        {
            balance += winAmount;
            winText.text = "YOU WIN! +" + winAmount + " Coins!";
        }
        else
        {
            winText.text = "Try Again! " + symbols[reelResults[0]] + " | " + symbols[reelResults[1]] + " | " + symbols[reelResults[2]];
        }
        UpdateUI();
    }

    void UpdateUI()
    {
        balanceText.text = "Balance: " + balance;
        betText.text = "Bet: " + betAmount;
    }

    // Bet penchadaniki - + Button ki connect cheyyali
    public void IncreaseBet()
    {
        betAmount += 10;
        UpdateUI();
    }

    // Bet thagginchadaniki - - Button ki connect cheyyali
    public void DecreaseBet()
    {
        if (betAmount > 10)
        {
            betAmount -= 10;
            UpdateUI();
        }
    }
}
