using System.Reflection.Metadata.Ecma335;

namespace Day05;

public class Microwave
{
    private Func<long, long>[] _buttons;

    public Microwave(IEnumerable<Func<long, long>> buttons)
    {
        _buttons = buttons.ToArray();
    }

    public IEnumerable<long> TurnOn(int noButtons = 0)
    {
        int buttonsPressed = 0;
        HashSet<long> previousResults = [0];
        HashSet<long> results = [0];


        do
        {
            buttonsPressed++;
            HashSet<long> newResults = [];

            foreach (var button in _buttons)
            foreach (var result in previousResults)
            {
                var val = button(result);
                if (val >= 10_000)
                    val = result;

                if (noButtons > 0 || results.Add(val))
                    newResults.Add(val);
            }

            if (buttonsPressed == noButtons)
            {
                results = newResults;
                previousResults = [];
            }
            else
            {
                previousResults = newResults;
            }
        } while (previousResults.Count > 0);

        return results;
    }
}