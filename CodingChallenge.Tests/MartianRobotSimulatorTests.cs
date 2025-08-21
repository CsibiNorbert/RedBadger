using CodingChallenge.Services;
using Xunit;

namespace CodingChallenge.Tests;

public class MartianRobotSimulatorTests
{
    private readonly IMartianRobotSimulator _simulator;

    public MartianRobotSimulatorTests()
    {
        _simulator = new MartianRobotSimulator();
    }

    [Fact]
    public async Task SimulateAsync_WithValidInput_ReturnsExpectedResults()
    {
        // Arrange - Test case from the challenge
        var input = new[]
        {
            "5 3",
            "1 1 E",
            "RFRFRFRF",
            "3 2 N",
            "FRRFLLFFRRFLL",
            "0 3 W",
            "LLFFFLFLFL"
        };

        // Act
        var result = await _simulator.SimulateAsync(input);

        // Assert
        Assert.Equal(3, result.Length);
        Assert.Equal("1 1 E", result[0]);
        Assert.Equal("3 3 N LOST", result[1]);
        Assert.Equal("2 3 S", result[2]);
    }

    [Fact]
    public async Task SimulateAsync_WithNullInput_ThrowsArgumentException()
    {
        // Arrange
        string[]? input = null;

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _simulator.SimulateAsync(input!));
    }

    [Fact]
    public async Task SimulateAsync_WithEmptyInput_ThrowsArgumentException()
    {
        // Arrange
        var input = Array.Empty<string>();

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _simulator.SimulateAsync(input));
    }

    [Fact]
    public async Task SimulateAsync_WithInvalidGridDimensions_ThrowsArgumentException()
    {
        // Arrange
        var input = new[] { "invalid" };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _simulator.SimulateAsync(input));
    }

    [Fact]
    public async Task SimulateAsync_WithGridDimensionsExceeding50_ThrowsArgumentException()
    {
        // Arrange
        var input = new[] { "51 3" };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _simulator.SimulateAsync(input));
    }

    [Fact]
    public async Task SimulateAsync_WithInvalidRobotPosition_ThrowsArgumentException()
    {
        // Arrange
        var input = new[]
        {
            "5 3",
            "invalid robot position",
            "F" // Need instructions for the robot
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _simulator.SimulateAsync(input));
    }

    [Fact]
    public async Task SimulateAsync_WithInvalidOrientation_ThrowsArgumentException()
    {
        // Arrange
        var input = new[]
        {
            "5 3",
            "1 1 X", // Invalid orientation
            "F" // Need instructions for the robot
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _simulator.SimulateAsync(input));
    }

    [Fact]
    public async Task SimulateAsync_WithInvalidInstruction_ThrowsArgumentException()
    {
        // Arrange
        var input = new[]
        {
            "5 3",
            "1 1 E",
            "FRFX" // Invalid instruction 'X'
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _simulator.SimulateAsync(input));
    }

    [Fact]
    public async Task SimulateAsync_WithInstructionsExceeding100Characters_ThrowsArgumentException()
    {
        // Arrange
        var input = new[]
        {
            "5 3",
            "1 1 E",
            new string('F', 101) // 101 characters
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _simulator.SimulateAsync(input));
    }

    [Fact]
    public async Task SimulateAsync_WithRobotMovingOffGrid_ReturnsLostStatus()
    {
        // Arrange - Use a 0x0 grid so any movement falls off
        var input = new[]
        {
            "0 0",
            "0 0 N",
            "F" // Move north from (0,0) - will fall off since grid is only (0,0)
        };

        // Act
        var result = await _simulator.SimulateAsync(input);

        // Assert
        Assert.Single(result);
        Assert.Equal("0 0 N LOST", result[0]);
    }

    [Fact]
    public async Task SimulateAsync_WithRobotIgnoringInstructionDueToScent_StaysInPlace()
    {
        // Arrange - Use a 0x0 grid
        var input = new[]
        {
            "0 0",
            "0 0 N",
            "F", // First robot falls off and leaves scent
            "0 0 N",
            "F"  // Second robot ignores instruction due to scent
        };

        // Act
        var result = await _simulator.SimulateAsync(input);

        // Assert
        Assert.Equal(2, result.Length);
        Assert.Equal("0 0 N LOST", result[0]);
        Assert.Equal("0 0 N", result[1]); // Second robot stays in place
    }

    [Fact]
    public async Task SimulateAsync_WithComplexMovement_ReturnsCorrectFinalPosition()
    {
        // Arrange
        var input = new[]
        {
            "5 5",
            "2 2 N",
            "LFRFF" // Turn left (W), forward (1,2), right (N), forward (1,3), forward (1,4)
        };

        // Act
        var result = await _simulator.SimulateAsync(input);

        // Assert
        Assert.Single(result);
        Assert.Equal("1 4 N", result[0]); // Should end up at (1,4) facing North
    }
}
