using Day04;

namespace Day04Tests;

public class SolutionTests
{
    [Fact]
    public async Task Solution_1()
    {
        var lines = await File.ReadAllLinesAsync("input.txt");
        var barcodes = new BarcodeCollection(lines);
        var optimizer = new BarcodeOptimizer();
        var instructions = barcodes
            .Select(b => (barcode: b, instructions: optimizer.OptimizeInstructions(b)));

        foreach (var (barcode, instruction) in instructions)
            if (instruction.Length == 0)
                Assert.Equal([BarcodeColor.Red], barcode);

        Assert.Equal(7_920, instructions
            .Select(b => b.instructions.Length).Sum());
    }
    
    
    [Fact]
    public async Task Solution_2()
    {
        var lines = await File.ReadAllLinesAsync("input.txt");
        var line = string.Concat(lines);
        var barcode = BarcodeCollection.FromChars(line);

        Assert.Equal(20_000, barcode.Length);
        
        var optimizer = new BarcodeOptimizer();
        var instructions = optimizer.OptimizeInstructions(barcode);
        
        Assert.Equal(1_912, instructions.Length); }

    [Theory]
    [InlineData(0, "rgb")]
    [InlineData(1, "vr")]
    [InlineData(2, "o?yv?")]
    [InlineData(3, "?vbg")]
    [InlineData(4, "b")]
    [InlineData(5, "?")]
    public async Task Example_1(int ix, string barcode)
    {
        var lines = await File.ReadAllLinesAsync("example1.txt");
        var barcodes = new BarcodeCollection(lines);

        Assert.Equal(6, barcodes.Count);
        Assert.Equal(10, barcodes[0].Length);
        Assert.Equal(BarcodeColor.Red, barcodes[0][0]);
        Assert.Equal(BarcodeColor.Unknown, barcodes[1][0]);

        var optimizer = new BarcodeOptimizer();
        var instructions = optimizer.OptimizeInstructions(barcodes[ix]);
        var expectedInstructions = BarcodeCollection.FromChars(barcode);

        Assert.Equal(expectedInstructions, instructions);
    }

    [Fact]
    public async Task Faulty_1()
    {
        var optimizer = new BarcodeOptimizer();
        var barcode = optimizer.OptimizeInstructions("ry?g");
        Assert.Equal(BarcodeCollection.FromChars("ry?g"), barcode);
    }

    [Fact]
    public async Task Example_2()
    {
        var lines = await File.ReadAllLinesAsync("example2.txt");
        var line = string.Concat(lines);
        var barcode = BarcodeCollection.FromChars(line);

        Assert.Equal(70, barcode.Length);
        
        var optimizer = new BarcodeOptimizer();
        var instructions = optimizer.OptimizeInstructions(barcode);
        
        Assert.Equal(16, instructions.Length);
        Assert.Equal(BarcodeCollection.FromChars("rrovbrgog?yy?vro"), instructions);
    }
}