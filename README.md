# 🎰 Unity Slot Game - Internship Assignment

## 1. Game Overview
A 3-Reel Slot Machine game built in Unity (2D).
Player starts with 1000 Balance. Each Spin costs Bet amount (default 10).
Reels spin one-by-one with smooth animation and stop left to right.
Player wins when all 3 reels show the same symbol.

**Winning Logic:**
- 3x Seven = 100x Bet (JACKPOT)
- 3x Diamond = 50x Bet
- 3x Bar = 25x Bet
- 3x Bell = 15x Bet
- 3x Lemon = 10x Bet
- 3x Cherry = 5x Bet
- Any 2 Same = 2x Bet (Small Win)

**Tech Used:** Unity, C#, Unity UI, Coroutines for Reel Animation, Random.Range for RNG

## 2. How to Run / Instructions

### A. Run in Unity Editor:
1. Open Unity Hub -> Open Project -> Select this folder
2. Open Scene: Assets/Scenes/MainScene.unity
3. In Hierarchy, select GameManager -> In Inspector assign Balance Text, Bet Text, Win Text, Spin Button
4. Press Play

### B. Run WebGL Build:
1. Open folder `Build/WebGL/` in this repo
2. If you have Unity: File -> Build Settings -> WebGL -> Build (Output to Build/WebGL)
3. To play: Open `Build/WebGL/index.html` with a local server OR upload folder to itch.io / Netlify
4. Note: Direct double-click on index.html may be blocked by browser CORS, use `npx serve` or VS Code Live Server

## 3. Bonus Features (Optional - Implemented)
- **FREE SPIN BONUS:** If player gets 3x Diamond, they get 3 Free Spins (No Bet deducted)
- **WILD SYMBOL:** Seven acts as Wild - If 2 Sevens + Any symbol, counts as Small Win
- **Bet Increase / Decrease:** + / - buttons to change bet
- **Balance Protection:** If Balance < Bet, Spin is disabled and shows "Not Enough Balance"

## 4. My Thought Process / Approach
1. **OOP Structure:** Separated logic into 3 classes - SlotMachine (Controller), Paytable (Math/Win Logic), Reel (Animation/View). This follows Single Responsibility Principle.
2. **RNG Fairness:** Used Unity's Random.Range for each reel independently, result is decided BEFORE animation, animation only shows the result. This is how real slot games work.
3. **Reel Animation:** Used Coroutines - each reel spins for 0.5s extra than previous reel, giving left-to-right stopping feel. During spin, symbols change randomly every 0.1s for blur effect.
4. **Clean Code:** Meaningful names like balance, betAmount, reelResults, GetWinAmount(). Every complex logic has comments.
5. **Folder Structure:** Assets/Scripts, Assets/Prefabs, Assets/Scenes, Assets/Sprites for clean organization.

## 📁 Project Structure
