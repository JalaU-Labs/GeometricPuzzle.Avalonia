# Geometric Puzzle - Avalonia UI

## Overview
Geometric Puzzle is a desktop game developed using the **Avalonia UI** framework for .NET. The objective of the game is to sort randomly generated geometric shapes (Circles, Squares, Triangles) into their corresponding containers.

## Features
- **Random Generation**: At the start of the game, 10 geometric pieces are generated with random shapes and positions.
- **Sorting Bins**: Three fixed containers are displayed for each shape type (Circle, Square, Triangle).
- **Interactive Gameplay**:
  - **Selection**: Users can cycle through pieces using the `Tab` key or select a specific piece by clicking on it with the mouse.
  - **Movement**: Selected pieces can be moved using the **Arrow Keys** (Up, Down, Left, Right).
  - **Dropping**: Pressing `Space` or `Enter` attempts to drop the selected piece into a container.
- **Validation**:
  - If dropped correctly, the piece snaps to the center of the container, turns green, and becomes fixed.
  - If incorrect, the piece remains movable.
- **Win Condition**: The game displays a "YOU WON!" message when all pieces are correctly sorted.

## Technical Implementation

### Architecture
The application follows the **MVVM (Model-View-ViewModel)** pattern to separate logic from the user interface.

- **Models**:
  - `PuzzlePiece`: Represents a game piece with properties for position (`X`, `Y`), `ShapeType`, `Color`, and state (`IsSelected`, `IsFixed`). Implements `INotifyPropertyChanged` for UI updates.
  - `ShapeContainer`: Represents the target bins for sorting.
  
- **ViewModels**:
  - `MainWindowViewModel`: Manages the game state, including the collection of pieces and containers. It handles logic for initialization, selection, movement, and collision detection (dropping).

- **Views**:
  - `MainWindow`: The main window defined in XAML. It uses a `Canvas` for absolute positioning of elements.
  - **Code-behind (`MainWindow.axaml.cs`)**: Handles the rendering loop. It subscribes to property changes in the ViewModel to redraw the scene dynamically on the `Canvas`. It also captures raw keyboard events for game controls.

### Key Design Decisions
- **Canvas for Rendering**: A `Canvas` control is used to allow free movement of pieces. While Avalonia supports data binding, drawing shapes manually in the code-behind (triggered by ViewModel events) was chosen to provide fine-grained control over the dynamic generation of shapes and their exact positioning.
- **Event-Driven Updates**: The View subscribes to `PropertyChanged` events from the `PuzzlePiece` models. This ensures that any change in logic (ViewModel) immediately reflects in the UI without tight coupling.

## Getting Started

### Prerequisites
- .NET 10.0 SDK or later

### Cloning the Repository

You can clone the repository from either GitLab or GitHub:

**GitLab:**
```bash
git clone https://gitlab.com/jala-university1/cohort-5/ES.CSPR-231.GA.T1.26.M1/SD/labs/lab4/botina.alejandro.git
```

**GitHub:**
```bash
git clone https://github.com/JalaU-Labs/GeometricPuzzle.Avalonia.git
```

### Running the Application
1. Navigate to the project root directory.
2. Run the following command:
   ```bash
   dotnet run --project src/GeometryPuzzle.Avalonia.App
   ```

### Running Tests
The project includes unit tests for Models, ViewModels, and Converters using xUnit and FluentAssertions.

To run the tests:
1. Navigate to the project root directory.
2. Run the following command:
   ```bash
   dotnet test
   ```

## Controls
- **Arrow Keys**: Move the selected piece.
- **Tab**: Select the next available piece.
- **Mouse Click**: Select a specific piece.
- **Space / Enter**: Drop the piece into the underlying container.
