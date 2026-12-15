// Paytable.cs
// Win amount ni calculate chese script
// SlotMachine.cs ee script ni use cheskuntundi
// Author: Naga Durga Lahari Jakkampudi

using UnityEngine;

public static class Paytable
{
    // reelResults = 3 reels lo vachina symbols (0 to 5)
    // betAmount = player pettina bet
    // Returns: Win ayina amount, lekapothe 0

    public static int GetWinAmount(int[] results, int betAmount)
    {
        // Symbols:
        // 0 = Cherry, 1 = Lemon, 2 = Bell
        // 3 = Bar, 4 = Seven, 5 = Diamond

        // CASE 1: Moodu okate symbol vasthe - JACKPOT / BIG WIN
        if (results[0] == results[1] && results[1] == results[2])
        {
            int symbol = results[0];

            // Seven - Highest Win - 100x Bet
            if (symbol == 4)
            {
                Debug.Log("JACKPOT! 3x Seven!");
                return betAmount * 100;
            }
            // Diamond - 50x Bet
            else if (symbol == 5)
            {
                Debug.Log("Big Win! 3x Diamond!");
                return betAmount * 50;
            }
            // Bar - 25x Bet
            else if (symbol == 3)
            {
                return betAmount * 25;
            }
            // Bell - 15x Bet
            else if (symbol == 2)
            {
                return betAmount * 15;
            }
            // Lemon - 10x Bet
            else if (symbol == 1)
            {
                return betAmount * 10;
            }
            // Cherry - 5x Bet
            else if (symbol == 0)
            {
                return betAmount * 5;
            }
        }

        // CASE 2: Edaina rendu okate symbol vasthe - Small Win - 2x Bet
        if (results[0] == results[1] || results[1] == results[2] || results[0] == results[2])
        {
            Debug.Log("Small Win! 2 Symbols Matched!");
            return betAmount * 2;
        }

        // CASE 3: Emi match avvakapothe - No Win
        return 0;
    }
}
