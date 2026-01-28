# Game Design Document: Merge Fusion (Emoji Merge)

## 1. Game Overview
**Merge Fusion** is a casual puzzle game inspired by the "Suika Game" (Watermelon Game) mechanics. Players drop various emojis into a container. When two emojis of the same type touch, they merge into a larger, next-level emoji. The goal is to accumulate the highest score and use power-ups strategically to keep the container from overflowing.

## 2. Core Mechanics
- **Dropping**: Players control a spawner at the top of the screen. Tapping/Clicking drops the current emoji.
- **Merging**: Two identical emojis merge upon contact, creating the next emoji in the evolution chain.
- **Evolution Chain**: 
  1. Grinning
  2. Smile
  3. Slightly Smiling Face
  4. Sweat Smile
  5. Yum
  6. Heart Eyes
  7. Innocent
  8. Joy
  9. Sleeping
  10. Cold Face
  11. Exploding Head
  12. Rage
  13. Alien
  14. Clown Face
  15. Skull
- **Power-ups**:
  - **Hammer**: Allows the player to destroy a selected emoji.
    - Acquired via Rewarded Ads.
    - Stacks (watch multiple ads to get more).
    - Activation: Tap Hammer icon, then tap the emoji to destroy.
    - Animation: Hammer appears, smashes emoji with scale/shake effects.
- **Physics**: Emojis have circular colliders and physics properties (gravity, bounciness).
- **Game Over**: If any emoji stays above the "Deadline" for more than a few seconds, the game ends.

## 3. UI Design (UI Toolkit)
The game uses Unity's **UI Toolkit** for a modern, responsive interface.
- **Main Menu**: Title, Play button, Settings button, High Score display.
- **Game Screen**: 
  - Score display (top left).
  - Next emoji preview (top right).
  - Pause button.
  - Ad banner (bottom).
- **Settings**: Music and SFX volume toggles.
- **Game Over**: Final Score, Best Score, Restart button, Home button.

## 4. Visuals & Animations (LeanTween)
- **UI Transitions**: Screens fade or slide in/out smoothly.
- **Merge Effect**: Emojis "pop" or scale up briefly when merging.
- **Spawn Animation**: Emojis scale up from zero when entering the spawner.
- **Game Over**: Screen shake and red overlay effects.

## 5. Monetization (AdMob)
- **Banner Ads**: Displayed at the bottom of the screen in Main Menu, Game, and Game Over.
- **Interstitial Ads**: Displayed when the game is over, before showing the Game Over screen.
- **Rewarded Ads**: Used to earn **Hammers**.
  - One ad = One hammer.
  - Players can watch multiple ads to gather multiple hammers.

## 6. Audio
- **Background Music**: Relaxing loop.
- **SFX**: Merge sound, Drop sound, Game Over sound, Click sounds.

## 7. Technical Stack
- **Engine**: Unity 2022.3.62f3
- **Renderer**: Universal Render Pipeline (URP)
- **UI**: UI Toolkit (UXML/USS)
- **Animation**: LeanTween
- **Ads**: Google Mobile Ads (AdMob)
- **Controls**: Mouse / Touch input
