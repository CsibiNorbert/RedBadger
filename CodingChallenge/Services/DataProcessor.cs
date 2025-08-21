namespace CodingChallenge.Services;

/// <summary>
/// Processes input data according to business rules
/// </summary>
public class DataProcessor : IDataProcessor
{
    /// <summary>
    /// Processes the input data asynchronously
    /// </summary>
    /// <param name="input">The input data to process</param>
    /// <returns>The processed result</returns>
    public async Task<string> ProcessDataAsync(string[] input)
    {
        if (input == null || input.Length == 0)
        {
            return "No input provided";
        }

        // Simulate async processing
        await Task.Delay(100);
        
        var result = ProcessInput(input);
        return result;
    }

    private static string ProcessInput(string[] input)
    {
        if (input.Length == 1)
        {
            return $"Processed single input: {input[0]}";
        }

        var processedItems = input.Select((item, index) => $"Item {index + 1}: {item}");
        return $"Processed {input.Length} items: {string.Join(", ", processedItems)}";
    }
}
