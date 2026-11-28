# Coin Catcher

A simple 2D Unity game: move the orange platform to catch falling coins and dodge the bombs.

## How to play

| Key | Action |
| --- | --- |
| ← / → or A / D | Move the platform |
| Space | Restart after Game Over |

- **Coin** (yellow): +1 score
- **Gem** (cyan, rare): +5 score, but it falls faster than a coin
- **Bomb**: lose a heart (you have 3)
- Lose all 3 hearts and it's **Game Over**

The longer you survive, the harder it gets. Each point makes things fall a little faster and spawn a little more often, up to twice the starting speed.

Your best score is saved between sessions and shown in the top right. To reset it, use **Edit → Clear All PlayerPrefs** in Unity.

## Run it yourself

1. Install **Unity 6000.5.9f1** via [Unity Hub](https://unity.com/download). Other Unity 6 versions will probably work too.
2. Clone the repo:
   ```bash
   git clone https://github.com/GT-Snix/Coin-Catcher.git
   ```
3. In Unity Hub, click **Add → Add project from disk** and pick the `Coin-Catcher` folder.
4. Open `Assets/Scenes/SampleScene` and press **Play**.

The first time you open a fresh clone, Unity starts in an empty "Untitled" scene. If you press Play there, coins still fall but there's no platform. Double-click `SampleScene` in `Assets/Scenes` first.

## Using the code

All the game logic is in `Assets/Scripts/`:

| Script | What it does |
| --- | --- |
| `Catcher.cs` | Moves the platform left and right |
| `CoinSpawner.cs` | Drops coins, gems and bombs at random positions, and speeds up as the score grows |
| `FallingObject.cs` | Shared falling and catch logic |
| `Coin.cs` / `Gem.cs` / `Bomb.cs` | What happens when each one is caught |
| `GameManager.cs` | Score, saved high score, hearts, Game Over screen and restart |

The spawner and game manager set themselves up when you press Play, so you can copy the `Scripts` folder into any 2D project, give your platform the `Catcher` script, and it just works.

## Tweaking it

During Play, select **Coin Spawner** in the Hierarchy to change values in the Inspector: spawn timing, fall speed, bomb chance, gem chance, and how fast the difficulty ramps up (`Ramp Per Coin`, `Max Ramp`). Changes made during Play are lost when you stop, so copy the numbers you like into `CoinSpawner.cs`.
