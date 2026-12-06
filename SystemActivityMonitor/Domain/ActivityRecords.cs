using System.Text.Json.Serialization;

namespace SystemActivityMonitor.Domain;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(CpuSample), "cpu")]
[JsonDerivedType(typeof(MemorySample), "ram")]
[JsonDerivedType(typeof(KeyboardActivity), "keyboard")]
[JsonDerivedType(typeof(MouseActivity), "mouse")]
[JsonDerivedType(typeof(WindowActivity), "window")]
[JsonDerivedType(typeof(IdlePeriod), "idle")]
[JsonDerivedType(typeof(SessionPeriod), "session")]
public abstract class ActivityRecord
{
    public DateTime Timestamp { get; init; } = DateTime.Now;
    public bool IsIdle { get; set; }
    public abstract ActivityKind Kind { get; }
    public abstract void Accept(IActivityVisitor visitor);
}

public enum ActivityKind
{
    Cpu,
    Memory,
    Keyboard,
    Mouse,
    Window,
    Idle,
    Session
}

public sealed class CpuSample : ActivityRecord
{
    public float UsagePercent { get; init; }

    public override ActivityKind Kind => ActivityKind.Cpu;
    public override void Accept(IActivityVisitor visitor) => visitor.Visit(this);
}

public sealed class MemorySample : ActivityRecord
{
    public long UsedMb { get; init; }
    public long TotalMb { get; init; }

    [JsonIgnore]
    public double UsagePercent => TotalMb == 0 ? 0 : UsedMb * 100.0 / TotalMb;

    public override ActivityKind Kind => ActivityKind.Memory;
    public override void Accept(IActivityVisitor visitor) => visitor.Visit(this);
}

public sealed class KeyboardActivity : ActivityRecord
{
    public int KeyPresses { get; init; }
    public TimeSpan Interval { get; init; }

    public override ActivityKind Kind => ActivityKind.Keyboard;
    public override void Accept(IActivityVisitor visitor) => visitor.Visit(this);
}

public sealed class MouseActivity : ActivityRecord
{
    public int LeftClicks { get; init; }
    public int RightClicks { get; init; }
    public double DistancePx { get; init; }
    public TimeSpan Interval { get; init; }

    public override ActivityKind Kind => ActivityKind.Mouse;
    public override void Accept(IActivityVisitor visitor) => visitor.Visit(this);
}

public enum WindowEventType
{
    Opened,
    Activated,
    Closed
}

public sealed class WindowActivity : ActivityRecord
{
    public WindowEventType EventType { get; init; }
    public string ProcessName { get; init; } = "";
    public string Title { get; init; } = "";
    public TimeSpan FocusDuration { get; set; }

    public override ActivityKind Kind => ActivityKind.Window;
    public override void Accept(IActivityVisitor visitor) => visitor.Visit(this);
}

public sealed class IdlePeriod : ActivityRecord
{
    public DateTime End { get; set; }

    [JsonIgnore]
    public TimeSpan Duration => End - Timestamp;

    public override ActivityKind Kind => ActivityKind.Idle;
    public override void Accept(IActivityVisitor visitor) => visitor.Visit(this);
}

public sealed class SessionPeriod : ActivityRecord
{
    public DateTime LastSeen { get; set; }

    [JsonIgnore]
    public TimeSpan Duration => LastSeen - Timestamp;

    public override ActivityKind Kind => ActivityKind.Session;
    public override void Accept(IActivityVisitor visitor) => visitor.Visit(this);
}
