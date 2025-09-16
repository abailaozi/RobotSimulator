using System.Globalization;

namespace RobotSimulator.App;

/// <summary>
/// Processes robot commands by parsing them and executing the corresponding robot actions.
/// </summary>
public sealed class CommandProcessor
{
    private readonly Robot _robot;
    
    /// <summary>
    /// Initializes a new instance of the CommandProcessor class.
    /// </summary>
    /// <param name="robot">The robot instance to control.</param>
    public CommandProcessor(Robot robot) => _robot = robot;

    /// <summary>
    /// Processes a command line and executes the corresponding robot action.
    /// </summary>
    /// <param name="line">The command line to process.</param>
    /// <returns>
    /// A string containing the output of the command (e.g., robot position for REPORT command),
    /// or null if the command produces no output or is invalid.
    /// </returns>
    public string? Process(string line)
    {
        var parsed = CommandParser.Parse(line);
        if (parsed is null)
        {
            Console.Error.WriteLine($"Invalid command: {line}");
            return null;
        }

        var (command, args) = parsed.Value;
        switch (command)
        {
            case "PLACE":
                // Parse and validate PLACE command parameters
                if (int.TryParse(args[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var x) &&
                    int.TryParse(args[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var y) &&
                    CommandParser.TryParseDirection(args[2], out var dir))
                {
                    _robot.Place(x, y, dir);
                }
                else
                {
                    Console.Error.WriteLine($"Invalid PLACE parameters: {line}");
                }
                break;

            case "MOVE":   _robot.Move(); break;
            case "LEFT":   _robot.TurnLeft(); break;
            case "RIGHT":  _robot.TurnRight(); break;
            case "REPORT": return _robot.Report();
        }

        return null;
    }
}