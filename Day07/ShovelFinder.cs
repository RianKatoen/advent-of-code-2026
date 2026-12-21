using System.ComponentModel.Design;

namespace Day07;

public class ShovelFinder
{
    private Dictionary<string, (int x, int y)> _locations;

    public ShovelFinder(string[] instructions)
    {
        _locations = new Dictionary<string, (int x, int y)>();

        // Hard locations
        foreach (var instruction in instructions.Where(s => s.Contains(" is at ")))
        {
            var info = instruction.Split(" is at ");
            var location = info[0].Trim();
            var coords = info[1].Split(",").Select(i => i.Trim()).Select(int.Parse).ToArray();
            _locations.TryAdd(location, (coords[0], coords[1]));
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
            .GroupBy(t => t.location)
            .ToDictionary(x => x.Key, x => x.First().Item2);

        var betweenInstructions = instructions
            .Where(s => s.Contains(" is between "))
            .Select(s => s.Split(" is between "))
            .Select(s => (s[0].Trim(), s[1].Split(" and ").Select(s => s.Trim()).ToArray()))
            .GroupBy(t => t.Item1)
            .ToDictionary(t => t.Key, t =>
            {
                var item = t.First();
                return (first: item.Item2[0], second: item.Item2[1]);
            });

        var n = 0;
        var threshold = 1e3;
        var change = true;
        do
        {
            change = false;
            // From locations.
            var newFromInstructions = new Dictionary<string, (string from, (int x, int y))>();
            foreach (var (location, instruction) in fromInstructions)
            {
                if (_locations.TryGetValue(instruction.from, out var coordsFrom))
                {
                    change = true;
                    _locations[location] = (coordsFrom.x + instruction.delta.x, coordsFrom.y + instruction.delta.y);
                }
                else
                    newFromInstructions.Add(location, instruction);
            }

            fromInstructions = newFromInstructions;

            // Between locations.
            var newBetweenInstructions = new Dictionary<string, (string first, string second)>();
            foreach (var (location, instruction) in betweenInstructions)
            {
                if (_locations.TryGetValue(instruction.first, out var from) &&
                    _locations.TryGetValue(instruction.second, out var to))
                {
                    change = true;
                    _locations[location] = ((to.x + from.x) / 2, (to.y + from.y) / 2);
                }
                else
                    newBetweenInstructions.Add(location, instruction);
            }

            betweenInstructions = newBetweenInstructions;

            n++;
        } while (change && n < threshold && (fromInstructions.Any() || betweenInstructions.Any()));
        
        if(n >= threshold)
            throw new Exception($"Shovel finder exceeded threshold");
    }

    public (int x, int y) GetCoords(string location) =>
        _locations.TryGetValue(location, out var coords) ? (coords.x, coords.y) : (-1, -1);
}