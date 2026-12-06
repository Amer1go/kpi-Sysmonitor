using SystemActivityMonitor.Domain;

namespace SystemActivityMonitor.Collections;

public sealed class ActivityFilter
{
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    public IReadOnlySet<ActivityKind>? Kinds { get; init; }
    public bool ExcludeIdle { get; init; }

    public static ActivityFilter All { get; } = new();

    public static ActivityFilter OfKind(params ActivityKind[] kinds) =>
        new() { Kinds = new HashSet<ActivityKind>(kinds) };

    public bool Matches(ActivityRecord record)
    {
        if (From.HasValue && record.Timestamp < From.Value) return false;
        if (To.HasValue && record.Timestamp > To.Value) return false;
        if (Kinds != null && !Kinds.Contains(record.Kind)) return false;
        if (ExcludeIdle && record.IsIdle) return false;
        return true;
    }
}
