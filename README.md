# WinForms Simple Movement Game

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Windows%20Forms-desktop-0078D4?logo=windows&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

A small **Windows Forms** game written in C#. A red square (the character) starts in the middle of the window, and the **arrow keys** move it around. The whole game is one form class: it draws the square in `OnPaint` and moves it in a `KeyDown` handler.

> 🎓 Course project for **CIT-125: Programming 1**

---

## 📸 Screenshots

| Start | At the edge |
|:---:|:---:|
| <img src="docs/screenshots/01-start.png" width="300"> | <img src="docs/screenshots/02-at-the-edge.png" width="300"> |
| **Smaller window** | **Before the fix: the square moved out of sight** |
| <img src="docs/screenshots/03-resized-window.png" width="200"> | <img src="docs/screenshots/04-before-fix-square-gone.png" width="300"> |

---

## 🎮 How to Play

| Key | Action |
|---|---|
| ← | Move left 10 pixels |
| → | Move right 10 pixels |
| ↑ | Move up 10 pixels |
| ↓ | Move down 10 pixels |

The square stops at the edges of the window. If the window is made smaller, the square moves back inside it.

---

## ⚙️ How It Works

| Part | What it does |
|---|---|
| `CharacterSize`, `MoveDistance` | The square is 50 × 50 pixels and moves 10 pixels per key press |
| `characterPosition` | The square's top-left corner. It starts in the center of the window's drawing area (`ClientSize`) |
| `OnPaint` | Draws the square with `Graphics.FillRectangle` |
| `GameForm_KeyDown` | Changes the position for the pressed arrow key, then calls `Invalidate()` to redraw |
| `KeepInsideWindow` | Uses `Math.Clamp` to keep the square inside the window |
| `DoubleBuffered = true` | Stops the window from flickering while the square moves |

```csharp
private void KeepInsideWindow()
{
    int maxX = Math.Max(0, ClientSize.Width - CharacterSize);
    int maxY = Math.Max(0, ClientSize.Height - CharacterSize);

    characterPosition.X = Math.Clamp(characterPosition.X, 0, maxX);
    characterPosition.Y = Math.Clamp(characterPosition.Y, 0, maxY);
}
```

---

## 📂 Project Structure

```
.
├── Game_GG_test1.sln
├── Game_GG_test1.csproj     # .NET 10 Windows Forms app
├── Program.cs               # GameForm class and Main()
├── .editorconfig
└── docs/screenshots/        # README images
```

---

## 🚀 Getting Started

### Requirements

- Windows 10 or 11
- **Visual Studio 2026** with the **.NET desktop development** workload,
  or the **.NET 10 SDK**

### Run in Visual Studio

1. Clone the repository:
   ```bash
   git clone https://github.com/Gakbo/WinForms-Simple-Movement-Game.git
   ```
2. Open `Game_GG_test1.sln`.
3. Press **F5**, then use the arrow keys.

### Run from the command line

```bash
dotnet run
```

---

## 🔧 What Was Fixed

The original idea is unchanged: a red square in a window, moved with the arrow keys. What was changed:

- **It didn't build.** The project was a .NET 8 *console* app, so `System.Windows.Forms` was missing. It is now a .NET 10 Windows Forms app (`net10.0-windows`, `UseWindowsForms`)
- **`Application` was ambiguous.** A stray `using static System.Net.Mime.MediaTypeNames;` (probably added by an IDE quick fix) also has a class called `Application`. The line was removed
- **The square could leave the window.** Originally there was no limit, so holding an arrow key moved the square out of sight (see the last screenshot) and you had to press the opposite key many times to bring it back. It now stops at the edges, and moves back inside if the window gets smaller
- **The start position wasn't centered.** It was worked out from `Width` and `Height`, the window's outer size including the title bar and borders. It now uses `ClientSize`, the area the game draws in
- **An empty `FormClosing` handler** that did nothing was removed
- Fixed two nullable warnings (`object? sender`) and removed comments that only repeated the code

---

## ✅ Testing

**8 test cases** were run on Windows 11. All of them passed:

| # | Test | Expected | Result |
|---|---|---|:---:|
| 1 | Build | 0 errors and 0 warnings | ✅ |
| 2 | Start the game | Square in the exact center of the drawing area | ✅ |
| 3 | → 5 times, ↓ 3 times | Square moves 50 px right and 30 px down | ✅ |
| 4 | ← and ↑ 40 times each | Square stops flush in the top-left corner | ✅ |
| 5 | → and ↓ 60 times each | Square stops flush in the bottom-right corner | ✅ |
| 6 | Shrink the window to 320 × 300 | Square moves back inside, still fully visible | ✅ |
| 7 | Minimize, then restore | Square stays where it was | ✅ |
| 8 | Press arrows after resizing | Square moves normally again | ✅ |

---

## 🔮 Possible Improvements

- Add something to collect or avoid, and a score
- Smooth movement with a game loop (`Timer`) while a key is held down
- Support W A S D as well as the arrow keys
- Draw a sprite instead of a plain square

---

## 📚 Course Information

| | |
|---|---|
| **Course** | CIT-125: Programming 1 |
| **Author** | [Gakbo](https://github.com/Gakbo) |

---

## 📄 License

This project is licensed under the [MIT License](LICENSE).
