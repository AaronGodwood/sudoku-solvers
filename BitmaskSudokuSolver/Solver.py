import numpy as np
import Helpers
from Helpers import Cell, Grid


def sudoku_solver(sudoku: np.ndarray) -> np.ndarray:
    # Plain lists are much faster than numpy for single-element reads/writes
    grid: Grid = sudoku.tolist()
    masks = Helpers.DefineMasks(grid)

    if masks is None:
        return np.full((9, 9), -1)
    
    empties = [(row, col) for row in range(9) for col in range(9) if grid[row][col] == 0]

    if Solve(grid, masks, empties):
        return np.array(grid, dtype=sudoku.dtype)
    return np.full((9, 9), -1)




def Solve(grid: Grid, masks: list[int], empties: list[Cell]) -> bool:
    if not empties:
        return True
    index, options = Helpers.ChooseCell(masks, empties)
    if not options:
        return False

    # Swap-remove keeps this O(1); undone below so the caller's list is unchanged on failure
    row, col = empties[index]
    empties[index] = empties[-1]
    empties.pop()

    for num in Helpers.NumsIn(options):
        grid[row][col] = num
        Helpers.Toggle(masks, num, row, col)
        if Solve(grid, masks, empties):
            return True
        Helpers.Toggle(masks, num, row, col)

    grid[row][col] = 0
    empties.append((row, col))
    empties[index], empties[-1] = empties[-1], empties[index]
    return False
