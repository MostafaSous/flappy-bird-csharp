# Flappy Bird — C# WinForms

A Flappy Bird clone built in C# using Windows Forms as a group project. Features two difficulty modes, animated sprites, background music, coin collection, a high score screen, and a settings panel for sound control.

## Features

- Normal mode (Form1) and Hard mode (HardGame) with faster pipes and tighter gaps
- Animated bird sprite with flap physics
- Scrolling background and pipe obstacles
- Coin pickups for bonus points
- Background music with toggle on/off
- High score tracking across sessions
- Main menu, options screen, and game-over screen

## How to run

Open `Flappy Bird.sln` in Visual Studio and press **F5**. Targets .NET Framework 4.8.

## Controls

| Key    | Action       |
|--------|--------------|
| Space  | Flap / jump  |
| Escape | Pause / quit |

## Project structure

```
Form1.cs            Normal game loop and rendering
HardGame.cs         Hard mode variant
MainMenu.cs         Main menu screen
Form2.cs            Game over / high score screen
options.cs          Sound settings panel
Resources/          Sprites, backgrounds, and audio files
```

## Team

Group 7 — Ingrid, Mostafa, Youssef
