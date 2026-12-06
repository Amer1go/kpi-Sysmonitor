using SystemActivityMonitor.Collections;
using SystemActivityMonitor.Domain;

namespace SystemActivityMonitor.Services;

public static class DemoDataGenerator
{
    private static readonly (string Process, string Title)[] Apps =
    {
        ("chrome", "YouTube — Google Chrome"),
        ("devenv", "SystemActivityMonitor — Microsoft Visual Studio"),
        ("Telegram", "Telegram"),
        ("firefox", "GitHub — Mozilla Firefox"),
        ("Code", "Program.cs — Visual Studio Code"),
        ("explorer", "Проводник")
    };

    public static void Generate(ActivityHistory history, int days = 7)
    {
        var random = new Random();
        var records = new List<ActivityRecord>();

        for (int d = days; d >= 1; d--)
        {
            DateTime day = DateTime.Today.AddDays(-d);
            DateTime start = day.AddHours(8 + random.Next(0, 3)).AddMinutes(random.Next(0, 60));
            DateTime end = start.AddHours(5 + random.Next(0, 6)).AddMinutes(random.Next(0, 60));
            DateTime idleStart = start.AddHours(3);
            DateTime idleEnd = idleStart.AddMinutes(20 + random.Next(0, 40));

            records.Add(new SessionPeriod { Timestamp = start, LastSeen = end });
            records.Add(new IdlePeriod { Timestamp = idleStart, End = idleEnd });

            for (DateTime t = start; t < end; t = t.AddMinutes(1))
            {
                bool idle = t >= idleStart && t < idleEnd;

                records.Add(new CpuSample
                {
                    Timestamp = t,
                    UsagePercent = idle ? random.Next(2, 10) : random.Next(10, 70),
                    IsIdle = idle
                });
                records.Add(new MemorySample
                {
                    Timestamp = t,
                    UsedMb = 5000 + random.Next(0, 5000),
                    TotalMb = 16384,
                    IsIdle = idle
                });
                records.Add(new KeyboardActivity
                {
                    Timestamp = t,
                    KeyPresses = idle ? 0 : random.Next(20, 200),
                    Interval = TimeSpan.FromMinutes(1),
                    IsIdle = idle
                });
                records.Add(new MouseActivity
                {
                    Timestamp = t,
                    LeftClicks = idle ? 0 : random.Next(2, 30),
                    RightClicks = idle ? 0 : random.Next(0, 4),
                    DistancePx = idle ? 0 : random.Next(500, 8000),
                    Interval = TimeSpan.FromMinutes(1),
                    IsIdle = idle
                });
            }

            DateTime current = start;
            while (current < end)
            {
                if (current >= idleStart && current < idleEnd)
                {
                    current = idleEnd;
                    continue;
                }

                var app = Apps[random.Next(Apps.Length)];
                TimeSpan focus = TimeSpan.FromMinutes(random.Next(3, 40));
                if (current < idleStart && current + focus > idleStart)
                    focus = idleStart - current;
                if (current + focus > end)
                    focus = end - current;

                records.Add(new WindowActivity
                {
                    Timestamp = current,
                    EventType = WindowEventType.Activated,
                    ProcessName = app.Process,
                    Title = app.Title,
                    FocusDuration = focus
                });
                current += focus;
            }
        }

        history.AddRange(records);
    }
}
