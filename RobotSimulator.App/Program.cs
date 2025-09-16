// See https://aka.ms/new-console-template for more information
using RobotSimulator.App;

// Create a 5x5 table and initialize the robot and command processor
var table = new Table(5, 5);
var robot = new Robot(table);
var processor = new CommandProcessor(robot);

IEnumerable<string> lines;

// Determine input source: file or standard input
if (args.Length > 0 && File.Exists(args[0]))
{
    // Read commands from file
    lines = File.ReadAllLines(args[0]);
}
else
{
    // Read commands from standard input
    Console.WriteLine("Enter commands (Ctrl+D/Ctrl+Z to end):");
    lines = ReadFromStdIn();
}

// Process each command line
foreach (var line in lines)
{
    var output = processor.Process(line);
    if (!string.IsNullOrEmpty(output)) Console.WriteLine(output);
}

/// <summary>
/// Reads lines from standard input until EOF is reached.
/// </summary>
/// <returns>An enumerable of input lines.</returns>
static IEnumerable<string> ReadFromStdIn()
{
    string? line;
    while ((line = Console.ReadLine()) is not null)
        yield return line;
}