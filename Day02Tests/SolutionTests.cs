using Day02;

namespace Day02Tests;

public class SolutionTests
{
    [Fact]
    public async Task Solution_1()
    {
        var program = await File.ReadAllTextAsync("input.txt");
        var robot = new Robot(program);
        
        robot.Run();
        Assert.Equal(3625, robot.Distance);
    }
    
    [Fact]
    public void Example_1_1()
    {
        var robot = new Robot("obbvb");
        
        robot.Run(1);
        Assert.Equal(1, robot.Distance);
        
        robot.Run(2);
        Assert.Equal(4, robot.Distance);
        
        robot.Run(3);
        Assert.Equal(10, robot.Distance);
        
        robot.Run(4);
        Assert.Equal(11, robot.Distance);
        
        robot.Run(5);
        Assert.Equal(16, robot.Distance);
    }
    
    [Theory]
    [InlineData("roygbv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    public void Example_1_2(string program, int expectedDistance)
    {
        var robot = new Robot(program);
        
        robot.Run();
        Assert.Equal(expectedDistance, robot.Distance);
    }
}