using System.ComponentModel.Design;
using System.Drawing;
using SkiaSharp;

namespace Day07;

public class ShovelFinder
{
    private Dictionary<string, (int x, int y)> _locations;
    private List<string> _unknowns;

    public ShovelFinder(string[] instructions)
    {
        _locations = new Dictionary<string, (int x, int y)>();
        
        // Hard locations
        foreach (var instruction in instructions.Where(s => s.Contains(" is at ")))
        {
            var info = instruction.Split(" is at ");
            var location = info[0].Trim();
            var coords = info[1].Split(",").Select(i => i.Trim()).Select(int.Parse).ToArray();
            _locations.Add(location, (coords[0], coords[1]));
        }

        var fromInstructions = instructions
            .Where(s => s.Contains(" from"))
            .Select(s => s.Split(" is "))
            .Select(s =>
            {
                var location = s[0].Trim();
                var info = s[1].Split(" from ");
                var coords = info[0].Split(",").Select(i => i.Trim()).Select(int.Parse).ToArray();
                var from = info[1].Trim();

                return (location, (from, delta: (x: coords[0], y: coords[1])));
            })
            .ToList();

        var betweenInstructions = instructions
            .Where(s => s.Contains(" is between "))
            .Select(s => s.Split(" is between "))
            .Select(s => (s[0].Trim(), s[1].Split(" and ").Select(s => s.Trim()).ToArray()))
            .Select(s => (location: s.Item1, (first: s.Item2[0], second: s.Item2[1])))
            .ToList();

        var n = 0;
        var threshold = 1e3;
        var change = true;
        do
        {
            change = false;
            // From locations.
            var newFromInstructions = new List<(string, (string from, (int x, int y)))>();
            foreach (var (location, instruction) in fromInstructions)
            {
                if (_locations.TryGetValue(instruction.from, out var coordsFrom))
                {
                    change = true;
                    _locations.Add(location, (coordsFrom.x + instruction.delta.x, coordsFrom.y + instruction.delta.y));
                }
                else if (_locations.TryGetValue(location, out var coordsTo))
                {
                    change = true;
                    _locations.Add(instruction.from, (coordsTo.x - instruction.delta.x, coordsTo.y - instruction.delta.y));
                }
                else
                    newFromInstructions.Add((location, instruction));
            }

            fromInstructions = newFromInstructions;

            // Between locations.
            var newBetweenInstructions = new List<(string, (string first, string second))>();
            foreach (var (location, instruction) in betweenInstructions)
            {
                if (_locations.TryGetValue(instruction.first, out var from) &&
                    _locations.TryGetValue(instruction.second, out var to))
                {
                    change = true;
                    _locations.Add(location, ((to.x + from.x) / 2, (to.y + from.y) / 2));
                }
                else if (_locations.TryGetValue(location, out var toFirst) &&
                         _locations.TryGetValue(instruction.first, out var fromFirst))
                {
                    change = true;
                    _locations.Add(instruction.second, (2 * toFirst.x - fromFirst.x, 2 * toFirst.y - fromFirst.y));
                }
                else if (_locations.TryGetValue(location, out var fromSecond) &&
                         _locations.TryGetValue(instruction.second, out var toSecond))
                {
                    change = true;
                    _locations.Add(instruction.first, (2 * fromSecond.x - toSecond.x, 2 * fromSecond.y - toSecond.y));
                }
                else
                    newBetweenInstructions.Add((location, instruction));
            }

            betweenInstructions = newBetweenInstructions;

            n++;
        } while (change && n < threshold && (fromInstructions.Any() || betweenInstructions.Any()));
        
          
        
        if (n >= threshold)
            throw new Exception($"Shovel finder exceeded threshold");
    }

    public (int x, int y) GetCoords(string location) =>
        _locations.TryGetValue(location, out var coords) ? (coords.x, coords.y) : (-1, -1);

    public List<(string location, (int x, int y) coords)> GetLocations()
        => _locations.Select(x => (x: x.Key, y: x.Value)).ToList();

    public void DrawMap()
    {
        var locations = GetLocations();
        var min = (x: locations.Select(l => l.coords.x).Min(), y: locations.Select(l => l.coords.y).Min());
        var max = (x: locations.Select(l => l.coords.x).Max(), y: locations.Select(l => l.coords.y).Max());

        var sizeX = max.x - min.x + 1;
        var sizeY = max.y - min.y + 1;

        using var bitmap = new SKBitmap(sizeX + 100, sizeY + 100);
        using var canvas = new SKCanvas(bitmap);
        using var font = new SKFont(SKTypeface.Default, 32);
        using var paint = new SKPaint { Color = SKColors.Black, IsAntialias = true };
        
        canvas.Clear(SKColors.White);
        foreach (var location in locations)
        {
            canvas.DrawText("X", location.coords.x - min.x, location.coords.y - min.y + 50, font, paint);
        }

        using var data = bitmap.Encode(SKEncodedImageFormat.Png, 100);
        using var stream = File.Create("dots.png");
        data.SaveTo(stream);
    }
}