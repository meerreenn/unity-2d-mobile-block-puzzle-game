🎮 Unity 2D Mobile Block Puzzle Game

Built entirely in 1 day with the help of AI.

⸻

📌 Overview

This project demonstrates how someone with zero prior Unity or C# experience can build a complete mobile puzzle game in one single day using AI-assisted development.

The result is a smooth, fast-paced 2D block matching puzzle game featuring:
	•	🧱 5×7 adaptive grid
	•	💥 Rockets & Bomb power-ups
	•	⏱ Countdown timer + time bonuses
	•	💯 Score & High Score system
	•	📱 Mobile-friendly controls
	•	🎨 Clean and colorful UI
	•	🧠 Fully coded with C# (no visual scripting)

⸻

📸 Screenshots

🏁 Start Menu

<img width="921" height="2048" alt="image" src="https://github.com/user-attachments/assets/beda8c70-1840-4f9a-ac05-368d274eafa6" />




🎮 Gameplay

<img width="921" height="2048" alt="image" src="https://github.com/user-attachments/assets/e3e50ae3-5ce6-4c1a-b766-d81b704de930" />




🔚 Game Over

<img width="921" height="2048" alt="image" src="https://github.com/user-attachments/assets/c6885595-0c96-419e-9cc5-c86a2889a270" />




⸻

🎮 Game Features

🎨 Dynamic Background Feedback
-	The background color changes based on the remaining time:
-	Green → safe
-	Yellow → warning
-	Orange → Red → danger
-	Creates natural tension as the timer approaches zero.

⏱ Fast-Paced Timer System
-	Total time: 15 seconds
-	Time never stops — pure arcade pressure
-	Producing power-ups adds extra time:
-	🚀 Rocket → +3 seconds
-	💣 Bomb → +5 seconds
-	Extra time is only added once at creation, not when the power-up is activated.

💯 Scoring System
- Each destroyed block → 10 points
- Larger groups give significantly more points:
- 4-block match → +40 bonus + Rocket power-up
- 5+ block match → +60 bonus + Bomb power-up
- Skillful grouping creates a chain of more points → more time → longer runs.

💥 Power-Up Mechanics
- 🚀 Rocket Power-Up
  - Created by matching 4 blocks
  - Direction (horizontal/vertical) is automatically chosen based on group shape
  - Upon activation:
  - Destroys an entire row or column
  - Includes visual effects & camera shake
  - Grants +3 seconds when created
- 💣 Bomb Power-Up
  - Created by matching 5 or more blocks
  - Upon activation:
  - Destroys a 3×3 area around the bomb
  - Grants +5 seconds when created

🧲 Smart Gravity System
- Blocks above fall smoothly to fill empty spaces
- New blocks spawn from the top
- All transitions are animated for a polished experience

🔄 Fast Restart Loop
- When the timer reaches zero, the Game Over screen appears
- One tap instantly starts a new run
- Designed for addictive “just one more game” play sessions

📱 Mobile-Friendly Controls
- Fully optimized for mobile touch input
- One-tap interactions
- Ideal for portrait-mode casual gameplay

🧮 Adaptive 5×7 Grid System
- The grid is automatically centered on screen
- Adjusts spacing and block size dynamically
- Grid dimensions can be modified easily in the inspector

🎚 Smooth Visual Feedback
- Block selection → scale-up & highlight
- Destruction → fade + shrink animation
- Power-ups → particle effects + camera shake
- Background transitions → soft color lerp animations

🧠 High Replayability
- Constant countdown forces quick decision-making
- Power-ups become essential to survival
- High score is saved automatically using PlayerPrefs
- Perfect for arcade-style high-score chasers
  
⸻

🛠 How to Run

  1.	Clone the repository
      git clone https://github.com/meerreenn/unity-2d-mobile-block-puzzle-game.git
  2.	Open the project in Unity 2022.3+
  3.	Run StartScene and enjoy the game 🎉

  OR

  You can use APK Version from the documents above.

⸻

⭐ Acknowledgements

Created with the help of modern AI tools and a lot of curiosity.
Special thanks to AI assistants that helped debug, refactor, and design gameplay logic.
