using CodingChallenge.Models;

namespace CodingChallenge.Services;

/// <summary>
/// Simulates the movement of robots on the Martian surface
/// </summary>
public class MartianRobotSimulator : IMartianRobotSimulator
{
    public async Task<string[]> SimulateAsync(string[] input)
    {
        if (input == null || input.Length == 0)
        {
            throw new ArgumentException("Input cannot be null or empty");
        }

        // Simulate async processing
        await Task.Delay(100);

        // Input is already an array of strings, no need to split by newlines
        var lines = input;
        
        if (lines.Length < 1)
        {
            throw new ArgumentException("Invalid input format");
        }

        // Parse grid dimensions
        var gridDimensions = ParseGridDimensions(lines[0]);
        var grid = new Grid(gridDimensions.MaxX, gridDimensions.MaxY);

        var results = new List<string>();
        var currentLine = 1;

        // Process each robot
        while (currentLine < lines.Length)
        {
            if (currentLine + 1 >= lines.Length)
            {
                break; // Need at least 2 lines per robot
            }

            var robot = ParseRobot(lines[currentLine]);
            var instructions = lines[currentLine + 1];

            // Execute instructions
            ExecuteInstructions(robot, instructions, grid);
            
            results.Add(robot.ToString());
            currentLine += 2;
        }

        return results.ToArray();
    }

    private (int MaxX, int MaxY) ParseGridDimensions(string line)
    {
        var parts = line.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 2 || !int.TryParse(parts[0], out var maxX) || !int.TryParse(parts[1], out var maxY))
        {
            throw new ArgumentException($"Invalid grid dimensions: {line}");
        }

        if (maxX > 50 || maxY > 50)
        {
            throw new ArgumentException("Grid dimensions cannot exceed 50");
        }

        return (maxX, maxY);
    }

    private Robot ParseRobot(string line)
    {
        var parts = line.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 3 || !int.TryParse(parts[0], out var x) || !int.TryParse(parts[1], out var y))
        {
            throw new ArgumentException($"Invalid robot position: {line}");
        }

        if (!Enum.TryParse<Orientation>(parts[2], out var orientation))
        {
            throw new ArgumentException($"Invalid orientation: {parts[2]}");
        }

        return new Robot(x, y, orientation);
    }

    private void ExecuteInstructions(Robot robot, string instructions, Grid grid)
    {
        if (instructions.Length >= 100)
        {
            throw new ArgumentException("Instructions cannot exceed 100 characters");
        }

        foreach (var instruction in instructions)
        {
            if (robot.IsLost)
            {
                break; // Robot is already lost, ignore further instructions
            }

            switch (instruction)
            {
                case 'L':
                    TurnLeft(robot);
                    break;
                case 'R':
                    TurnRight(robot);
                    break;
                case 'F':
                    MoveForward(robot, grid);
                    break;
                default:
                    throw new ArgumentException($"Invalid instruction: {instruction}");
            }
        }
    }

    private void TurnLeft(Robot robot)
    {
        robot.Orientation = robot.Orientation switch
        {
            Orientation.N => Orientation.W,
            Orientation.W => Orientation.S,
            Orientation.S => Orientation.E,
            Orientation.E => Orientation.N,
            _ => throw new ArgumentException($"Invalid orientation: {robot.Orientation}")
        };
    }

    private void TurnRight(Robot robot)
    {
        robot.Orientation = robot.Orientation switch
        {
            Orientation.N => Orientation.E,
            Orientation.E => Orientation.S,
            Orientation.S => Orientation.W,
            Orientation.W => Orientation.N,
            _ => throw new ArgumentException($"Invalid orientation: {robot.Orientation}")
        };
    }

    private void MoveForward(Robot robot, Grid grid)
    {
        var newX = robot.X;
        var newY = robot.Y;

        switch (robot.Orientation)
        {
            case Orientation.N:
                newY++;
                break;
            case Orientation.E:
                newX++;
                break;
            case Orientation.S:
                newY--;
                break;
            case Orientation.W:
                newX--;
                break;
        }

        // Check if the new position is within bounds
        if (grid.IsWithinBounds(newX, newY))
        {
            robot.X = newX;
            robot.Y = newY;
        }
        else
        {
            // Check if there's a scent marker at the current position
            if (!grid.HasScentMarker(robot.X, robot.Y))
            {
                // Robot is about to fall off - add scent marker and mark as lost
                grid.AddScentMarker(robot.X, robot.Y);
                robot.IsLost = true;
            }
            // If there's a scent marker, ignore the instruction (robot stays in place)
        }
    }
}
