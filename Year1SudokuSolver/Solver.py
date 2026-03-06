import numpy as np
import Helpers
import PriorityQueue

def sudoku_solver(sudoku):
    if not Helpers.InitialStateChecker(sudoku): #checks if the initial state is valid and if not returns grid of -1s
        return np.full((9,9),-1)
    allSets = Helpers.DefineSets(sudoku) # defines the 27 sets that store the constraints
    solvedSudoku,solved = FasterSolve(sudoku, allSets, Helpers.CalculateSmallestPossibilities(sudoku, allSets))
    if solved:
        return solvedSudoku
    return np.full((9,9),-1)



def FasterSolve(sudoku,allSets,possibilities):
    if possibilities.Count != 0:
        row, col = possibilities.Dequeue()
        for num in Helpers.GetValidNums(allSets, row, col):

            sudoku[row][col] = num
            allSets = Helpers.AddToSets(allSets, num, row, col)

            if (FasterSolve(sudoku, allSets, possibilities)[1]):
                return (sudoku, True)
            else:
                sudoku[row][col] = 0
                allSets = Helpers.RemoveFromSets(allSets, num, row, col)
        possibilities.Enqueue((row, col), len(Helpers.GetValidNums(allSets, row, col)))
        return (sudoku,False)
    return (sudoku,True)

















