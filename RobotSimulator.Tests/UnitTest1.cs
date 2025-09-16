using RobotSimulator.App;

namespace RobotSimulator.Tests;

public class RobotSimulatorTests
{
    private readonly Table _table;
    private readonly Robot _robot;
    private readonly CommandProcessor _processor;

    public RobotSimulatorTests()
    {
        _table = new Table(5, 5);
        _robot = new Robot(_table);
        _processor = new CommandProcessor(_robot);
    }

    [Fact]
    public void Robot_ShouldNotBePlacedInitially()
    {
        // Arrange & Act
        // Robot is created in constructor

        // Assert
        Assert.False(_robot.IsPlaced);
    }

    [Fact]
    public void Place_ValidPosition_ShouldPlaceRobot()
    {
        // Arrange
        var x = 2;
        var y = 3;
        var direction = Direction.North;

        // Act
        _robot.Place(x, y, direction);

        // Assert
        Assert.True(_robot.IsPlaced);
        Assert.Equal(x, _robot.Position.X);
        Assert.Equal(y, _robot.Position.Y);
        Assert.Equal(direction, _robot.Direction);
    }

    [Fact]
    public void Place_InvalidPosition_ShouldNotPlaceRobot()
    {
        // Arrange
        var x = 6; // Outside table bounds
        var y = 3;
        var direction = Direction.North;

        // Act
        _robot.Place(x, y, direction);

        // Assert
        Assert.False(_robot.IsPlaced);
    }

    [Fact]
    public void Move_WhenNotPlaced_ShouldNotMove()
    {
        // Arrange
        // Robot is not placed

        // Act
        _robot.Move();

        // Assert
        Assert.False(_robot.IsPlaced);
    }

    [Fact]
    public void Move_WhenPlaced_ShouldMoveInCorrectDirection()
    {
        // Arrange
        _robot.Place(2, 2, Direction.North);

        // Act
        _robot.Move();

        // Assert
        Assert.Equal(2, _robot.Position.X);
        Assert.Equal(3, _robot.Position.Y);
    }

    [Fact]
    public void Move_ToInvalidPosition_ShouldNotMove()
    {
        // Arrange
        _robot.Place(4, 4, Direction.North);

        // Act
        _robot.Move();

        // Assert
        Assert.Equal(4, _robot.Position.X);
        Assert.Equal(4, _robot.Position.Y); // Should not move outside table
    }

    [Fact]
    public void TurnLeft_ShouldChangeDirectionCorrectly()
    {
        // Arrange
        _robot.Place(2, 2, Direction.North);

        // Act
        _robot.TurnLeft();

        // Assert
        Assert.Equal(Direction.West, _robot.Direction);
    }

    [Fact]
    public void TurnRight_ShouldChangeDirectionCorrectly()
    {
        // Arrange
        _robot.Place(2, 2, Direction.North);

        // Act
        _robot.TurnRight();

        // Assert
        Assert.Equal(Direction.East, _robot.Direction);
    }

    [Fact]
    public void Report_WhenNotPlaced_ShouldReturnEmptyString()
    {
        // Arrange
        // Robot is not placed

        // Act
        var result = _robot.Report();

        // Assert
        Assert.Equal("", result);
    }

    [Fact]
    public void Report_WhenPlaced_ShouldReturnCorrectPosition()
    {
        // Arrange
        _robot.Place(2, 3, Direction.South);

        // Act
        var result = _robot.Report();

        // Assert
        Assert.Equal("2,3,SOUTH", result);
    }

    [Fact]
    public void CommandParser_ParsePlaceCommand_ShouldReturnCorrectTuple()
    {
        // Arrange
        var command = "PLACE 1,2,NORTH";

        // Act
        var result = CommandParser.Parse(command);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("PLACE", result.Value.command);
        Assert.Equal(new[] { "1", "2", "NORTH" }, result.Value.args);
    }

    [Fact]
    public void CommandParser_ParseMoveCommand_ShouldReturnCorrectTuple()
    {
        // Arrange
        var command = "MOVE";

        // Act
        var result = CommandParser.Parse(command);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("MOVE", result.Value.command);
        Assert.Empty(result.Value.args);
    }

    [Fact]
    public void CommandParser_ParseInvalidCommand_ShouldReturnNull()
    {
        // Arrange
        var command = "INVALID";

        // Act
        var result = CommandParser.Parse(command);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void TryParseDirection_ValidDirection_ShouldReturnTrue()
    {
        // Arrange
        var direction = "NORTH";

        // Act
        var result = CommandParser.TryParseDirection(direction, out var parsedDirection);

        // Assert
        Assert.True(result);
        Assert.Equal(Direction.North, parsedDirection);
    }

    [Fact]
    public void TryParseDirection_InvalidDirection_ShouldReturnFalse()
    {
        // Arrange
        var direction = "INVALID";

        // Act
        var result = CommandParser.TryParseDirection(direction, out var parsedDirection);

        // Assert
        Assert.False(result);
        Assert.Equal(Direction.North, parsedDirection); // Should be set to default
    }

    [Fact]
    public void CommandProcessor_ProcessPlaceCommand_ShouldPlaceRobot()
    {
        // Arrange
        var command = "PLACE 2,3,EAST";

        // Act
        var result = _processor.Process(command);

        // Assert
        Assert.Null(result); // PLACE command doesn't return output
        Assert.True(_robot.IsPlaced);
        Assert.Equal(2, _robot.Position.X);
        Assert.Equal(3, _robot.Position.Y);
        Assert.Equal(Direction.East, _robot.Direction);
    }

    [Fact]
    public void CommandProcessor_ProcessReportCommand_ShouldReturnPosition()
    {
        // Arrange
        _robot.Place(1, 1, Direction.South);
        var command = "REPORT";

        // Act
        var result = _processor.Process(command);

        // Assert
        Assert.Equal("1,1,SOUTH", result);
    }

    [Fact]
    public void CommandProcessor_ProcessInvalidCommand_ShouldReturnNull()
    {
        // Arrange
        var command = "INVALID";

        // Act
        var result = _processor.Process(command);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void Direction_Step_ShouldReturnCorrectOffset()
    {
        // Arrange & Act & Assert
        Assert.Equal((0, 1), Direction.North.Step());
        Assert.Equal((1, 0), Direction.East.Step());
        Assert.Equal((0, -1), Direction.South.Step());
        Assert.Equal((-1, 0), Direction.West.Step());
    }

    [Fact]
    public void Direction_TurnLeft_ShouldRotateCorrectly()
    {
        // Arrange & Act & Assert
        Assert.Equal(Direction.West, Direction.North.TurnLeft());
        Assert.Equal(Direction.North, Direction.East.TurnLeft());
        Assert.Equal(Direction.East, Direction.South.TurnLeft());
        Assert.Equal(Direction.South, Direction.West.TurnLeft());
    }

    [Fact]
    public void Direction_TurnRight_ShouldRotateCorrectly()
    {
        // Arrange & Act & Assert
        Assert.Equal(Direction.East, Direction.North.TurnRight());
        Assert.Equal(Direction.South, Direction.East.TurnRight());
        Assert.Equal(Direction.West, Direction.South.TurnRight());
        Assert.Equal(Direction.North, Direction.West.TurnRight());
    }

    [Fact]
    public void Table_IsInside_ShouldValidateCorrectly()
    {
        // Arrange
        var table = new Table(5, 5);

        // Act & Assert
        Assert.True(table.IsInside(new Position(0, 0)));
        Assert.True(table.IsInside(new Position(4, 4)));
        Assert.False(table.IsInside(new Position(5, 5)));
        Assert.False(table.IsInside(new Position(-1, 0)));
        Assert.False(table.IsInside(new Position(0, -1)));
    }

    [Fact]
    public void Position_Add_ShouldCalculateCorrectly()
    {
        // Arrange
        var position = new Position(2, 3);
        var step = (1, -1);

        // Act
        var result = position.Add(step);

        // Assert
        Assert.Equal(3, result.X);
        Assert.Equal(2, result.Y);
    }
}
