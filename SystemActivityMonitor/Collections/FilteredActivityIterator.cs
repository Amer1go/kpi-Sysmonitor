using SystemActivityMonitor.Domain;

namespace SystemActivityMonitor.Collections;

public sealed class FilteredActivityIterator : IActivityIterator
{
    private readonly ActivityRecord[] _items;
    private readonly ActivityFilter _filter;
    private int _position = -1;

    public FilteredActivityIterator(ActivityRecord[] items, ActivityFilter filter)
    {
        _items = items;
        _filter = filter;
    }

    public bool HasNext() => FindNext(_position) >= 0;

    public ActivityRecord Next()
    {
        int next = FindNext(_position);
        if (next < 0)
            throw new InvalidOperationException("Записей больше нет.");

        _position = next;
        return _items[_position];
    }

    public void Reset() => _position = -1;

    private int FindNext(int from)
    {
        for (int i = from + 1; i < _items.Length; i++)
        {
            if (_filter.Matches(_items[i]))
                return i;
        }
        return -1;
    }
}
