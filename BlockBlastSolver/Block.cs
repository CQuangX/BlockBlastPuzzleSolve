namespace BlockBlastSolver;

public class Block
{
    public int[,] Shape { get; }

    public int Width => Shape.GetLength(1);

    public int Height => Shape.GetLength(0);

    public Block(int[,] shape)
    {
        Shape = shape;
    }
}
