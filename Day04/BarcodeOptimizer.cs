namespace Day04;

public class BarcodeOptimizer
{
    public BarcodeColor[] OptimizeInstructions(string barcode)
        => OptimizeInstructions(BarcodeCollection.FromChars(barcode));
    
    public BarcodeColor[] OptimizeInstructions(BarcodeColor[] barcodes)
    {
        // This is a bit crude I guess...
        for (var length = 1; length < barcodes.Length; length++)
        {
            // Now try and match all remaining colors to the "length" template.
            var solution = barcodes[..length];
            var weAllGood = true;
            if (length == 16)
                weAllGood = true;
            
            for (var j = length; j < barcodes.Length; j++)
            {
                var i = j % length;

                if (barcodes[j] == BarcodeColor.Unknown)
                    continue;
                
                if (solution[i] == BarcodeColor.Unknown)
                    solution[i] = barcodes[j];
                
                if (solution[i] == barcodes[j])
                    continue;
                
                weAllGood = false;
                break;
            }

            if (weAllGood)
                return solution;
        }

        return barcodes;
    }
}