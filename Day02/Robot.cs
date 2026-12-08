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
    public void Run(int maxSteps = int.MaxValue)
    {
        Distance = 0;

        var step = 0;
        var currentPosition = Position.Red;
        foreach (var position in _program)
        {
            if (step++ >= maxSteps)
                return;
            
            if(currentPosition == position)
                Distance += (long)Position.Violet;
            else if(currentPosition < position)
                Distance += position - currentPosition;
            else
                Distance += (Position.Violet - currentPosition + 1) + (position - Position.Red);
            
            currentPosition = position;
        }
    }
}