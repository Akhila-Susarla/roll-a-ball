<div align="center">

# Roll a Ball

<img src="https://img.shields.io/badge/Unity-2017.4.30f1-000000?style=for-the-badge&logo=unity&logoColor=white" />
<img src="https://img.shields.io/badge/C%23-6%20Scripts-239120?style=for-the-badge&logo=csharp&logoColor=white" />
<img src="https://img.shields.io/badge/Platform-Desktop-lightgrey?style=for-the-badge" />
<img src="https://img.shields.io/badge/Genre-Physics%20Puzzle-f59e0b?style=for-the-badge" />
<img src="https://img.shields.io/badge/Type-3D%20Game-6366f1?style=for-the-badge" />

<br/>

*The classic Unity beginner tutorial — roll a ball around a 3D arena and collect all the pickups.*

</div>

---

## Overview

A Unity 3D physics game based on the official **Roll-a-Ball** tutorial. The player controls a sphere with keyboard/touch input, rolling around a walled arena to collect rotating pickup objects. A score counter tracks collected items and triggers a win state when all are gathered.

Includes a completed game scene and a step-by-step work-in-progress scene showing the build process.

---

## Scenes

| Scene | Description |
|---|---|
| `Roll-a-ball.unity` | Completed game |
| `just started.unity` | Early WIP state |
| `plane and tree.unity` | Environment exploration |

---

## Scripts

| Script | Role |
|---|---|
| `PlayerController.cs` | Physics-based ball movement from keyboard input |
| `CameraController.cs` | Camera smoothly follows the ball |
| `Camera.cs` | Alternate camera setup |
| `Rotator.cs` | Spins pickup collectibles |
| `Rotation.cs` | Additional rotation utility |
| `Controls.cs` | Input mapping |

---

## How to Open

1. Install **Unity 2017.4.30f1** (via Unity Hub)
2. Clone this repo and open the `Roll a Ball` folder as a Unity project
3. Open `Assets/_Completed-Game/Roll-a-ball.unity`
4. Hit Play

---

<div align="center">

Built by [Akhila Susarla](https://github.com/Akhila-Susarla) · Undergrad Game Development

</div>
