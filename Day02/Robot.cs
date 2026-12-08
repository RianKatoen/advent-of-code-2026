using System.Diagnostics;

namespace Day02;

public enum Position
{
    Red = 1,
    Orange = 2,
    Yellow = 3,
    Green = 4,
    Blue = 5,
    Violet = 6
}

public class Robot
{
    private Position[] _program;
    public Robot(string program)
    {
        _program = program
            .ToCharArray()
            .Select(c => c switch
            {
                'r' => Position.Red,
                'o' => Position.Orange,
                'y' => Position.Yellow,
                'g' => Position.Green,
                'b' => Position.Blue,
                'v' => Position.Violet,
                _ => throw new ArgumentException("Unknown position: " + c)
            })
            .ToArray();
    }

    public long Distance { get; private set; }

    public long DetermineDistance(Position currentPosition, Position targetPosition)
    {
        if(currentPosition == targetPosition) 
            return (long)Position.Violet;
        else if(currentPosition < targetPosition)
            return targetPosition - currentPosition;
        else
            return (Position.Violet - currentPosition + 1) + (targetPosition - Position.Red);
    }

    public string PositionToString(Position position) => position switch
    {
        Position.Red => "r",
        Position.Orange => "o",
        Position.Yellow => "y",
        Position.Green => "g",
        Position.Blue => "b",
        Position.Violet => "v",
        _ => throw new ArgumentException("Unknown position: " + position)
    };
    
    public string OptimizeProgram()
    {
        var orderedProgram = _program
            .GroupBy(c => c)
            .ToDictionary(g => g.Key, g => g.Count());
        
        var currentPosition = Position.Red;
        var positions = orderedProgram.Keys.ToList();
        var newProgram = "";
        
        while (positions.Count > 0)
        {
            currentPosition = positions
                .OrderByDescending(p => DetermineDistance(currentPosition, p))
                .First();
               
            positions.Remove(currentPosition);
            var count = orderedProgram[currentPosition];
            var letter = PositionToString(currentPosition);
            for(var i = 0; i < count; i++)
                newProgram += letter;
        }
        
        return newProgram;
    }
    
    public void Run(int maxSteps = int.MaxValue)
    {
        Distance = 0;

        var step = 0;
        var currentPosition = Position.Red;
        foreach (var position in _program)
        {
            if (step++ >= maxSteps)
                return;
            
            Distance += DetermineDistance(currentPosition, position);
            currentPosition = position;
        }
    }
}