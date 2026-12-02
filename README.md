# STARFALL: The Last Signal

A 2D top-down sci-fi arcade shooter for Windows, made with **C#** and **MonoGame (DesktopGL)** in **Visual Studio**.

Year 2189. The research colony Asterion-9 has stopped answering, and a strange signal keeps repeating from deep inside the Helios Reach sector.
You are Lieutenant Mara Venn, pilot of the interceptor ORION-7. Survive three waves, defeat the Guardian and recover the colony's last data packet.

## Controls

| Key | Action |
| --- | --- |
| W A S D / Arrow keys | Move (diagonal speed is normalized) |
| Space (hold) | Fire (cooldown 0.22 s) |
| Esc | Pause / resume |
| Enter | Confirm in menus |
| R | Restart after Game Over |
| Mouse | Hover and click menu buttons |

## How to build and run

1. Open `Starfall.slnx` in Visual Studio.
2. Press **F5** (Start).

Command line: `dotnet run --project Starfall`

Release build: `dotnet publish Starfall -c Release -r win-x64 --self-contained`
(the finished game is in `Starfall\bin\Release\<framework>\win-x64\publish`).

## Gameplay

- **Waves:** Wave 1 *The Debris Line* (scouts), Wave 2 *Silent Relay* (scouts, raiders, asteroids), Wave 3 *Guardian Approach* (denser formations), then the final **Guardian** boss with a health bar and a two-phase attack pattern.
- **Enemies:** Scout (1 hit, 100 pts), Raider (2 hits, 200 pts, fires aimed shots), Guardian (16 hits, 1000 pts), Asteroid (obstacle, no score).
- **Player:** 3 health, short invulnerability after a hit.
- **Power-ups:** Rapid Fire (cooldown 0.22 s -> 0.11 s for 8 s), Shield (absorbs one hit), Repair (+1 health, max 3).
- **Story:** mission briefing, short radio transmissions at the start of each wave, and a recovered-data ending on the victory screen.
- **High score** is saved in `%LOCALAPPDATA%\Starfall\highscore.txt`.

## Game states

`MainMenu`, `Controls`, `StoryIntro`, `Playing`, `Paused`, `GameOver`, `Victory` (one `GameState` enum, switched in `Game1`).

## Project structure

| File | Responsibility |
| --- | --- |
| `Game1.cs` | Main loop, state machine, collisions, power-up drops, draw passes |
| `GameConfig.cs`, `GameState.cs` | Shared constants and the state enum |
| `Player.cs` | Movement, shooting, health, invulnerability, power-up effects |
| `Enemy.cs` | Scout, Raider, Guardian and Asteroid behaviour |
| `Projectile.cs` | Player and enemy bullets |
| `PowerUp.cs` | Falling pickups |
| `WaveManager.cs` | Wave timing, spawn formations, story transmissions, boss phase |
| `CollisionHelper.cs` | Rectangle (AABB) collision helpers |
| `Hud.cs`, `Menu.cs`, `Screens.cs`, `UiStyle.cs` | Interface, menus, story screens, colour palette |
| `PixelFont.cs` | Built-in 5x7 bitmap font (no font files needed) |
| `Sprites.cs` | Pixel-art sprites and light/nebula textures generated in code |
| `Starfield.cs`, `ParticleSystem.cs` | Scrolling background, explosions and sparks |
| `SaveData.cs` | High-score file |

Technical notes: movement and timers use delta time; collisions are rectangle based with slightly smaller hitboxes;
objects are removed from lists only after the update loops finish.

## Assets and licences

All artwork is original and created in code: sprites come from small pixel maps in `Sprites.cs`, the font from the glyph table in `PixelFont.cs`,
and the glow and nebula textures from simple maths. No external images, fonts or sounds are used, so there are no licence restrictions.

## Known limitations

- No sound or music.
- The window has a fixed size of 1280 x 720 and is not resizable.
- Keyboard play only (the mouse works in menus).
- Windows only (tested with Visual Studio and MonoGame DesktopGL).
