# Unity Projects

A collection of games built with Unity 6, covering a range of mechanics and genres — from physics-based flight to top-down shooters and endless runners. Each project is self-contained and written in C#, with custom shaders in ShaderLab and HLSL.

---

## Table of Contents

- [Projects Overview](#projects-overview)
- [Astro Rocket](#astro-rocket)
- [Galaxy Strike](#galaxy-strike)
- [Royal Run](#royal-run)
- [Sharp Shooter](#sharp-shooter)
- [Tech Stack](#tech-stack)
- [Getting Started](#getting-started)
- [Notes](#notes)

---

## Projects Overview

| Project | Genre | Demo |
|---|---|---|
| Astro Rocket | Physics / Flight | [Watch](https://drive.google.com/file/d/1ixq6AFjrWRsQ48Vyxb_evN56sg4NFgoe/view) |
| Galaxy Strike | 2D Space Shooter | [Watch](https://drive.google.com/file/d/14cPKmhhtubg_yIFaGX1stxRyxoshNWAb/view) |
| Royal Run | Endless Runner | [Watch](https://drive.google.com/file/d/1UckEHDHH9Nt5keMtg2K2I3kp-8buc8SV/view) |
| Sharp Shooter | Shooter / Aim Trainer | [Watch](https://drive.google.com/file/d/1fluc77NR5tFM_pm8rI1pb0MfkGeApM4K/view) |

---

## Astro Rocket

A 3D physics-based flight game where the player pilots a rocket through obstacle courses. Movement relies entirely on Unity's Rigidbody physics — the rocket responds to thrust and rotational forces rather than direct position control, making navigation feel weighty and deliberate.

<p align="center">
  <img src="https://drive.google.com/uc?export=view&id=1v1mnYrVvGaORgV4Bk-QoqLc026UnLgAL" width="49%" />
  <img src="https://drive.google.com/uc?export=view&id=1ueR2MCT71MImOt_ToGp6pPnDhVXg7psV" width="49%" />
</p>

**Key mechanics:**
- Thruster-based movement with Rigidbody physics
- Level progression through multiple obstacle courses
- Collision detection with landing pads and hazards
- Particle effects and audio feedback for thrust and crash events

**[Watch Gameplay](https://drive.google.com/file/d/1ixq6AFjrWRsQ48Vyxb_evN56sg4NFgoe/view)**

---

## Galaxy Strike

A 2D top-down space shooter. The player controls a spaceship navigating through enemy waves, dodging incoming fire while managing a continuous shooting mechanic. The game focuses on clean arcade feel with responsive controls and escalating difficulty.

<p align="center">
  <img src="https://drive.google.com/uc?export=view&id=1hdGubir1i9NnriXD4pLq9iaDmlaCR_Hp" width="49%" />
  <img src="https://drive.google.com/uc?export=view&id=1tZwhzIjSJ8LEv8JhifExLmQe3wOCjt2W" width="49%" />
</p>

**Key mechanics:**
- Player spaceship with continuous fire and free 2D movement
- Enemy spawning system with wave-based difficulty scaling
- Projectile pooling for performance
- Health system for both player and enemies
- Scrolling space background using custom ShaderLab shaders

**[Watch Gameplay](https://drive.google.com/file/d/14cPKmhhtubg_yIFaGX1stxRyxoshNWAb/view)**

---

## Royal Run

An endless runner where the player character moves forward automatically and the challenge lies in reacting to incoming obstacles. Speed increases over time, and the score is tied to distance survived. The focus is on tight input response and procedural obstacle generation.

<p align="center">
  <img src="https://drive.google.com/uc?export=view&id=1VPTp0O0-j-xtQJ2nTgvN4uA-JrqW-cuz" width="49%" />
  <img src="https://drive.google.com/uc?export=view&id=1slPjaKu1lBa_q2vr-l2zxp7LMhGi6x_0" width="49%" />
</p>

**Key mechanics:**
- Procedural obstacle and environment generation
- Score and high-score tracking
- Progressive speed scaling for increasing difficulty
- Character animations tied to gameplay state (running, jumping, dying)
- Game over and instant restart flow

**[Watch Gameplay](https://drive.google.com/file/d/1UckEHDHH9Nt5keMtg2K2I3kp-8buc8SV/view)**

---

## Sharp Shooter

A shooting game focused on precision and target acquisition. The player engages targets within a time limit, rewarding accuracy and reaction speed. The project covers raycasting-based shooting mechanics, UI feedback, and scoring systems.

<p align="center">
  <img src="https://drive.google.com/uc?export=view&id=1mRqsm_2hMPbAr4AIna0W4wgjDOe2DLV3" width="49%" />
  <img src="https://drive.google.com/uc?export=view&id=1G2sTp5RG7OWRjwgq6VJSlhxUnVlHCdXV" width="49%" />
</p>

**Key mechanics:**
- Raycasting-based shooting with hit detection
- Time-limited rounds with a scoring system
- Target spawning and lifecycle management
- Accuracy tracking and end-of-round results screen
- Crosshair and UI feedback for hits and misses

**[Watch Gameplay](https://drive.google.com/file/d/1fluc77NR5tFM_pm8rI1pb0MfkGeApM4K/view)**

---

## Tech Stack

| | |
|---|---|
| Engine | Unity 6000.3.8f1 |
| Language | C# |
| Shaders | ShaderLab, HLSL |
| Version Control | Git + Git LFS |

**Language breakdown:** C# 64.6% · ShaderLab 28.0% · HLSL 5.9%

Custom shaders account for a significant portion of the codebase — used for visual effects like space backgrounds, scrolling textures, and environment rendering.

---

## Getting Started

**Requirements:**
- Unity 6000.3.8f1 (exact version recommended to avoid compatibility issues)
- Git LFS installed locally

**Steps:**

1. Clone the repository:
   ```bash
   git clone https://github.com/NourEldeenMahmoud/Unity-Projects.git
   ```

2. Pull LFS assets:
   ```bash
   git lfs pull
   ```

3. Open any project folder in Unity Hub by selecting **Open > Add project from disk** and pointing to the desired subfolder (e.g., `Astro Rocket/`).

4. Let Unity import the project, then open the main scene from the `Assets/Scenes/` folder and hit Play.

> Each project is independent. Open them one at a time — do not open the root repository folder as a Unity project.

---

## Notes

- **Git LFS** is required. Large binary assets (`.exr`, `.psd`, audio, video, and 3D formats) are tracked via LFS. Without running `git lfs pull`, these assets will appear as pointer files.
- Unity auto-generated folders (`Library`, `Temp`, `Obj`, `Build`, `Logs`, `UserSettings`) are excluded via `.gitignore` and will be regenerated on first open.