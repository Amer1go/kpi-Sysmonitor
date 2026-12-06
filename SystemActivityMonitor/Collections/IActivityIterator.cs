using SystemActivityMonitor.Domain;

namespace SystemActivityMonitor.Collections;

public interface IActivityIterator
{
    bool HasNext();
    ActivityRecord Next();
    void Reset();
}

public interface IActivityAggregate
{
    IActivityIterator CreateIterator();
    IActivityIterator CreateIterator(ActivityFilter filter);
}
