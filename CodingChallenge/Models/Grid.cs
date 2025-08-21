namespace CodingChallenge.Models;

/// <summary>
/// Represents the rectangular grid of the Martian surface
/// </summary>
public class Grid
{
    public int MaxX { get; }
    public int MaxY { get; }
    private readonly HashSet<(int, int)> _scentMarkers;

    public Grid(int maxX, int maxY)
    {
        MaxX = maxX;
        MaxY = maxY;
        _scentMarkers = new HashSet<(int, int)>();
    }

    /// <summary>
    /// Checks if a position is within the grid boundaries
    /// </summary>
    public bool IsWithinBounds(int x, int y)
    {
        return x >= 0 && x <= MaxX && y >= 0 && y <= MaxY;
    }

    /// <summary>
    /// Adds a scent marker at the specified position
    /// </summary>
    public void AddScentMarker(int x, int y)
    {
        _scentMarkers.Add((x, y));
    }

    /// <summary>
    /// Checks if there's a scent marker at the specified position
    /// </summary>
    public bool HasScentMarker(int x, int y)
    {
        return _scentMarkers.Contains((x, y));
    }
}
