namespace CodingChallenge.Services;

/// <summary>
/// Defines the contract for processing data
/// </summary>
public interface IDataProcessor
{
    /// <summary>
    /// Processes the input data asynchronously
    /// </summary>
    /// <param name="input">The input data to process</param>
    /// <returns>The processed result</returns>
    Task<string> ProcessDataAsync(string[] input);
}
