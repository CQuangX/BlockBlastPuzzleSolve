namespace BlockBlastSolver;

public static class BoardLogic
{
    private const int BoardSize = 8;

    /// <summary>
    /// Check whether <paramref name="block"/> can be placed at
    /// (<paramref name="row"/>, <paramref name="col"/>) without
    /// going out of bounds or overlapping an occupied cell.
    /// </summary>
    public static bool CanPlace(int[,] board, int[,] block, int row, int col)
    {
        int bRows = block.GetLength(0);
        int bCols = block.GetLength(1);

        for (int r = 0; r < bRows; r++)
        {
            for (int c = 0; c < bCols; c++)
            {
                if (block[r, c] == 0)
                    continue;

                int br = row + r;
                int bc = col + c;

                if (br < 0 || br >= BoardSize || bc < 0 || bc >= BoardSize)
                    return false;

                if (board[br, bc] != 0)
                    return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Return a copy of <paramref name="board"/> with <paramref name="block"/>
    /// placed at (<paramref name="row"/>, <paramref name="col"/>).
    /// Caller should verify placement with <see cref="CanPlace"/> first.
    /// </summary>
    public static int[,] PlaceBlock(int[,] board, int[,] block, int row, int col)
    {
        var copy = (int[,])board.Clone();

        int bRows = block.GetLength(0);
        int bCols = block.GetLength(1);

        for (int r = 0; r < bRows; r++)
        {
            for (int c = 0; c < bCols; c++)
            {
                if (block[r, c] != 0)
                    copy[row + r, col + c] = 1;
            }
        }

        return copy;
    }

    /// <summary>
    /// Find every full row and full column (all 8 cells == 1),
    /// clear them (set to 0), and return how many lines were cleared.
    /// Rows and columns are cleared simultaneously (a cell at the
    /// intersection of a full row and a full column counts once).
    /// </summary>
    public static int ClearLines(int[,] board)
    {
        int cleared = 0;

        // Detect full rows
        var fullRows = new bool[BoardSize];
        for (int r = 0; r < BoardSize; r++)
        {
            bool full = true;
            for (int c = 0; c < BoardSize; c++)
            {
                if (board[r, c] == 0) { full = false; break; }
            }
            fullRows[r] = full;
            if (full) cleared++;
        }

        // Detect full columns
        var fullCols = new bool[BoardSize];
        for (int c = 0; c < BoardSize; c++)
        {
            bool full = true;
            for (int r = 0; r < BoardSize; r++)
            {
                if (board[r, c] == 0) { full = false; break; }
            }
            fullCols[c] = full;
            if (full) cleared++;
        }

        // Clear all cells belonging to any full row or column
        for (int r = 0; r < BoardSize; r++)
        {
            for (int c = 0; c < BoardSize; c++)
            {
                if (fullRows[r] || fullCols[c])
                    board[r, c] = 0;
            }
        }

        return cleared;
    }

    /// <summary>
    /// Heuristic score for a board state.  Higher is better.
    /// +1000 per cleared line, −100 per hole, −10 per bumpiness unit.
    /// </summary>
    public static double EvaluateBoard(int[,] board, int clearedLines)
    {
        double score = clearedLines * 1000.0;
        score -= CountHoles(board) * 100.0;
        score -= CalcBumpiness(board) * 10.0;
        return score;
    }

    /// <summary>
    /// Count empty cells that are surrounded on all 4 sides by filled
    /// cells or board edges (trapped holes).
    /// </summary>
    private static int CountHoles(int[,] board)
    {
        int holes = 0;

        for (int r = 0; r < BoardSize; r++)
        {
            for (int c = 0; c < BoardSize; c++)
            {
                if (board[r, c] != 0)
                    continue;

                bool blockedUp    = r == 0             || board[r - 1, c] != 0;
                bool blockedDown  = r == BoardSize - 1 || board[r + 1, c] != 0;
                bool blockedLeft  = c == 0             || board[r, c - 1] != 0;
                bool blockedRight = c == BoardSize - 1 || board[r, c + 1] != 0;

                if (blockedUp && blockedDown && blockedLeft && blockedRight)
                    holes++;
            }
        }

        return holes;
    }

    /// <summary>
    /// Sum of absolute height differences between adjacent columns.
    /// Column height = index of the highest filled cell (from top),
    /// or 0 if the column is empty.
    /// </summary>
    private static int CalcBumpiness(int[,] board)
    {
        var heights = new int[BoardSize];

        for (int c = 0; c < BoardSize; c++)
        {
            for (int r = 0; r < BoardSize; r++)
            {
                if (board[r, c] != 0)
                {
                    heights[c] = BoardSize - r;
                    break;
                }
            }
        }

        int bumpiness = 0;
        for (int c = 0; c < BoardSize - 1; c++)
            bumpiness += Math.Abs(heights[c] - heights[c + 1]);

        return bumpiness;
    }
}
