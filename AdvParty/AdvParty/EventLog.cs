using System.Collections;

namespace AdvParty;

public class EventLog: IEnumerable<Event>
{
    private List<Event> _events = new List<Event>();

    public IEnumerator<Event> GetEnumerator()
    {
        return _events.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return _events.GetEnumerator();
    }
    
    public void PrintAllEvents()
    {
        foreach (var newEvent in _events)
        {
            Console.WriteLine($"Type - {newEvent.Type} | {newEvent.Describtion}");
        }
    }

    public void Add(Event newEvent)
    {
        _events.Add(newEvent);
    }

    
}