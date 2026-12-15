// Reel.cs
// Oka reel ela spin avvalo, ela aagalo chupinche script
// Prathi reel ki ee script attach cheyyali
// Author: Naga Durga Lahari Jakkampudi

using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Reel : MonoBehaviour
{
    // Reel lo chupinche symbols images - Unity lo drag cheyyali
    public Image[] symbolImages; // 3 images - Top, Middle, Bottom
    public Sprite[] allSymbols; // 6 symbols sprites - Cherry, Lemon, Bell, Bar, Seven, Diamond

    private bool isSpinning = false;

    // Reel ni spin cheyyadaniki - SlotMachine nundi call avuthundi
    // finalSymbol = Reel aagaka chupinchalsina final symbol index (0-5)
    public IEnumerator SpinReel(int finalSymbol, float spinTime)
    {
        isSpinning = true;
        float timer = 0f;

        // SpinTime varaku symbols ni fast ga marchuthu untam
        while (timer < spinTime)
        {
            // Random ga symbols chupistham - spinning effect kosam
            ShowRandomSymbols();
            timer += 0.1f;
            yield return new WaitForSeconds(0.1f);
        }

        // Spin aipoyaka final result chupinchadam
        ShowFinalSymbol(finalSymbol);
        isSpinning = false;
    }

    // Spinning time lo random symbols chupinche function
    void ShowRandomSymbols()
    {
        for (int i = 0; i < symbolImages.Length; i++)
        {
            int randomIndex = Random.Range(0, allSymbols.Length);
            symbolImages[i].sprite = allSymbols[randomIndex];
        }
    }

    // Final symbol ni middle lo petti, pakkana rendu random symbols pette function
    void ShowFinalSymbol(int finalSymbol)
    {
        // Middle lo final symbol
        symbolImages[1].sprite = allSymbols[finalSymbol];

        // Top & Bottom lo random symbols
        symbolImages[0].sprite = allSymbols[Random.Range(0, allSymbols.Length)];
        symbolImages[2].sprite = allSymbols[Random.Range(0, allSymbols.Length)];

        Debug.Log("Reel Stopped at: " + finalSymbol);
    }

    // Reel spinning lo undho ledo telusukovadaniki
    public bool IsSpinning()
    {
        return isSpinning;
    }
}
