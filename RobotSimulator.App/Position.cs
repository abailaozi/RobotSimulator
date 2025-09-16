namespace RobotSimulator.App;

/// <summary>
/// Represents a position on the table with X and Y coordinates.
/// </summary>
public struct Position
{
    /// <summary>
    /// Gets the X coordinate of the position.
    /// </summary>
    public int X { get; init; }
    
    /// <summary>
    /// Gets the Y coordinate of the position.
    /// </summary>
    public int Y { get; init; }

    /// <summary>
    /// Initializes a new instance of the Position struct.
    /// </summary>
    /// <param name="x">The X coordinate.</param>
    /// <param name="y">The Y coordinate.</param>
    public Position(int x, int y)
    {
        X = x;
        Y = y;
    }

    /// <summary>
    /// Adds a step offset to the current position and returns a new position.
    /// </summary>
    /// <param name="step">A tuple containing the X and Y offsets to add.</param>
    /// <returns>A new Position with the step applied.</returns>
    public Position Add((int dx, int dy) step) => new Position(X + step.dx, Y + step.dy);
}