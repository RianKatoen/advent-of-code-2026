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
        Assert.Equal(3_625, robot.Distance);
    }
    
    [Fact]
    public async Task Solution_2()
    {
        var program = await File.ReadAllTextAsync("input.txt");
        var robot = new Robot(program);
        var optimizedRobot = new Robot(robot.OptimizeProgram());
        
        optimizedRobot.Run();
        Assert.Equal(6_007, optimizedRobot.Distance);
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
    
    [Theory]
    [InlineData("rybryb", "rrbbyy", 32)]
    [InlineData("vrvbvg", "rvvvbg", 33)]
    [InlineData("groovyyoyo", null, 55)]
    [InlineData("roygbvroygbvroygbv", null, 103)]
    public void Example_2_1(string program, string? optimizedProgram, int expectedDistance)
    {
        var robot = new Robot(program);
        if(optimizedProgram is not null)
            Assert.Equal(optimizedProgram, robot.OptimizeProgram());
        
        var optimizedRobot = new Robot(robot.OptimizeProgram());
        optimizedRobot.Run();
        
        Assert.Equal(expectedDistance, optimizedRobot.Distance);
    }
}