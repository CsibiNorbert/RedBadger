using CodingChallenge.Services;

namespace CodingChallenge;

public class Program
{
    public static async Task<int> Main(string[] args)
    {
        try
        {
            var simulator = new MartianRobotSimulator();
            
            // If no command line arguments, run interactive mode
            if (args.Length == 0)
            {
                await RunInteractiveMode(simulator);
            }
            else
            {
                // Process command line arguments
                var result = await simulator.SimulateAsync(args);
                DisplayResults(result);
            }
            
            return 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            return 1;
        }
    }

    private static async Task RunInteractiveMode(IMartianRobotSimulator simulator)
    {
        Console.WriteLine("Martian Robot Simulator");
        Console.WriteLine("=======================");
        Console.WriteLine();
        
        var inputLines = new List<string>();
        
        // Get grid dimensions
        Console.WriteLine("Enter grid dimensions (e.g., '5 3'):");
        var gridInput = Console.ReadLine();
        if (string.IsNullOrEmpty(gridInput))
        {
            Console.WriteLine("Invalid input. Exiting.");
            return;
        }
        inputLines.Add(gridInput);
        
        Console.WriteLine();
        Console.WriteLine("Enter robot data (position, orientation, and instructions):");
        Console.WriteLine("Format: 'X Y O' for position/orientation, then instructions on next line");
        Console.WriteLine("Type 'done' on a new line to finish input and run simulation");
        Console.WriteLine();
        
        // Get robot data
        var lineCount = 0;
        while (true)
        {
            Console.Write($"Line {lineCount + 2}: ");
            var line = Console.ReadLine();
            
            if (line?.Trim().ToLower() == "done")
            {
                break;
            }
            
            if (!string.IsNullOrEmpty(line))
            {
                inputLines.Add(line);
                lineCount++;
            }
        }
        
        // Check if we have complete robot data (even number of lines after grid dimensions)
        if ((inputLines.Count - 1) % 2 != 0)
        {
            Console.WriteLine("Warning: Incomplete robot data. Last robot may be missing instructions.");
        }
        
        Console.WriteLine();
        Console.WriteLine("Running simulation...");
        Console.WriteLine();
        
        // Run simulation
        var result = await simulator.SimulateAsync(inputLines.ToArray());
        DisplayResults(result);
    }

    private static void DisplayResults(string[] results)
    {
        Console.WriteLine("Simulation Results:");
        Console.WriteLine("==================");
        foreach (var robotResult in results)
        {
            Console.WriteLine(robotResult);
        }
    }
}
