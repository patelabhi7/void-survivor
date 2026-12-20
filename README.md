<p align="center">
  <img src="Assets/VoidSurvivor/Resources/VoidArt/logo.png" alt="VOID SURVIVOR" width="600">
</p>

# VOID SURVIVOR

An original 2D top-down roguelike survival game built using Unity 6 and C#.

Survive enemy waves, collect experience, evolve weapons, defeat bosses and strengthen your operative.

## Technology Stack

| Technology | Purpose |
|---|---|
| Unity 6.3 LTS | Game Engine |
| C# | Gameplay Programming |
| WebGL | Browser Support |
| PlayerPrefs | Local Data Storage |
| Git and GitHub | Version Control |

## Game Features

- Two playable soldier characters
- Two unique battlefields
- Automatic combat and enemy targeting
- Four weapons and six passive upgrades
- Weapon evolution system
- Progressive enemy waves
- Boss battles
- XP and level-up system
- Permanent character upgrades
- Background music and sound effects
- Screen shake and combat effects
- Local progress saving
- Keyboard and touch controls

## Controls

| Key | Action |
|---|---|
| WASD / Arrow Keys | Movement |
| Escape | Pause / Resume |
| Mouse | Menu and Upgrade Selection |
| Touch Joystick | Mobile Movement |
| Attack | Automatic |

## Game Architecture

```mermaid
flowchart TD
    A[Player Input] --> B[C# Game Controller]
    B --> C[Movement System]
    B --> D[Combat and Enemy AI]
    D --> E[XP and Level Up]
    E --> F[Weapon Upgrades]
    B --> G[Permanent Progression]
    G --> H[PlayerPrefs]
    B --> I[UI and Audio]
```

## How to Run

1. Clone or download this repository.
2. Install Unity 6.3 LTS.
3. Open the project using Unity Hub.
4. Open the VoidSurvivor scene.
5. Press Play.

## Performance Optimization

- Object pooling
- Reusable enemies, projectiles and experience gems
- Frame-rate-independent gameplay
- Adjustable visual quality

## What I Learned

- Unity game development workflow
- C# gameplay programming
- Enemy AI and combat systems
- Object pooling
- Game UI development
- WebGL export
- Git and GitHub version control
- AI-assisted development and debugging

## Project Status

- Unity Gameplay: Tested
- C# Gameplay: Implemented
- WebGL Export: Tested
- Local Progression: Implemented
- Cloud Integration: Planned
- CrazyGames Publication: Planned

## Developer

**Abhi Patel**

Information Technology Student | Aspiring Unity Game Developer

GitHub: https://github.com/patelabhi7

## License

MIT License. See the LICENSE file for details.
