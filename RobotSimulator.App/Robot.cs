namespace RobotSimulator.App;

/// <summary>
/// Represents a robot that can be placed on a table and moved around.
/// The robot can only move when it has been placed on the table.
/// </summary>
public sealed class Robot
{
    private readonly Table _table;
    
    /// <summary>
    /// Gets a value indicating whether the robot has been placed on the table.
    /// </summary>
    public bool IsPlaced { get; private set; }
    
    /// <summary>
    /// Gets the current position of the robot on the table.
    /// </summary>
    public Position Position { get; private set; }
    
    /// <summary>
    /// Gets the current direction the robot is facing.
    /// </summary>
    public Direction Direction { get; private set; }

    /// <summary>
    /// Initializes a new instance of the Robot class.
    /// </summary>
    /// <param name="table">The table on which the robot will be placed.</param>
    public Robot(Table table) => _table = table;
    
    /// <summary>
    /// Places the robot on the table at the specified position and direction.
    /// The robot will only be placed if the position is within the table bounds.
    /// </summary>
    /// <param name="x">The X coordinate on the table.</param>
    /// <param name="y">The Y coordinate on the table.</param>
    /// <param name="direction">The direction the robot should face.</param>
    public void Place(int x, int y, Direction direction)
    {
        var p = new Position(x, y);
        if (_table.IsInside(p))
        {
            Position = p;
            Direction = direction;
            IsPlaced = true;
        }
    }
    
    /// <summary>
    /// Moves the robot one step in its current direction.
    /// The robot will only move if it has been placed and the new position is within table bounds.
    /// </summary>
    public void Move()
    {
        if (!IsPlaced) return;
        var step = Direction.Step();
        var newPosition = Position.Add(step);
        if (_table.IsInside(newPosition))
        {
            Position = newPosition;
        }
    }
    
    /// <summary>
    /// Turns the robot 90 degrees to the left (counter-clockwise).
    /// The robot will only turn if it has been placed.
    /// </summary>
    public void TurnLeft()
    {
        if (!IsPlaced) return;
        Direction = Direction.TurnLeft();
    }
    
    /// <summary>
    /// Turns the robot 90 degrees to the right (clockwise).
    /// The robot will only turn if it has been placed.
    /// </summary>
    public void TurnRight()
    {
        if (!IsPlaced) return;
        Direction = Direction.TurnRight();
    }
    
    /// <summary>
    /// Reports the current position and direction of the robot.
    /// </summary>
    /// <returns>
    /// A string containing the robot's position and direction in the format "X,Y,DIRECTION",
    /// or an empty string if the robot has not been placed.
    /// </returns>
    public string Report() => IsPlaced ? $"{Position.X},{Position.Y},{Direction.ToString().ToUpper()}" : "";
}