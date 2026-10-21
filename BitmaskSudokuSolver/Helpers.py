from collections.abc import Iterator

# Each of the 27 constraint "sets" is a 9-bit int: bit (n - 1) set means n is already placed.
FULL = 0x1FF

Grid = list[list[int]]
Cell = tuple[int, int]


def Bit(num: int) -> int:
    return 1 << (num - 1)



def BoxIndex(row: int, col: int) -> int:
    return 18 + (row // 3) * 3 + col // 3




def DefineMasks(grid: Grid) -> list[int] | None:
    # Building and validating in one pass: a clue is illegal iff its bit is already present.
    masks = [0] * 27
    for row in range(9):
        for col in range(9):
            num = grid[row][col]
            if num:
                if not ValidMask(masks, row, col) & Bit(num):
                    return None
                Toggle(masks, num, row, col)
    return masks


def ValidMask(masks: list[int], row: int, col: int) -> int:
    return FULL & ~(masks[col] | masks[row + 9] | masks[BoxIndex(row, col)])


def Toggle(masks: list[int], num: int, row: int, col: int) -> None:
    # XOR serves as both add and remove since we only add absent bits and remove present ones
    bit = Bit(num)
    masks[col] ^= bit
    masks[row + 9] ^= bit
    masks[BoxIndex(row, col)] ^= bit


def NumsIn(mask: int) -> Iterator[int]:
    while mask:
        lowest = mask & -mask
        yield lowest.bit_length()
        mask ^= lowest


def ChooseCell(masks: list[int], empties: list[Cell]) -> tuple[int, int]:
    # MRV recomputed against the current board, not the starting one
    bestIndex, bestMask, bestCount = 0, 0, 10
    for i, (row, col) in enumerate(empties):
        mask = ValidMask(masks, row, col)
        count = mask.bit_count()
        if count < bestCount:
            bestIndex, bestMask, bestCount = i, mask, count
            if count <= 1:
                break
    return bestIndex, bestMask
