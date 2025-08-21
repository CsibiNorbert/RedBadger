namespace CodingChallenge.Models;

/// <summary>
/// Represents a robot on the Martian surface
/// </summary>
public class Robot
{
    public int X { get; set; }
    public int Y { get; set; }
    public Orientation Orientation { get; set; }
    public bool IsLost { get; set; }

    public Robot(int x, int y, Orientation orientation)
    {
        X = x;
        Y = y;
        Orientation = orientation;
        IsLost = false;
    }

    public override string ToString()
    {
        var result = $"{X} {Y} {Orientation}";
        if (IsLost)
        {
            result += " LOST";
        }
        return result;
    }
}

/// <summary>
/// Represents the four cardinal directions
/// </summary>
public enum Orientation
{
    N, // North
    E, // East
    S, // South
    W  // West
}
