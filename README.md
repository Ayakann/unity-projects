# Unity projects

C# scripts from two university projects made in Unity. The full projects use third-party models and the Vuforia SDK, so only the scripts are published here.

## AR car showroom

Point a phone at a printed marker and a 3D car appears on it. On-screen buttons control the car.

| Script | What it does |
| --- | --- |
| `CarVisibility.cs` | Shows the car while the marker is tracked, and lets the user hide it |
| `CarTrackingVisibility.cs` | A simpler version that only follows the marker |
| `CarColorController.cs` | Changes the paint to red, blue, black or white |
| `CarRotator.cs` | Turns the car left or right, and resets it |
| `CarInfoController.cs` | Opens and closes the information panel |

Built with Unity, C# and Vuforia Engine.

## Ball game

Collect blue cubes to open doors and win, avoid the red cylinders and use the purple bars to jump.

| Script | What it does |
| --- | --- |
| `PlayerController.cs` | Movement, jumping and collisions |
| `ScoreManager.cs` | Score, doors at 3 and 6 points, and the win at 9 |
| `HealthManager.cs` | Health and damage |

Built with Unity, C# and TextMesh Pro.
