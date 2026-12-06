using System.Collections;
using SystemActivityMonitor.Domain;

namespace SystemActivityMonitor.Collections;

public sealed class ActivityHistory : IActivityAggregate, IEnumerable<ActivityRecord>
{
    private readonly List<ActivityRecord> _records = new();

    public int Count => _records.Count;

    public void Add(ActivityRecord record) => _records.Add(record);

    public void AddRange(IEnumerable<ActivityRecord> records) => _records.AddRange(records);

    public void Clear() => _records.Clear();

    public List<ActivityRecord> ToList() => new(_records);

    public IActivityIterator CreateIterator() => CreateIterator(ActivityFilter.All);

    public IActivityIterator CreateIterator(ActivityFilter filter) =>
        new FilteredActivityIterator(_records.ToArray(), filter);

    public void Accept(IActivityVisitor visitor, ActivityFilter filter)
    {
        var iterator = CreateIterator(filter);
        while (iterator.HasNext())
            iterator.Next().Accept(visitor);
    }

    public IEnumerator<ActivityRecord> GetEnumerator()
    {
        var iterator = CreateIterator();
        while (iterator.HasNext())
            yield return iterator.Next();
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
