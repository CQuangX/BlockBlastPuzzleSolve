namespace BlockBlastSolver;

/// <summary>
/// A single block placement: which block, where, and how many lines it cleared.
/// </summary>
public record Placement(int BlockIndex, int Row, int Col, int LinesCleared);

/// <summary>
/// A complete sequence of placements for all available blocks.
/// </summary>
public class Strategy
{
    public List<Placement> Placements { get; } = [];
    public int TotalLinesCleared { get; set; }
    public double Score { get; set; }
}
