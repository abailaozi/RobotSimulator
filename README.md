# Robot Simulator

A C# console application that simulates a robot moving on a 5x5 table. The robot can be placed, moved, turned, and report its position based on text commands.

## Features

- **Robot Placement**: Place the robot at any valid position on the table
- **Movement**: Move the robot one step in its current direction
- **Rotation**: Turn the robot left or right (90 degrees)
- **Position Reporting**: Get the current position and direction of the robot
- **Boundary Validation**: Prevents the robot from falling off the table
- **Command Processing**: Supports both file input and interactive command input

## Commands

The simulator supports the following commands:

| Command  | Description                          | Parameters      | Example           |
| -------- | ------------------------------------ | --------------- | ----------------- |
| `PLACE`  | Places the robot on the table        | X, Y, DIRECTION | `PLACE 0,0,NORTH` |
| `MOVE`   | Moves the robot one step forward     | None            | `MOVE`            |
| `LEFT`   | Turns the robot 90 degrees left      | None            | `LEFT`            |
| `RIGHT`  | Turns the robot 90 degrees right     | None            | `RIGHT`           |
| `REPORT` | Reports the robot's current position | None            | `REPORT`          |

### Directions

- `NORTH` - Robot faces up
- `EAST` - Robot faces right
- `SOUTH` - Robot faces down
- `WEST` - Robot faces left

## Getting Started

### Prerequisites

- .NET 9.0 SDK or later
- Windows, macOS, or Linux

### Building and Running

1. **Clone or download the project**

   ```bash
   git clone <repository-url>
   cd RobotSimulator
   ```

2. **Build the solution**

   ```bash
   dotnet build
   ```

3. **Run the application**

   **Interactive mode** (read commands from standard input):

   ```bash
   dotnet run --project RobotSimulator.App
   ```

   **File mode** (read commands from a file):

   ```bash
   dotnet run --project RobotSimulator.App commands.txt
   ```

4. **Run tests**
   ```bash
   dotnet test
   ```

## Usage Examples

### Interactive Mode

```bash
$ dotnet run --project RobotSimulator.App
Enter commands (Ctrl+D/Ctrl+Z to end):
PLACE 0,0,NORTH
MOVE
REPORT
LEFT
MOVE
REPORT
^D
0,1,NORTH
0,1,WEST
```

### File Mode

Create a text file with commands:

```
PLACE 1,2,EAST
MOVE
MOVE
LEFT
MOVE
REPORT
```

Then run:

```bash
dotnet run --project RobotSimulator.App commands.txt
```

Output:

```
3,3,NORTH
```

## Project Structure

```
RobotSimulator/
├── RobotSimulator.App/           # Main application
│   ├── Robot.cs                  # Robot class with movement logic
│   ├── Table.cs                  # Table boundary validation
│   ├── Position.cs               # Position coordinates
│   ├── Direction.cs              # Direction enum and extensions
│   ├── CommandParser.cs          # Command parsing logic
│   ├── CommandProcessor.cs       # Command execution
│   ├── Program.cs                # Application entry point
│   └── commands.txt              # Sample commands file
├── RobotSimulator.Tests/         # Unit tests
│   └── UnitTest1.cs              # Test cases
└── README.md                     # This file
```

## Architecture

The application follows a clean architecture pattern with separation of concerns:

- **Robot**: Core business logic for robot behavior
- **Table**: Boundary validation and constraints
- **CommandParser**: Input parsing and validation
- **CommandProcessor**: Command execution and orchestration
- **Program**: Application entry point and I/O handling

## Key Design Decisions

1. **Immutable Position**: Position is a struct with init-only properties for thread safety
2. **Extension Methods**: Direction operations are implemented as extension methods
3. **Command Pattern**: Commands are parsed and executed through a processor
4. **Boundary Validation**: All movements are validated against table boundaries
5. **Error Handling**: Invalid commands are logged but don't crash the application

## Testing

The project includes comprehensive unit tests covering:

- Robot placement and movement
- Direction changes and calculations
- Command parsing and validation
- Boundary conditions
- Error scenarios

Run tests with:

```bash
dotnet test 
```

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests for new functionality
5. Ensure all tests pass
6. Submit a pull request



## Future Enhancements

- Support for different table sizes
- Multiple robots on the same table
- Obstacle detection and avoidance
- GUI interface
- Command history and undo functionality
