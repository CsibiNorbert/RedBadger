# Martian Robots Coding Challenge

## What I Built

I created a console app that simulates robots moving around on a grid (like Mars). The robots follow simple instructions - turn left, turn right, or move forward - and if they try to go off the edge, they fall off and leave a "scent" so other robots don't make the same mistake.

## My Approach

I kept it simple - just a console app with clean code. No UI or over-engineering.

The core logic is straightforward:
- Parse the grid size and robot starting positions
- Execute each instruction one by one
- Track when robots fall off and leave scent markers
- Output the final positions

I used .NET 8 because it's the latest stable version.

## How to Run It

### Prerequisites
- .NET 8 SDK installed

### Quick Test
```bash
# Build everything
dotnet build

# Run with the sample data from the challenge
dotnet run --project CodingChallenge "5 3" "1 1 E" "RFRFRFRF"
```

You should see:
```
Simulation Results:
1 1 E
```

### Interactive Mode
```bash
# Run without arguments to enter data manually
dotnet run --project CodingChallenge
```

### Run Tests
```bash
dotnet test
```

## Input Format
```
5 3           # Grid is 5 wide, 3 tall
1 1 E         # Robot starts at (1,1) facing East
RFRFRFRF      # Instructions: Right, Forward, Right, Forward, etc.
```

## What I Learned

This was a good reminder that the challenge was about clean, readable code that solves the problem.

The scent marker system was interesting to implement - it's a clever way to prevent robots from making the same mistake twice.
