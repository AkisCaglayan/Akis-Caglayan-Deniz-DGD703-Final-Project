# SuperMarket Hates You!

> A chaotic, fast-paced mobile survival game where you must grab your shopping list and escape a hostile supermarket before the store itself stops you.

Name: Akış Çağlayan Deniz · Student No: [240404044] · GitHub: AkisCaglayan  
Unity version: 6000.4.1f1  
Figma board: [https://www.figma.com/design/ssPhQta1L2Agf21G1NbKHZ/SuperMarket-Hates-You?node-id=0-1&t=1DgH8yALaGUP8EzN-1]  

---

## 1. Concept
*SuperMarket Hates You!* is a top-down hybrid-casual mobile game set inside a chaotic supermarket where everything—from rogue shopping carts to collapsing shelves and angry store hazards—is trying to stop you. The player navigates narrow aisles, collects all required items on their shopping list, and races to the checkout exit. The goal is to survive the chaos and escape the supermarket before losing all lives or running out of time.

## 2. Core Mechanic
- **The player:** Moves around the supermarket aisles using a virtual joystick (or WASD on PC), dodges hostile store hazards, and collects shopping items.
- **Win when:** All target items on the shopping list are collected and the player reaches the exit.
- **Lose when:** Player lives reach 0 or the shopping timer runs out.

## 3. Controls
| Key / Input | Action |
| :--- | :--- |
| Virtual Joystick / WASD | Move character |
| Tap UI Buttons | Navigate menus & trigger actions |
| Pause Button (`||`) / ESC | Pause / Resume game |

## 4. UI Vision
- **Feel:** Energetic, playful, and slightly chaotic—matching the vibe of a frantic supermarket rush with bold, punchy feedback on every tap.
- **Inspirations:**
  - *Trees Hate You*: Core chaotic survival tone and humorous hazard theme.
  - *Overcooked*: Energetic, high-contrast visual hierarchy and urgent timer/task presentation.
  - *Brawl Stars / Subway Surfers*: Chunky, thumb-friendly mobile buttons with strong outlines/shadows and clear portrait-mode HUD readability.
- **Player Clarity:** At a glance, the player can immediately see their remaining lives (top-left), collected item progress (top-center), and pause control (top-right), keeping the center of the screen clean for dodging hazards.

## 5. Style Guide
| Element | Details |
| :--- | :--- |
| **Font(s)** | Fredoka (Bold – titles & buttons), Inter (Medium – body & settings) |
| **Colours** | `#E63946` (Sale Red – Primary), `#FFB703` (Market Yellow – Secondary), `#1D222B` (Dark BG), `#2B3240` (Surface/Panel), `#F8F9FA` (Off-White Text) |
| **Button style** | Rounded rectangle (16px radius), solid drop shadow (Y: 6, Blur: 0), punch-scale feedback on click |
| **Reference resolution** | 1080 × 1920 (Portrait Mobile), Match 0.5 |

## 6. Project Structure
    Assets/
      Scenes/     Splash, MainMenu, Game
      Scripts/    MainMenuManager.cs, ButtonPunch.cs, TitleBreathe.cs
      Art/UI/     UI_Button_*, UI_Panel_*, UI_Icon_*
      Fonts/      Fredoka, Inter (TMP Font Assets)
      Prefabs/    Reusable UI buttons and panels
      Audio/      SFX and background music

- **Scenes in Build order:** `0 Splash` · `1 MainMenu` · `2 Game`
- **Naming:** PascalCase, no spaces, no Turkish characters (e.g., `UI_Button_Play.png`, `MainMenuManager.cs`, `SettingsPanel`)

## 7. Screen List
| # | Screen | What's on it | Goes to | Status |
| :--- | :--- | :--- | :--- | :--- |
| 1 | Splash | Game logo, loading bar | Main Menu (auto) | Wireframed |
| 2 | Main Menu | Animated Title, Play, Settings, Quit | Game, Settings | Done |
| 3 | Settings | Music slider, SFX slider, Vibration toggle, Close (`X`) | Main Menu / Pause | In Unity |
| 4 | Game HUD | Lives, Item Counter/Score, Virtual Joystick, Pause button | Pause, Game Over / Win | Wireframed |
| 5 | Pause | Paused title, Resume, Settings, Main Menu | Game, Settings, Main Menu | Wireframed |
| 6 | Game Over / Win | Result (Escaped / Caught), Time & Items summary, Retry, Main Menu | Game, Main Menu | Wireframed |

*Status: Planned / Wireframed / In Unity / Done*

## 8. Juice List
| # | Where | Effect | Trigger | DOTween | Status |
| :--- | :--- | :--- | :--- | :--- | :--- |
| 1 | Main Menu buttons | Punch scale | Click | `DOPunchScale` | Done |
| 2 | Game Title | Slow breathing loop | Scene start (loop) | `DOScale` + `Yoyo` | Done |
| 3 | Splash loading bar | Smooth fill, then punch | Scene start | `DOFillAmount`, `DOPunchScale` | Done |
| 4 | Item / Score text | Pop scale | Item collected | `DOPunchScale` | Planned |
| 5 | Game Over / Win panel | Scale in + fade | Game ends | `DOScale`, `DOFade` | Planned |

## 9. Playtest
- **Tester:** Classmate
- **What confused them:** The Settings panel controls (especially the Music toggle and Quality dropdown text) were a bit small to read at first glance, and in the Main Menu, the buttons lacked strong visual contrast against the background.
- **What they liked:** They really enjoyed the playful "SuperMarket Hates You!" theme, the bouncy DOTween button punch effects, and the smooth opening/closing animations of the panels.
- **What I changed after the test:** I enlarged the Settings panel labels and controls for better readability, updated the Splash and Main Menu backgrounds to match the cohesive dark-blue game palette, and styled the Main Menu buttons with vibrant card backgrounds and adjusted their spacing.

## 10. AI Use
- **Gameplay & Coding:** AI tools were used to assist with writing C# scripts and setting up the simple background mini-game mechanics so that the UI could be tested with real gameplay values.
- **UI/UX Design:** AI assistance in UI/UX was very minimal; the Figma board (moodboard, style guide, screen flow, wireframes), visual direction, button layouts, and overall user experience decisions were designed and adjusted manually.
- **Documentation:** AI was also used for English translation and proofreading of the README.
  
## 11. Credits & Licences
- **DOTween (HOTween v2)** by Demigiant – [Unity Asset Store](https://assetstore.unity.com/) (Standard Unity Asset Store EULA / Free)
- **Fredoka & Inter Fonts** – [Google Fonts](https://fonts.google.com/) (SIL Open Font License 1.1)
- **TextMeshPro** – Unity Technologies (Built-in Unity Package)
