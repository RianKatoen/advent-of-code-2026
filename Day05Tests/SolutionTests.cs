using Day05;

namespace Day05Tests;

public class SolutionTests
{
    [Fact]
    public void Solution_1()
    {
        var microwave = new Microwave([
            i => i * 9,
            i => i / 10,
            i =>
            {
                var s = i.ToString().ToCharArray();
                for (var ix = 0; ix < s.Length; ix++)
                    if (s[ix] == '1')
                        s[ix] = '9';

                var newS = new string(s);
                return long.Parse(newS);
            },
            i => i * 10 + 9,
            i =>
            {
                var s = i.ToString().ToCharArray();
                for (var ix = 0; ix < s.Length; ix++)
                    if (s[ix] == '0')
                        s[ix] = '6';

                var newS = new string(s);
                return long.Parse(newS);
            },
            i => i * 8,
            i => i * 10 + 2,
            i => i / 3,
            i =>
            {
                var octal = Convert.ToString(i, 8);
                return long.Parse(octal);
            }
        ]);

        Assert.Equal(24_948, microwave.TurnOn(noButtons: 3).Distinct().Sum());
    }

    [Fact]
    public void Example_1()
    {
        var microwave = new Microwave([
            i => i * 10 + 9,
            i => i * 9,
            i => i / 2,
            i =>
            {
                var s = i.ToString().ToCharArray();
                for (var ix = 0; ix < s.Length; ix++)
                    if (s[ix] == '1')
                        s[ix] = '9';

                var newS = new string(s);
                return long.Parse(newS);
            },
            i =>
            {
                var octal = Convert.ToString(i, 8);
                return long.Parse(octal);
            },
            i => i / 10
        ]);

        Assert.Equal(4_268, microwave.TurnOn(noButtons: 3).Distinct().Sum());
    }
    
    [Fact]
    public void Example_2()
    {
        var microwave = new Microwave([
            i => i * 10 + 9,
            i => i * 9,
            i => i / 2,
            i =>
            {
                var s = i.ToString().ToCharArray();
                for (var ix = 0; ix < s.Length; ix++)
                    if (s[ix] == '1')
                        s[ix] = '9';
                
                var newS = new string(s);
                return long.Parse(newS);
            },
            i =>
            {
                var octal = Convert.ToString(i, 8);
                return long.Parse(octal);
            },
            i => i / 10
        ]);

        Assert.Equal(35_332_647, microwave.TurnOn().Distinct().Sum());
    }
    
    [Fact]
    public void Solution_2()
    {
        var microwave = new Microwave([
            i => i * 9,
            i => i / 10,
            i =>
            {
                var s = i.ToString().ToCharArray();
                for (var ix = 0; ix < s.Length; ix++)
                    if (s[ix] == '1')
                        s[ix] = '9';

                var newS = new string(s);
                return long.Parse(newS);
            },
            i => i * 10 + 9,
            i =>
            {
                var s = i.ToString().ToCharArray();
                for (var ix = 0; ix < s.Length; ix++)
                    if (s[ix] == '0')
                        s[ix] = '6';

                var newS = new string(s);
                return long.Parse(newS);
            },
            i => i * 8,
            i => i * 10 + 2,
            i => i / 3,
            i =>
            {
                var octal = Convert.ToString(i, 8);
                return long.Parse(octal);
            }
        ]);

        var list = microwave.TurnOn().ToList();
        Assert.Equal(37_933_554, list.Distinct().Sum());
    }
}