namespace Day04;

public class BarcodeCollection : List<BarcodeColor[]>
{
    public static BarcodeColor[] FromChars(IEnumerable<char> c)
        => c.Select(FromChar).ToArray();

    public static BarcodeColor FromChar(char c)
        => c switch
        {
            '?' => BarcodeColor.Unknown,
            'r' => BarcodeColor.Red,
            'o' => BarcodeColor.Orange,
            'y' => BarcodeColor.Yellow,
            'g' => BarcodeColor.Green,
            'b' => BarcodeColor.Blue,
            'v' => BarcodeColor.Violet,
            _ => throw new ArgumentOutOfRangeException()
        };

    public BarcodeCollection(string[] barcodes)
    {
        foreach (var line in barcodes)
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            Add(FromChars(line));
        }
    }
}