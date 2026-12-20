using Day06;
using Xunit.Abstractions;

namespace Day06Tests;

public class SolutionTests(ITestOutputHelper output)
{
    [Fact]
    public async Task Example_1()
    {
        var manual = await File.ReadAllLinesAsync("example1.txt");
        var lightGrid = new LightGrid(manual);

        Assert.Equal(3, lightGrid.Size);
        Assert.Equal([2, 3, 4, 7], lightGrid.Corners);
        Assert.Equal([1, 5, 8, 9], lightGrid.Sides);

        Assert.Equal(new Dictionary<(int x, int y), int>
        {
            [(0, 0)] = 2,
            [(1, 0)] = 5,
            [(2, 0)] = 7,
            [(0, 1)] = 9,
            [(1, 1)] = 6,
            [(2, 1)] = 8,
            [(0, 2)] = 4,
            [(1, 2)] = 1,
            [(2, 2)] = 3,
        }, lightGrid.Grid);

        Assert.Equal(6, lightGrid.Center);

        // Rotate.
        lightGrid.Rotate();
        Assert.Equal(7, lightGrid.Grid[(0, 0)]);
        Assert.Equal(8, lightGrid.Grid[(1, 0)]);
        Assert.Equal(6, lightGrid.Center);
        
        // Rotate.
        lightGrid.Rotate();
        Assert.Equal(3, lightGrid.Grid[(0, 0)]);
        Assert.Equal(1, lightGrid.Grid[(1, 0)]);
        Assert.Equal(6, lightGrid.Center);
        
        // Rotate.
        lightGrid.Rotate();
        Assert.Equal(4, lightGrid.Grid[(0, 0)]);
        Assert.Equal(9, lightGrid.Grid[(1, 0)]);
        Assert.Equal(6, lightGrid.Center);
    }

    [Fact]
    public async Task Solution_1()
    {
        var manual = await File.ReadAllLinesAsync("input.txt");
        var lightGrid = new LightGrid(manual);

        Assert.Equal(41, lightGrid.Size);
        Assert.Equal([530, 927, 950, 1648], lightGrid.Corners);

        Assert.Equal(513, lightGrid.Center);
    }

    [Fact]
    public async Task Solution_2()
    {
        var manual = await File.ReadAllLinesAsync("input.txt");
        var lightGrid = new LightGrid(manual);

        Assert.Equal(41, lightGrid.Size);
        Assert.Equal([530, 927, 950, 1648], lightGrid.Corners);

        var noTries = 0;
        var correct = false;
        var flipped = false;
        (int x, int y) coord1, coord2, coord3;
        
        do
        {
            if (flipped)
            {
                lightGrid.Flip();
                lightGrid.Rotate();
                flipped = false;
            }
            else
            {
                lightGrid.Flip();
                flipped = true;
            } 
            
            coord1 = lightGrid.GetLight(1);
            coord2 = lightGrid.GetLight(2);
            coord3 = lightGrid.GetLight(3);
        
            // Expected scale from AoC
            // The light with ID 1 goes at coordinates 47,30.
            // The light with ID 2 goes at coordinates 29,59.
            // The light with ID 3 goes at coordinates 56,35.
            var dx12 = 47 - 29;
            var dx13 = 47 - 56;
            var dx23 = 29 - 56;
            
            correct = dx12 == coord1.x - coord2.x && dx13 == coord1.x - coord3.x && dx23 == coord2.x - coord3.x;
            
            noTries++;
        } while(!correct && noTries < 100);
        Assert.True(correct);
        
        // Expected scale from AoC
        // The light with ID 1 goes at coordinates 47,30.
        // The light with ID 2 goes at coordinates 29,59.
        // The light with ID 3 goes at coordinates 56,35.

        var deltaX = 47 - coord1.x;
        var deltaY = 30 - coord1.y;

        var coord2026 = lightGrid.GetLight(2026);
        coord2026 = (coord2026.x + deltaX, coord2026.y + deltaY);
        
        Assert.Equal((45, 36), coord2026);
    }
}