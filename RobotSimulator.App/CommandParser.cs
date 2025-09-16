using System.Globalization;

namespace RobotSimulator.App;

/// <summary>
/// Provides functionality to parse robot commands from text input.
/// </summary>
public static class CommandParser
{
    /// <summary>
    /// Parses a command line and returns the command type and arguments.
    /// </summary>
    /// <param name="line">The command line to parse.</param>
    /// <returns>
    /// A tuple containing the command name and arguments, or null if the command is invalid.
    /// </returns>
    public static (string command, string[] args)? Parse(string line)
    {
        if (string.IsNullOrWhiteSpace(line)) return null;
        var trimmed = line.Trim().ToUpperInvariant();

        // Handle PLACE command with parameters
        if (trimmed.StartsWith("PLACE "))
        {
            var parts = trimmed.Substring("PLACE ".Length).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (parts.Length == 3) return ("PLACE", parts);
            return null;
        }
        
        // Handle simple commands without parameters
        return trimmed switch
        {
            "MOVE" => ("MOVE", Array.Empty<string>()),
            "LEFT" => ("LEFT", Array.Empty<string>()),
            "RIGHT" => ("RIGHT", Array.Empty<string>()),
            "REPORT" => ("REPORT", Array.Empty<string>()),
            _ => null
        };
    }

    /// <summary>
    /// Attempts to parse a direction string into a Direction enum value.
    /// </summary>
    /// <param name="direction">The direction string to parse (e.g., "NORTH", "EAST", etc.).</param>
    /// <param name="d">When this method returns, contains the parsed Direction value if successful, or Direction.North if failed.</param>
    /// <returns>true if the direction was successfully parsed; otherwise, false.</returns>
    public static bool TryParseDirection(string direction, out Direction d)
    {
        switch (direction)
        {
            case "NORTH": d = Direction.North; return true;
            case "EAST": d = Direction.East; return true;
            case "SOUTH": d = Direction.South; return true;
            case "WEST": d = Direction.West; return true;
            default: d = Direction.North; return false;
        }
    }
}