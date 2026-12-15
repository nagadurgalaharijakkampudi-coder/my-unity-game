// BonusManager.cs
// Bonus Features - Free Spins & Wild Symbol Logic
// Author: Naga Durga Lahari Jakkampudi

using UnityEngine;
using UnityEngine.UI;

public class BonusManager : MonoBehaviour
{
    // Free Spins - 3x Diamond vasthe 3 Free Spins vasthayi
    public int freeSpins = 0;
    public Text bonusText;

    // Check if player got Bonus - SlotMachine nundi call avuthundi
    public void CheckBonus(int[] results)
    {
        // 3x Diamond = Symbol 5, 5, 5
        if (results[0] == 5 && results[1] == 5 && results[2] == 5)
        {
            // Bonus Trigger: 3 Free Spins add cheyyadam
            freeSpins += 3;
            bonusText.text = "BONUS! +3 FREE SPINS!";
            Debug.Log("Bonus Triggered! Free Spins: " + freeSpins);
        }
    }

    // Free Spin undha ledo check - Spin ki mundhu call cheyyali
    // Returns true ante ee spin ki Bet teeyakudadu (Free)
    public bool UseFreeSpin()
    {
        if (freeSpins > 0)
        {
            freeSpins--;
            if (bonusText != null)
            {
                bonusText.text = "FREE SPIN! Remaining: " + freeSpins;
            }
            return true;
        }
        return false;
    }

    // Wild Symbol Check - Seven (4) is Wild
    // 2 Sevens + Any 1 symbol = Small Win ga treat cheyyali
    public bool IsWildWin(int[] results)
    {
        int sevenCount = 0;
        for (int i = 0; i < results.Length; i++)
        {
            if (results[i] == 4) // 4 = Seven
            {
                sevenCount++;
            }
        }
        // 2 Sevens unte Wild Win
        return sevenCount == 2;
    }
}
