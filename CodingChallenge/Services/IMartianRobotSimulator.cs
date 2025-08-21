namespace CodingChallenge.Services;

/// <summary>
/// Defines the contract for simulating Martian robot movements
/// </summary>
public interface IMartianRobotSimulator
{
    /// <summary>
    /// Simulates the movement of robots on Mars based on input data
    /// </summary>
    /// <param name="input">Array of input strings containing grid dimensions and robot data</param>
    /// <returns>Array of robot final positions and status</returns>
    Task<string[]> SimulateAsync(string[] input);
}
