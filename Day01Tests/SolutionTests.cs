using Day01;

namespace Day01Tests;

public class SolutionTests
{
    [Fact]
    public async Task Example_1_1()
    {
        var lines = await File.ReadAllLinesAsync("example.txt");
        Assert.Equal(21, lines.Length);
        
        var ids = lines.Select(long.Parse).ToArray();
        Assert.Equal(21, ids.Length);
        
        Assert.Equal(186_276, Solution.SortAndSift(ids));
    }
    
    [Fact]
    public async Task Solution_1()
    {
        var lines = await File.ReadAllLinesAsync("input.txt");
        Assert.Equal(1977, lines.Length);
        
        var ids = lines.Select(long.Parse).ToArray();
        Assert.Equal(1977, ids.Length);
        
        Assert.Equal(66_505_852, Solution.SortAndSift(ids));
    }
    
    [Fact]
    public async Task Example_2_1()
    {
        var lines = await File.ReadAllLinesAsync("example.txt");
        Assert.Equal(21, lines.Length);
        
        var ids = lines.Select(long.Parse).ToArray();
        Assert.Equal(21, ids.Length);
        
        Assert.Equal(193_050, Solution.SortAndSift(ids, false));
    }

    [Fact]
    public async Task Solution_2()
    {
        var lines = await File.ReadAllLinesAsync("input.txt");
        Assert.Equal(1977, lines.Length);
        
        var ids = lines.Select(long.Parse).ToArray();
        Assert.Equal(1977, ids.Length);
        
        Assert.Equal(192_262_290, Solution.SortAndSift(ids, false));
    }
}