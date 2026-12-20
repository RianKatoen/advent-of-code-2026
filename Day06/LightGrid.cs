namespace Day06;

public class LightGrid
{
    private readonly Dictionary<int, List<int>> _lights;
    private Dictionary<(int x, int y), int> _grid = [];

    public LightGrid(string[] manual)
    {
        _lights = new Dictionary<int, List<int>>();
        foreach (var line in manual)
        {
            var parts = line.Split('-');
            var first = int.Parse(parts[0]);
            foreach (var rest in parts[1].Split(','))
            {
                var second = int.Parse(rest);
                if (!_lights.ContainsKey(first))
                    _lights[first] = [second];
                else
                    _lights[first].Add(second);

                if (_lights.ContainsKey(second))
                    _lights[second].Add(first);
                else
                    _lights[second] = [first];
            }
        }

        BuildGrid();
    }

    public List<int> Corners => _lights
        .Where(x => x.Value.Count == 2)
        .Select(x => x.Key)
        .OrderBy(x => x)
        .ToList();

    public List<int> Sides => _lights
        .Where(x => x.Value.Count == 3)
        .Select(x => x.Key)
        .OrderBy(x => x)
        .ToList();

    public int Size =>
        (int)Math.Sqrt(_lights.Keys.Count);

    public int Center =>
        _grid[(Size / 2, Size / 2)];

    public Dictionary<(int x, int y), int> Grid => _grid
        .Select(x => x)
        .ToDictionary(x => x.Key, x => x.Value);

    public (int x, int y) GetLight(int light) => _grid.First(l => l.Value == light).Key;

    public void Rotate()
    {
        var newGrid = new Dictionary<(int x, int y), int>();
        for (var x = 0; x < Size; x++)
        for (var y = 0; y < Size; y++)
        {
            newGrid[(y, Size - x - 1)] = _grid[(x, y)];
        }
        
        _grid = newGrid;
    }

    public void Flip()
    {
        var newGrid = new Dictionary<(int x, int y), int>();
        for (var x = 0; x < Size; x++)
        for (var y = 0; y < Size; y++)
        {
            newGrid[(x, y)] = _grid[(Size - x - 1, y)];
        }
        
        _grid = newGrid;
    }
    
    private void BuildGrid()
    {
        var grid = new Dictionary<(int x, int y), int>();

        // Initialize, otherwise this is continuously called.
        var size = Size;
        var corners = Corners;
        var sides = Sides;

        // First corner.
        var previousLight = grid[(0, 0)] = corners[0];
        // Top line.
        for (var x = 1; x < size; x++)
        {
            var light = _lights[previousLight]
                .Where(l => corners.Contains(l) || sides.Contains(l))
                .FirstOrDefault(l => !grid.ContainsValue(l));

            previousLight = grid[(x, 0)] = light;
        }

        for (var y = 1; y < size; y++)
        {
            // Side
            for (var x = 0; x < size; x++)
            {
                previousLight = grid[(x, y - 1)];

                var lights = _lights[previousLight];
                var newLight = lights.FirstOrDefault(l => !grid.ContainsValue(l));
                if (newLight == 0)
                    throw new KeyNotFoundException(
                        $"Can't find [{x}, {y}]. [{previousLight}, {string.Join(',', lights)}]");

                grid[(x, y)] = newLight;
            }
        }

        _grid = grid;
    }
}