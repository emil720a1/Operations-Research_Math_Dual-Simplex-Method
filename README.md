# Dual Simplex Educational Solver (Avalonia UI)

**Dual Simplex Avalonia** is a cross-platform interactive educational application designed for step-by-step solving of linear programming problems using the Dual Simplex Method. The project is built with **Avalonia UI** and **.NET 10**, adhering strictly to Clean Architecture principles and the MVVM (Model-View-ViewModel) pattern.

---

## 🌟 Core Features

1. **Dynamic Input Grid**
   - User-friendly interface to configure problem dimensions (number of variables $n$ and constraints $m$).
   - Interactive input table generation: enter coefficients for the constraint matrix ($A$), RHS vector ($b$), and the objective function ($c$).

2. **Mathematical Model Generator**
   - Automatically converts the inputted coefficients into an academic mathematical formula.
   - Outputs the objective function and system of constraints with correct signs, omitting zero variables, and using properly formatted Unicode subscripts (e.g., $x_1, x_2$).

3. **Interactive Educational Mode**
   - **Step-by-step execution**: The algorithm doesn't just output the final answer; it breaks down the solution into iterations (steps).
   - **Automatic Animation**: Built-in Auto-Play player with media controls (`Restart`, `Previous`, `Play / Pause`, `Stop`, `Next`, `Solve All`) and a slider to adjust playback speed.

4. **Visual Basis Highlighting (Matrix Highlighting)**
   - Automatically highlights key elements in the matrix at each iteration:
     - 🔴 **Light Red**: The Leaving Row (variable leaving the basis).
     - 🟢 **Light Green**: The Entering Column (variable entering the basis).
     - 🩸 **Deep Red (Bold)**: The Pivot Element (intersection).

5. **Detailed Textual Explanations**
   - For every step, a dynamic textbook-style justification of the mathematical operations is generated:
     - Evaluating the RHS column (why a specific row was chosen).
     - Simplex ratio tests ($\Delta_j / |a_{ij}|$).
     - Gauss-Jordan elimination math formulas (exactly how the pivot row and other rows are recalculated).

---

## 🏗 Project Architecture

The project is built on the **MVVM (Model-View-ViewModel)** standard using the `CommunityToolkit.Mvvm` library. The logic is divided into the following key components:

### 1. Models (Data and State)
- **`SimplexTableauState`**: A `record` acting as a snapshot of the algorithm's state at a specific iteration. It contains the pivot indices (`PivotRowIndex`, `PivotColIndex`), a 2D collection of matrix cells, and the generated `StepExplanation` text.
- **`DataRowData`** and **`DataCell`**: Cell models wrapped in `ObservableObject` for real-time UI reaction to cell state changes (e.g., `IsPivotRow` flags).

### 2. Services (Business Logic)
- **`DualSimplexSolverService`**: The core engine. It performs the matrix operations. Using the `yield return` mechanism, the algorithm pauses its execution to return a `SimplexTableauState` object for each step. This completely decouples the complex math from the UI.
- **`MathFormulationBuilder`**: A static helper class to format the arrays $A, b, c$ into beautiful, human-readable text (the mathematical model).

### 3. ViewModels (Logic and UI Binding)
- **`MainWindowViewModel`**: Manages form data, handles button clicks via `[RelayCommand]`, and holds the history of algorithm iterations.
- Manages the `DispatcherTimer` to implement the "Step Animation" feature.

### 4. Views (User Interface)
- **`MainWindow.axaml`**: The cross-platform UI. It leverages nested `ItemsControl` containers (as an alternative to DataGrid) to draw dynamic tables and provides flexible cell highlighting using CSS-like Avalonia `Classes` (`Classes.pivotRow`, `Classes.pivotCol`).

---

## 🚀 How to Run

1. Open a terminal and navigate to the project directory:
   ```bash
   cd DualSimplexAvalonia
   ```
2. Build and run using the .NET CLI:
   ```bash
   dotnet run
   ```
> Note: Because the project utilizes the Avalonia UI framework, it will run as a native desktop application on **macOS**, **Windows**, and **Linux**.

---

## 🛠 Tech Stack
- Language: C# 12
- Platform: .NET 10.0
- UI Framework: Avalonia UI (v12.0.1)
- Pattern: MVVM (CommunityToolkit.Mvvm v8.4.1)
