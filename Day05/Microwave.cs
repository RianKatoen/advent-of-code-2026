namespace Day05;

public class Microwave
{
    private Func<long, long>[] _buttons;
    
    public Microwave(IEnumerable<Func<long, long>> buttons)
    {
        _buttons = buttons.ToArray();
    }

    public IEnumerable<long> TurnOn(long startingValue = 0)
    {
        yield return 0;
        
        foreach (var buttonA in _buttons)
            foreach (var buttonB in _buttons)
                foreach (var buttonC in _buttons)
                    yield return buttonC(buttonB(buttonA(startingValue)));
    }
}