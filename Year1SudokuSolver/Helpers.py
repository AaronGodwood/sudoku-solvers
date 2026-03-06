import numpy as np
from PriorityQueue import PriorityQueue

def InitialStateChecker(sudoku):  # checks if the initial state of the sudoku is valid
    for i in range(9):
        for j in range(9):
            if (sudoku[i][j] != 0):
                testSudoku = np.copy(sudoku)
                testNum = sudoku[i][j]
                testSudoku[i][j] = 0

                if testNum not in GetValidNumsSingleCell(testSudoku, i, j):
                    return False
    return True


def GetValidNumsSingleCell(sudoku, row,
                           col):  # gets all the possible numbers for a particular cell without calculating all the sets
    allNums = set(range(1, 10))
    rowSet = set()
    colSet = set()
    boxSet = set()
    for i in range(9):
        rowSet.add(sudoku[row][i])

    for i in range(9):
        colSet.add(sudoku[i][col])
    for i in range((row // 3) * 3, (row // 3 + 1) * 3):
        for j in range((col // 3) * 3, (col // 3 + 1) * 3):
            boxSet.add(sudoku[i][j])
    return allNums - (rowSet | colSet | boxSet)



def GetValidNums(allSets, row, col):  # gets all the possible valid numbers for a particular cell
    allNums = set(range(1, 10))
    return allNums - (allSets[col] | allSets[row + 9] | allSets[18 + ((row // 3) * 3) + (col // 3)])



def AddToSets(allSets, num, row,
              col):  # adds the number contained in a cell to the corresponding row, column and box sets
    allSets[col].add(num)
    allSets[row + 9].add(num)
    allSets[18 + ((row // 3) * 3) + (col // 3)].add(num)
    return allSets


def RemoveFromSets(allSets, num, row, col):  # removes a number from all sets corresponding to a particular cell
    allSets[col].remove(num)
    allSets[row + 9].remove(num)
    allSets[18 + ((row // 3) * 3) + (col // 3)].remove(num)
    return allSets


def DefineSets(sudoku):  # creates the sets that contain the constraints
    allSets = []
    for i in range(27):
        tempSet = set()
        allSets.append(tempSet)
    for i in range(9):
        for j in range(9):
            allSets[j].add(sudoku[i][j])
            allSets[i + 9].add(sudoku[i][j])
            allSets[18 + ((i // 3) * 3) + (j // 3)].add(sudoku[i][j])
    return allSets


def CalculateSmallestPossibilities(sudoku,
                                   allSets):  # heuristic function to calculate possible number of option for each cell and place into priority queue
    possibilities = PriorityQueue()

    for i in range(9):
        for j in range(9):
            if sudoku[i][j] == 0:
                possibilities.Enqueue((i, j), len(GetValidNums(allSets, i, j)))

    return possibilities