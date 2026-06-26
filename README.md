# PONG GAME
### Documentation & Technical Reflection
*Vectormathematics School Project by Sara Fritzon*

> A documentation of design decisions, implementation details, debugging methodology and mathematical foundations by a 5 month student.

---

## Table of Contents

1. [Project Overview](#1-project-overview)
2. [Architecture & Design Decisions](#2-architecture--design-decisions)
3. [DLL Integration via P/Invoke](#3-dll-integration-via-pinvoke)
4. [Vector Functions](#4-vector-functions--deep-analysis)
5. [Game Systems](#5-game-systems--implementation-analysis)
6. [Bugs Encountered](#6-bugs-encountered--root-cause-analysis)
7. [Why Vectors and Matrices Matter in Game Development](#7-why-vectors-and-matrices-matter-in-game-development)
8. [Course Reflection](#8-technical-reflection)

---

## 1. Project Overview

This document provides a reflection on the development of my Pong game built in Unity using a custom C++ Vector Mathematics DLL. The project was designed with set requirements: all vector and mathematical operations had to be routed through the DLL rather than Unity's built-in Vector library. This requirement became a fun, but complicated exercise in understanding the mathematics that underpin every modern game engine. 
Understanding this level of math might now come easy to everyone and extra studying was needed to understand the basics.

The project was built across two layers. The lower layer is a C++ DLL exposing `Vec2` and `Vec3` structs alongside a comprehensive set of vector operations compiled for Windows. The upper layer is a collection of C# MonoBehaviour scripts running inside Unity that was the bridge into the DLL, using the mathematical results to drive gameplay logic. The entire UI was also constructed via code in C# with no build in Unity UI used, only empty GameObjects.

> **Project Requirements**
> 1. All vector math must use the custom VectorMathematics DLL we students have created — no Unity Vector2 or Vector3 types in gameplay code
> 2. Game object logic written in C#
> 3. UI constructed entirely in code at runtime
> 4. Retro arcade aesthetic using Press Start 2P font and a consistent color palette
> 5. Full game loop: main menu, gameplay, pause, win state, save and load

---

## 2. Architecture & Design Decisions

An architectural decision was to apply the single responsibility principle rigorously. Every script should have one clearly defined job and was not permitted to reach into another script's domain directly. Communication between scripts happens through C# events (Action delegates), singleton Instance references and method calls.

This made debugging much easier. When a bug appeared in the ball movement, the search space was limited to `BallController` and the DLL. When scoring broke, only `ScoreManager` needed to be examined.

### 2.1 Script Inventory

| Script | Responsibility | Key Methods |
|--------|---------------|-------------|
| `LeftPaddleController` | Left paddle movement via W and S keys using Vector2Add and Vector2Scale from DLL | `Movement()`, `Update()` |
| `RightPaddleController` | Right paddle movement via arrow keys using same DLL operations | `Movement()`, `Update()` |
| `BallController` | Ball movement, boundary detection, paddle collision, speed management via Vector2Reflect and Vector2Lerp | `MoveBall()`, `CheckTopBottomBoundary()`, `CheckSinglePaddle()`, `CheckLeftRightBoundary()`, `ResetBall()` |
| `ScoreManager` | Singleton. Score tracking, win condition, save/load via JSON, event broadcasting | `AddPoint()`, `ResetScores()`, `SaveScores()`, `LoadScores()`, `HasSaveFile()`, `DeleteSave()` |
| `ScoreUI` | Builds and updates in-game score display, player names, dashed centre line and win overlay entirely in code | `BuildCanvas()`, `UpdateScoreDisplay()`, `ShowWinMessage()`, `HideWinMessage()` |
| `ResetManager` | Listens for R key, resets all game state including scores, ball, UI and audio | `ResetGame()` |
| `MainMenuManager` | Builds main menu with keyboard navigation, Start, Continue and Quit options | `BuildMainMenu()`, `ShowMainMenu()`, `HideMainMenu()`, `UpdateSelection()`, `ConfirmSelection()` |
| `PauseMenuManager` | Escape key pause with Resume, Restart and Quit & Save options with keyboard navigation | `BuildPauseMenu()`, `ShowPauseMenu()`, `HidePauseMenu()` |
| `AudioManager` | Singleton. Menu music, game music, volume ducking on pause, SFX for paddle hits, bounces and out of bounds | `PlayMenuMusic()`, `PlayGameMusic()`, `PauseGameMusic()`, `ResumeGameMusic()`, `StopGameMusic()`, `PlayLeftPaddleHit()`, `PlayRightPaddleHit()`, `PlayBallBounce()`, `PlayBallOutOfBounds()` |
| `FontManager` | Static helper that loads Press Start 2P from Resources folder with LegacyRuntime fallback | `RetroFont` property |

### 2.2 Communication Patterns

Three distinct communication patterns are used throughout the project:

**C# Events (Action delegates)** — used for score changes and win conditions. `ScoreManager` does not need to know about UI, ball or paddles. Any script can subscribe without `ScoreManager` knowing it exists.

```csharp
ScoreManager.Instance.OnScoreChanged += UpdateScoreDisplay;
ScoreManager.Instance.OnGameWon      += ShowWinMessage;
ScoreManager.Instance.OnScoreChanged += OnScoreChanged;
```

**Singleton Instance with null conditional** — used for `AudioManager` and `ScoreManager` calls. The `?.` operator prevents crashes if a singleton is missing from the scene.

```csharp
AudioManager.Instance?.PlayBallBounce();
ScoreManager.Instance?.AddPoint(true);
ScoreManager.Instance?.HasSaveFile() ?? false
```

**FindObjectOfType in Start()** — used for `ResetManager` and `PauseMenuManager` finding the ball, score and UI. Avoids Inspector drag-and-drop setup.

```csharp
_ball         = FindObjectOfType<BallController>();
_scoreManager = ScoreManager.Instance;
_scoreUI      = FindObjectOfType<ScoreUI>();
```

---

## 3. DLL Integration via P/Invoke

### 3.1 What P/Invoke Is

P/Invoke (Platform Invocation Services) is the mechanism by which C# managed code calls functions in C++ DLLs. It is the same mechanism Unity itself uses internally to call into its native C++ engine from C# scripts.

The critical requirement is that the memory layout of any struct passed across the boundary must be identical on both sides. The `StructLayout(LayoutKind.Sequential)` tells the runtime to lay out fields in declared order with no padding, matching the C++ struct layout exactly.

```csharp
// C++ side — exported from DLL
struct Vec2 { float x; float y; };
extern "C" __declspec(dllexport) Vec2 Vector2Add(Vec2 a, Vec2 b);

// C# side — P/Invoke bridge
[StructLayout(LayoutKind.Sequential)]
private struct Vec2 { public float x, y; }

[DllImport("VectorMathematics")]
private static extern Vec2 Vector2Add(Vec2 a, Vec2 b);

// Usage — no Unity Vector2 involved
Vec2 newPos = Vector2Add(currentPos, deltaMove);
```

### 3.2 Why Each Script Declares Its Own Vec2

Rather than sharing a single Vec2 struct across all scripts, each script declares its own private Vec2. This keeps each script self-contained and prevents a change to a shared struct from cascading across the codebase.

### 3.3 The DLL Magnitude Bug — Root Cause Analysis

The most consequential bug in the entire project was discovered in the `Vector2Magnitude` function.

```cpp
// WRONG — original implementation
// Multiplies each component by 2 instead of squaring
// Missing sqrt entirely
extern "C" float Vector2Magnitude(Vec2 v)
{
    return { v.x * 2 + v.y * 2 };  // Returns 2(x+y), not sqrt(x^2 + y^2)
}

// CORRECT — fixed implementation
extern "C" float Vector2Magnitude(Vec2 v)
{
    return sqrt(v.x * v.x + v.y * v.y);
}
```

Failures this caused:

1. `Vector2Magnitude` returned wrong values for all inputs
2. `Vector2Normalize` divides each component by the magnitude with a wrong magnitude, normalised vector components were far outside the -1 to 1 range
3. After each bounce, `_direction` was normalised using the broken function and direction values changed to values like 4.8 and -4.3
4. `Vector2Reflect` uses the normalised direction internally with broken normalisation and reflected directions were completely wrong
5. The ball appeared to bounce but immediately flew off screen or got stuck at a boundary

The fix was to change in the C++ source, rebuild the DLL and replacing the file in `Assets/Plugins/`. The same bug existed in `Vector3Magnitude` and was also fixed.

---

## 4. Vector Functions

| Function | Mathematical Definition | Used In | Why It Matters |
|----------|------------------------|---------|----------------|
| `Vector2Add` | result = (a.x + b.x, a.y + b.y) | Ball and paddle movement every frame | Fundamental position update |
| `Vector2Scale` | result = (v.x * k, v.y * k) | Speed application and delta time scaling | Enables frame-rate-independent movement |
| `Vector2Normalize` | result = v / \|v\| | After every reflect or lerp operation | Keeps direction vectors as unit vectors |
| `Vector2Reflect` | result = v - 2(v·n)n | Wall and paddle bouncing | Physically correct bounce calculation |
| `Vector2Lerp` | result = a + (b - a) * t | Smooth speed increase on paddle hit | Interpolates speed gradually |
| `Vector2Magnitude` | result = sqrt(x² + y²) | Inside Normalize internally | Foundation of all length and direction calculations |

---

## 5. Game Systems

### 5. Score System

`ScoreManager` has two C# Action events: `OnScoreChanged` and `OnGameWon`. Any script that cares about scores subscribes in `Start()` and unsubscribes in `OnDestroy()` to prevent memory leaks.

```csharp
// ScoreManager — event declarations
public System.Action<int, int> OnScoreChanged;
public System.Action<string>   OnGameWon;

// Subscribes in Start, unsubscribes in OnDestroy
void Start()
{
    ScoreManager.Instance.OnScoreChanged += UpdateScoreDisplay;
    ScoreManager.Instance.OnGameWon      += ShowWinMessage;
}
void OnDestroy()
{
    ScoreManager.Instance.OnScoreChanged -= UpdateScoreDisplay;
    ScoreManager.Instance.OnGameWon      -= ShowWinMessage;
}
```

The `IsGameOver` blocks further scoring after a win. `Time.timeScale = 0` freezes all Update calls and physics while leaving UI and input functioning.

### 5.1 Save and Load System

Game state is saved to a JSON file using Unity's `JsonUtility` and `System.IO`. The save file path uses `Application.persistentDataPath` for cross-platform compatibility. This was a feature I had not worked on before, it was exciting to try it.

```csharp
[System.Serializable]
private class SaveData
{
    public int leftScore;
    public int rightScore;
}

public void SaveScores()
{
    SaveData data = new SaveData { leftScore = LeftScore, rightScore = RightScore };
    string json   = JsonUtility.ToJson(data);
    File.WriteAllText(_savePath, json);
}

public bool LoadScores()
{
    if (!File.Exists(_savePath)) return false;
    string json   = File.ReadAllText(_savePath);
    SaveData data = JsonUtility.FromJson<SaveData>(json);
    LeftScore  = data.leftScore;
    RightScore = data.rightScore;
    OnScoreChanged?.Invoke(LeftScore, RightScore);
    return true;
}
```

### 5.2 Audio System

The `AudioManager` uses two separate `AudioSource` components: one for background music and one for sound effects. `PlayOneShot` is used for SFX to allow SFX and music to play at the same time.

```csharp
void Awake()
{
    // Music source: loops, volume controlled for audio ducking
    audioSource             = gameObject.AddComponent<AudioSource>();
    audioSource.loop        = true;
    audioSource.playOnAwake = false;

    // SFX source: no loop, plays short clips
    _sfxSource             = gameObject.AddComponent<AudioSource>();
    _sfxSource.loop        = false;
    _sfxSource.playOnAwake = false;
}

public void PlayLeftPaddleHit()
{
    _sfxSource.PlayOneShot(leftPaddleHit);
}
```

### 5.3 Designing the UI in Code

Every UI design is built at runtime in C# with no UnityUI canvas setup. A `CreateText` helper ensures consistent font, color and overflow settings. The `Press Start 2P` retro pixel font is loaded from the Resources folder with a `LegacyRuntime.ttf` fallback font in case it would not work.

### 5.4 Keyboard Navigation System

Both menus use array-based keyboard navigation. A `selectedIndex` integer tracks the highlighted option. Up and Down arrows are used to navigate the menu with the selected `> OPTION <` shown in yellow. The Continue option is automatically skipped if there is no saved file.

---

## 6. Bugs Encountered

| Bug | Root Cause | Fix Applied | Lesson |
|-----|-----------|-------------|--------|
| DLL Magnitude Formula | `v.x * 2 + v.y * 2` instead of `sqrt(x²+y²)`. Missing sqrt and wrong squaring. | Corrected formula in both `Vector2Magnitude` and `Vector3Magnitude`. Rebuilt DLL. | One wrong formula in a foundational function cascades failures through every function that depends on it. |
| Inverted Update Logic | `isWaiting` and `isMoving` conditions were inverted in `BallController.Update()`. | Corrected `if (!isWaiting)` to `if (isWaiting)` and `if (isMoving)` to `if (!isMoving)`. | Boolean condition bugs look almost correct at a glance. Step-by-step debug logging identifies them reliably. |
| S Key Not Registering | Two separate `if` statements allowed W to set `inputY` without S being able to override it. | Changed second check from `if` to `else if`. | Input checks for opposing directions should always use `else if` to ensure mutual exclusion. |
| Paddle Clamped at Top | Default `topBoundary` of 4.0 matched the paddle spawn Y position exactly. | Adjusted boundary values in Inspector to match camera orthographic size minus half paddle height. | Default inspector values must match the actual scene setup. |
| Score Not Stopping at 5 | Missing `IsGameOver` flag. `AddPoint` kept executing after win condition was met. | Added `IsGameOver` bool. `if (IsGameOver) return` at top of `AddPoint`. `Time.timeScale = 0` on win. | Win conditions must block further state changes immediately. |
| Arial Font Deprecated | `Arial.ttf` removed as a built-in resource in Unity 6. | Replaced with `LegacyRuntime.ttf` throughout all UI scripts. | Built-in resource names are version-specific. Always test on the target Unity version. |
| Audio Not Playing | `PlayMenuMusic()` had its condition inverted. `PlayGameMusic()` was missing `audioSource.Play()`. Coroutines blocked by `Time.timeScale = 0`. | Fixed inverted condition, added missing `Play()` call, moved `PlayMenuMusic()` to `AudioManager.Start()`. | Missing method calls and inverted conditions are easy to introduce when refactoring. |
| Redundant Bool | Both `_gameOver` and `IsGameOver` existed doing identical work after a refactor. | Removed `_gameOver` entirely and replaced all references with `IsGameOver`. | After refactoring, review the full script for redundant state. |

---

## 7. Why Vectors and Matrices Matter in Game Development

Vectors and matrices are not abstractions layered on top of game development as they are the foundation on which every system in every game engine is built. Rendering, physics simulation, animation, AI pathfinding, audio spatialization, collision detection, camera systems and input handling all express their core logic in terms of vectors and matrices. It is obvious that it matters to learn the basics and backends of how engines and games work. It also makes you feel very cool to be able to build a game from scratch. 

### 7.1 About Vectors

A vector is a mathematical object with both magnitude (length) and direction. In game development, almost every spatial concept is expressed as a vector:

- Position is a vector from the world origin to the object
- Velocity is a vector pointing in the direction of travel whose magnitude is the speed
- A surface normal is a unit vector perpendicular to a surface
- The direction from an enemy to a player is a vector

### 7.2 The Value of Building Your Own Custom Library

Using Unity's built-in `Vector2` and `Vector3` types hides all underlying mathematics. Building a custom library makes every operation more detailed and it makes game development very interesting. By building your own library you can create your own functions that will do what ever you want it to do and that is the core of Game Development for me.

---

## 8. Course Reflection

### 8.1 What Went Well

- **Split up scripts**: splitting up scripts and making them as small as possible or as effecient as possible makes it easier to read and makes debugging easier as well. Every bug was found faster because the search space was always small.
- **Event-driven communication**: the C# Action events in `ScoreManager` kept the scoring system decoupled. Adding a new subscriber required zero changes to `ScoreManager`. I had not worked with event communication like this before so it was interesting to learn.
- **Debugging**: every bug was diagnosed by adding a debug logs where I suspected the code to be broken rather than changing code first like I used to do.
- **DLL requirements enforced mathematical understanding**: writing the code through custom DLL meant that when something broke, understanding the mathematics was required to fix it. And when I lacked the skills to do so, I had help by more experienced programmers to understand why it broke.
- **UI built with code**: this throws me back to old HTLM days and it was a lot of fun to build a UI entirely by code. It gave me a deeper understanding of how to code in a more detailed way.

### 8.2 What Went Less Well

- **The DLL magnitude bug**: the wrong formula produced the wrong numbers. The bug only became visible when normalisation broke and direction values changed after bouncing.
- **Time.timeScale interactions with coroutines**: setting `Time.timeScale` to 0 unexpectedly blocked coroutines using `yield return null`. Switching to `WaitForSecondsRealtime` solved this issue.
- **AudioSource initialisation timing** — `AddComponent` creates a component, but it is not fully initialised until the next frame. Moving the initial music play call from `Awake` to `Start` fixed this issue.
- Being behind on mathematical knowledge was hard. It is obvious that some math level is required for game programming and it has given me more purpose to study math more.

### 8.3 Other reflections

- I learned a lot more about mathematical equations and formulas than I ever had before. I was not good at math at school so my math skills were very much behind on what was needed for this course. I realized that I had to study some math on the side to understand any of this and I feel like my math skills are up to some basics now.
- It was a lot of fun to learn how to code a game `manually` and to not rely so much on an engines built in features. Starting out with a simple game like Pong where you can add features on top of features really helped.
- I have learned more about how game engines work and what I think is interesting when it comes to coding games: making a game from scratch and coding as detailed as possible. I really enjoy creating my own paramaters and features rather than relying on already fixed solutions.
- Building libraries are hard, maintaining libraries takes work and it will do you good to practice on it because you will never know when you will need that knowledge.
- Making tests is tedius, but rewarding when seeing that they all "passed".


---

