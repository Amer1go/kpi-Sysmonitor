using SystemActivityMonitor.Domain;

namespace SystemActivityMonitor.Visitors;

public sealed class UptimeByDayVisitor : ActivityVisitorBase
{
    public SortedDictionary<DateTime, TimeSpan> Uptime { get; } = new();
    public SortedDictionary<DateTime, TimeSpan> Idle { get; } = new();

    public TimeSpan AverageUptime =>
        Uptime.Count == 0 ? TimeSpan.Zero : TimeSpan.FromTicks(Uptime.Values.Sum(t => t.Ticks) / Uptime.Count);

    public override void Visit(SessionPeriod period) => AddTo(Uptime, period.Timestamp.Date, period.Duration);

    public override void Visit(IdlePeriod period) => AddTo(Idle, period.Timestamp.Date, period.Duration);

    public TimeSpan IdleOn(DateTime day) => Idle.TryGetValue(day, out TimeSpan time) ? time : TimeSpan.Zero;

    private static void AddTo(SortedDictionary<DateTime, TimeSpan> target, DateTime day, TimeSpan value)
    {
        target.TryGetValue(day, out TimeSpan current);
        target[day] = current + value;
    }
}
