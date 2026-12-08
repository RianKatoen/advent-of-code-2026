using Day03;

namespace Day03Tests;

public class SolutionTests
{
    [Fact]
    public async Task Solution_1()
    {
        var lines = await File.ReadAllLinesAsync("input.txt");
        var map = new Map(lines);
        
        Assert.Equal(288, map.CountSquares());
    }
    
    [Fact]
    public async Task Solution_2()
    {
        var lines = await File.ReadAllLinesAsync("input.txt");
        var map = new Map(lines);
        
        Assert.Equal(1_164, map.CountSquares(true));
    }
    
    [Fact]
    public async Task Example_1_01()
    {
        var lines = await File.ReadAllLinesAsync("map01.txt");
        var map = new Map(lines);
        
        Assert.Equal(5, map.Size);
        Assert.Equal(4, map.NoTrees);
        Assert.Equal(1, map.CountSquares());
    }
    
    [Fact]
    public async Task Example_1_02()
    {
        var lines = await File.ReadAllLinesAsync("map02.txt");
        var map = new Map(lines);
        
        Assert.Equal(5, map.Size);
        Assert.Equal(4, map.NoTrees);
        Assert.Equal(1, map.CountSquares());
    }
    
    [Fact]
    public async Task Example_1_03()
    {
        var lines = await File.ReadAllLinesAsync("map03.txt");
        var map = new Map(lines);
        
        Assert.Equal(5, map.Size);
        Assert.Equal(4, map.NoTrees);
        Assert.Equal(1, map.CountSquares());
    }
    
    [Fact]
    public async Task Example_1_04()
    {
        var lines = await File.ReadAllLinesAsync("map04.txt");
        var map = new Map(lines);
        
        Assert.Equal(5, map.Size);
        Assert.Equal(16, map.NoTrees);
        Assert.Equal(1, map.CountSquares());
    }
    
    [Fact]
    public async Task Example_1_05()
    {
        var lines = await File.ReadAllLinesAsync("map05.txt");
        var map = new Map(lines);
        
        Assert.Equal(4, map.Size);
        Assert.Equal(8, map.NoTrees);
        Assert.Equal(2, map.CountSquares());
    }
    
    [Fact]
    public async Task Example_1_06()
    {
        var lines = await File.ReadAllLinesAsync("map06.txt");
        var map = new Map(lines);
        
        Assert.Equal(5, map.Size);
        Assert.Equal(7, map.NoTrees);
        Assert.Equal(2, map.CountSquares());
    }
    
    [Fact]
    public async Task Example_1_07()
    {
        var lines = await File.ReadAllLinesAsync("map07.txt");
        var map = new Map(lines);
        
        Assert.Equal(2, map.CountSquares());
    }
    
    [Fact]
    public async Task Example_1_08()
    {
        var lines = await File.ReadAllLinesAsync("map08.txt");
        var map = new Map(lines);
        
        Assert.Equal(2, map.CountSquares());
    }
    
    [Fact]
    public async Task Example_1_09()
    {
        var lines = await File.ReadAllLinesAsync("map09.txt");
        var map = new Map(lines);
        
        Assert.Equal(5, map.CountSquares());
    }
    
    [Fact]
    public async Task Example_1_10()
    {
        var lines = await File.ReadAllLinesAsync("map10.txt");
        var map = new Map(lines);
        
        Assert.Equal(30, map.CountSquares());
    }
    
    [Fact]
    public async Task Example_2_01()
    {
        var lines = await File.ReadAllLinesAsync("map21.txt");
        var map = new Map(lines);
        
        Assert.Equal(1, map.CountSquares(true));
    }
    
    [Fact]
    public async Task Example_2_02()
    {
        var lines = await File.ReadAllLinesAsync("map22.txt");
        var map = new Map(lines);
        
        Assert.Equal(1, map.CountSquares(true));
    }
    
    [Fact]
    public async Task Example_2_03()
    {
        var lines = await File.ReadAllLinesAsync("map23.txt");
        var map = new Map(lines);
        
        Assert.Equal(1, map.CountSquares(true));
    }
    
    [Fact]
    public async Task Example_2_04()
    {
        var lines = await File.ReadAllLinesAsync("map24.txt");
        var map = new Map(lines);
        
        Assert.Equal(1, map.CountSquares(true));
    }
    
    [Fact]
    public async Task Example_2_05()
    {
        var lines = await File.ReadAllLinesAsync("map25.txt");
        var map = new Map(lines);
        
        Assert.Equal(6, map.CountSquares(true));
    }
    
    [Fact]
    public async Task Example_2_06()
    {
        var lines = await File.ReadAllLinesAsync("map26.txt");
        var map = new Map(lines);
        
        Assert.Equal(6, map.CountSquares(true));
    }
    
    [Fact]
    public async Task Example_2_09()
    {
        var lines = await File.ReadAllLinesAsync("map27.txt");
        var map = new Map(lines);
        
        Assert.Equal(5, map.CountSquares(true));
    }
    
    [Fact]
    public async Task Example_2_08()
    {
        var lines = await File.ReadAllLinesAsync("map28.txt");
        var map = new Map(lines);
        
        Assert.Equal(196, map.CountSquares(true));
    }
}