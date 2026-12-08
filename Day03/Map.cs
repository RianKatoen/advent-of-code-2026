namespace Day03;

public class Map
{
    public int Size { get; }
    public int NoTrees => _trees.Count;
    private List<(int, int)> _trees = [];
    
    public Map(string[] map)
    {
        var y = 0;
        foreach (var line in map)
        {
            var chars= line.ToCharArray();
            var x = 0;
            foreach (var c in chars)
            {
                if(c == '#')
                    _trees.Add((x, y));
                x++;
            }
            y++;
        }

        Size = y;
    }
    
    public int CountSquares(bool includingRotations = false)
    {
        var squares = new List<((int, int), (int, int))>();
        foreach (var (x, y) in _trees)
            for (var u = 1; x + u <= Size; u++)
            {
                if(_trees.Contains((x + u, y + u)) &&
                   _trees.Contains((x + u, y)) &&
                   _trees.Contains((x, y + u)))
                    squares.Add(((x, y), (x + u, y + u)));

                if (includingRotations)
                {
                    for (var v = 1; y + v <= Size; v++)
                    {
                        if(_trees.Contains((x + u, y + v)) &&
                           _trees.Contains((x - v, y + u)) &&
                           _trees.Contains((x + (u-v), y + u + v)))
                            squares.Add(((x, y), (x + (u-v), y + u + v)));
                    }
                }
            }
        
        return squares.Distinct().Count();
    }
}