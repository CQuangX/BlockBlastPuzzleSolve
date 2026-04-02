namespace BlockBlastSolver;

public static class Solver
{
    private const int BoardSize = 8;

    /// <summary>
    /// Find every valid way to place all <paramref name="blocks"/> on
    /// <paramref name="board"/>, trying every permutation order and
    /// every legal position.  After each placement the board is copied,
    /// full rows/columns are cleared, and the search continues with the
    /// updated board.
    /// </summary>
    public static List<Strategy> FindAllStrategies(int[,] board, List<Block> blocks)
    {
        var results = new List<Strategy>();
        var used = new bool[blocks.Count];
        var current = new List<Placement>();

        Search(board, blocks, used, current, 0, results);

        return results;
    }

    private static void Search(
        int[,] board,
        List<Block> blocks,
        bool[] used,
        List<Placement> current,
        int totalCleared,
        List<Strategy> results)
    {
        // All blocks placed → record this strategy
        if (current.Count == blocks.Count)
        {
            var strategy = new Strategy { TotalLinesCleared = totalCleared };
            strategy.Placements.AddRange(current);
            results.Add(strategy);
            return;
        }

        // Try each unused block (generates all permutations)
        for (int i = 0; i < blocks.Count; i++)
        {
            if (used[i])
                continue;

            var shape = blocks[i].Shape;

            // Try every position on the board
            for (int row = 0; row < BoardSize; row++)
            {
                for (int col = 0; col < BoardSize; col++)
                {
                    if (!BoardLogic.CanPlace(board, shape, row, col))
                        continue;

                    // Place block and clear lines on a copy
                    var next = BoardLogic.PlaceBlock(board, shape, row, col);
                    int cleared = BoardLogic.ClearLines(next);

                    used[i] = true;
                    current.Add(new Placement(i, row, col, cleared));

                    Search(next, blocks, used, current, totalCleared + cleared, results);

                    current.RemoveAt(current.Count - 1);
                    used[i] = false;
                }
            }
        }
    }

    /// <summary>
    /// Replay a strategy on a board copy and return the heuristic score.
    /// </summary>
    public static double ScoreStrategy(int[,] board, List<Block> blocks, Strategy strategy)
    {
        var sim = (int[,])board.Clone();
        foreach (var p in strategy.Placements)
        {
            sim = BoardLogic.PlaceBlock(sim, blocks[p.BlockIndex].Shape, p.Row, p.Col);
            BoardLogic.ClearLines(sim);
        }
        return BoardLogic.EvaluateBoard(sim, strategy.TotalLinesCleared);
    }

    /// <summary>
    /// Score every strategy and return the top <paramref name="count"/>
    /// sorted by descending score.  Each strategy's <see cref="Strategy.Score"/>
    /// property is populated before returning.
    /// </summary>
    public static List<Strategy> GetBestStrategies(
        int[,] board,
        List<Block> blocks,
        List<Strategy> strategies,
        int count = 10)
    {
        foreach (var s in strategies)
            s.Score = ScoreStrategy(board, blocks, s);

        return strategies
            .OrderByDescending(s => s.Score)
            .Take(count)
            .ToList();
    }
}
