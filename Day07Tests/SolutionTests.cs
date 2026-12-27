using Day07;

namespace Day07Tests;

public class SolutionTests
{
    [Fact]
    public async Task Example_1()
    {
        var inputs = await File.ReadAllLinesAsync("example1.txt");
        var finder = new ShovelFinder(inputs);

        // Hard locations
        Assert.Equal((10606, 13707), finder.GetCoords("A"));
        Assert.Equal((10379, 13888), finder.GetCoords("E"));
        Assert.Equal((9960, 13817), finder.GetCoords("F"));


        // From locations
        Assert.Equal((10623, 13546), finder.GetCoords("B"));
        Assert.Equal((10410, 13777), finder.GetCoords("C"));

        // Between locations
        Assert.Equal((10501, 13717), finder.GetCoords("D"));
        Assert.Equal((10185, 13797), finder.GetCoords("SHOVEL"));
    }

    [Fact]
    public async Task Solution_1()
    {
        var inputs = await File.ReadAllLinesAsync("input.txt");
        var finder = new ShovelFinder(inputs);

        Assert.Equal((10473, 16877), finder.GetCoords("SHOVEL"));
    }

    [Fact]
    public async Task Solution_2()
    {
        var inputs = await File.ReadAllLinesAsync("input.txt");
        var finder = new ShovelFinder(inputs);

        Assert.Equal(340, finder.GetLocations().Count);
        finder.DrawMap();
        
        // Line 1
        // Assert.Equal((11927, 11577), finder.GetCoords("CCKH"));
        // Assert.Equal((12182, 11478), finder.GetCoords("THV"));
    }
}