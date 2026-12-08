namespace Day01;

public class Solution
{
    public static long SortAndSift(IEnumerable<long> ids, bool descending = true)
    {
        var counters = ids
            .GroupBy(id => id)
            .ToDictionary(g => g.Key, g => g.Count());
        
        var orderedCounters = descending
            ? counters.OrderByDescending(g => g.Value)
            : counters.OrderBy(g => g.Value);

        long result = 1;
        foreach (var (id, _) in orderedCounters.Take(3))
            result *= id;
        
        return result;
    }
}