# Sudoku Solvers

A collection of sudoku solvers written across several years, reflecting a growing interest in the problem and increasingly sophisticated approaches to solving it. Each project represents a different stage — from early experimentation to a university-level optimised solver.

---

## The Journey

### 1. Human-Logic Solver — Year 12, 2022 *(missing)*

> **Note:** The source code for this project has been lost, but it will be added here if it is found.

The first attempt at solving sudoku programmatically, written in C# during Year 12 of sixth form. Rather than brute-forcing a solution, this solver mimicked the techniques a human player would actually use:

#### Singles

- **Naked single** — if a cell has only one candidate remaining, place it
- **Hidden single** — if a number can only go in one cell within a row, column, or box, place it

#### Intersections

- **Pointing pairs / pointing triples** — if all candidates for a number within a box fall on the same row or column, eliminate that number from the rest of that row or column
- **Box/line reduction** — if all candidates for a number in a row or column fall within the same box, eliminate that number from the rest of the box

#### Naked subsets

- **Naked pairs** — if two cells in a unit share exactly the same two candidates, those candidates can be eliminated from all other cells in that unit
- **Naked triples** — the same logic extended to three cells and three candidates

#### Hidden subsets

- **Hidden pairs** — if two candidates appear in only the same two cells within a unit, all other candidates can be removed from those two cells

#### Fish patterns

- **X-Wing** — if a candidate is confined to the same two rows across exactly two columns (or vice versa), it can be eliminated from the rest of those columns (or rows)

The limitation of this approach is inherent to human logic itself — strategies like these work well on easy to hard puzzles, but get stuck on puzzles specifically designed to require trial and error (e.g. "diabolical" or "extreme" difficulty). The solver would reach a dead end on those and have no way forward.

---

### 2. Sixth Form App — Year 12/13, 2023

**Language:** C# (.NET 6, Windows Forms)
**Location:** [`SodukuApp/`](SodukuApp/)

A full Windows Forms desktop application built roughly six months after the human-logic solver. This one took a different approach entirely — dropping the human-logic strategy in favour of **recursive backtracking**: try a number, keep going, and if you hit a contradiction, backtrack and try the next one. It will always find the solution eventually.

The app is actually playable, with a proper GUI:

- A 9x9 interactive grid with alternating box colours
- Click a cell, press a number button to fill it in
- Incorrect entries are highlighted in red
- Matching numbers across the board are highlighted when a cell is selected
- Number buttons are disabled once all 9 of that digit are placed
- Undo support
- New game button

There is also a puzzle **generator** — which, to be completely honest, is somewhat broken. It places numbers randomly until it has a valid (solvable) board, then strips cells out randomly without any guarantee of a unique solution. The marker never noticed. The solver underneath it is solid though.

#### How to run
Open `SodukuApp/SodukuApp.sln` in Visual Studio and run the project. Requires .NET 6 and Windows.

---

### 3. University Solver — Year 1, 2024/2025

**Language:** Python
**Location:** [`Year1SudokuSolver/`](Year1SudokuSolver/)

Written as a university assignment in first year, with the explicit goal of solving sudoku puzzles **as fast as possible**. This is a significant step up in sophistication from the sixth form backtracker.

The algorithm combines:

- **Constraint propagation via sets** — 27 sets (9 rows + 9 columns + 9 boxes) track which numbers are already placed, so checking validity is O(1) lookups rather than scanning the board
- **MRV heuristic (Minimum Remaining Values)** — a custom priority queue orders unsolved cells by how many valid numbers they have left. The cell with the *fewest* options is always tried first, minimising the search tree dramatically
- **Backtracking** — still used as the fallback, but the heuristic means it's rarely needed on well-formed puzzles

The result is a solver that handles very easy through hard puzzles correctly and quickly. Tested against `.npy` datasets across four difficulty tiers: `very_easy`, `easy`, `medium`, and `hard`.

#### How to run
```bash
cd Year1SudokuSolver
pip install numpy
python Test.py
```

---

### 4. Bitmask Solver — 2026

**Language:** Python
**Location:** [`BitmaskSudokuSolver/`](BitmaskSudokuSolver/)

This is a revisit of the university solver, built on the same backtracking + MRV idea, with two changes:

- **Bitmask constraint sets.** Since only 1–9 can ever appear, each of the 27 row/column/box sets is a single 9-bit integer (bit `n-1` set means `n` is placed). Membership is an AND, adding/removing is an OR/XOR, the valid numbers for a cell are `~(col | row | box) & 0x1FF`, and the option count is `bit_count()`.
- **True dynamic MRV.** The university solver ranked cells once at the start and followed that order even as placements changed the board. This version rescans the empty cells at every step and picks whichever has the fewest options *now*, which replaces the priority queue entirely and also detects dead ends (a cell with zero options) immediately.

On the hard dataset this cuts total solve time from ~1.2s to ~0.14s (around 9×), mostly from the far smaller search tree.

#### How to run
```bash
cd BitmaskSudokuSolver
pip install numpy
python Test.py
```

---

## Progression Summary

| Year | Project | Language | Approach |
|------|---------|----------|----------|
| 2022 | Human-Logic Solver *(missing)* | C# | Naked singles, hidden singles, pointing pairs, etc. |
| 2023 | Sixth Form App | C# / WinForms | Recursive backtracking + basic GUI |
| 2024/25 | University Solver | Python | Backtracking + MRV heuristic + constraint sets |
| 2026 | Bitmask Solver | Python | Backtracking + dynamic MRV + bitmask constraints |

---

## Author

[AaronGodwood](https://github.com/AaronGodwood)
