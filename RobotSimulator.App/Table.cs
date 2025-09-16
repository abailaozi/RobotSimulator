namespace RobotSimulator.App;

/// <summary>
/// Represents a rectangular table on which a robot can be placed and moved.
/// The table has a defined width and height, and positions are validated against these bounds.
/// </summary>
public sealed class Table
{
    /// <summary>
    /// Gets the width of the table.
    /// </summary>
    public int Width { get; }
    
    /// <summary>
    /// Gets the height of the table.
    /// </summary>
    public int Height { get; }
    
    /// <summary>
    /// Initializes a new instance of the Table class.
    /// </summary>
    /// <param name="width">The width of the table.</param>
    /// <param name="height">The height of the table.</param>
    public Table(int width, int height) 
    { 
        Width = width; 
        Height = height; 
    }

    /// <summary>
    /// Determines whether the specified position is within the table bounds.
    /// </summary>
    /// <param name="p">The position to check.</param>
    /// <returns>
    /// true if the position is within the table bounds (0 <= X < Width and 0 <= Y < Height);
    /// otherwise, false.
    /// </returns>
    public bool IsInside(Position p) =>
        p.X >= 0 && p.Y >= 0 && p.X < Width && p.Y < Height;
}