namespace BlockBlastSolver;

public class PuzzleState
{
    public int[,] Grid { get; set; } = new int[8, 8];

    public List<Block> AvailableBlocks { get; set; } = [];
}
