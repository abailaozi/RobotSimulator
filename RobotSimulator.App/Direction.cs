namespace RobotSimulator.App;

/// <summary>
/// Represents the four cardinal directions that a robot can face.
/// </summary>
public enum Direction
{
    /// <summary>
    /// North direction (up on the table).
    /// </summary>
    North = 0,
    
    /// <summary>
    /// East direction (right on the table).
    /// </summary>
    East = 1,
    
    /// <summary>
    /// South direction (down on the table).
    /// </summary>
    South = 2,
    
    /// <summary>
    /// West direction (left on the table).
    /// </summary>
    West = 3  
}

/// <summary>
/// Provides extension methods for the Direction enum to handle rotation and movement.
/// </summary>
public static class DirectionOps
{
    /// <summary>
    /// Turns the direction 90 degrees to the left (counter-clockwise).
    /// </summary>
    /// <param name="d">The current direction.</param>
    /// <returns>The new direction after turning left.</returns>
    public static Direction TurnLeft(this Direction d) => (Direction)(((int)d + 3) % 4);
    
    /// <summary>
    /// Turns the direction 90 degrees to the right (clockwise).
    /// </summary>
    /// <param name="d">The current direction.</param>
    /// <returns>The new direction after turning right.</returns>
    public static Direction TurnRight(this Direction d) => (Direction)(((int)d + 1) % 4);

    /// <summary>
    /// Gets the step offset (dx, dy) for moving one unit in the specified direction.
    /// </summary>
    /// <param name="d">The direction to move.</param>
    /// <returns>A tuple containing the X and Y offsets for movement.</returns>
    public static (int dx, int dy) Step(this Direction d) => d switch
    {
        Direction.North => (0, 1),   // Move up (Y increases)
        Direction.East => (1, 0),    // Move right (X increases)
        Direction.South => (0, -1),  // Move down (Y decreases)
        Direction.West => (-1, 0),   // Move left (X decreases)
        _ => (0, 0)                  // Default case (should never occur)
    };
}