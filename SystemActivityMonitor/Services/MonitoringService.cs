using SystemActivityMonitor.Collections;
using SystemActivityMonitor.Domain;
using SystemActivityMonitor.Factories;

namespace SystemActivityMonitor.Services;

public sealed class MonitoringService : IMonitoringService
{
    private readonly ActivityHistory _history;
    private readonly IStorageService _storage;
    private readonly System.Windows.Forms.Timer _timer = new();

    private ICpuReader? _cpu;
    private IMemoryReader? _memory;
    private IInputReader? _input;
    private IWindowReader? _windows;

    private TimeSpan _interval;
    private TimeSpan _idleThreshold;
    private SessionPeriod? _session;
    private IdlePeriod? _currentIdle;
    private WindowActivity? _activeWindow;
    private Dictionary<int, WindowInfo> _openWindows = new();
    private DateTime _lastSave;

    private int _totalKeys;
    private int _totalClicks;
    private double _totalDistance;

    public event Action<MonitorSnapshot>? Updated;
    public event Action<string, string>? Log;

    public bool IsRunning => _timer.Enabled;

    public MonitoringService(ActivityHistory history, IStorageService storage)
    {
        _history = history;
        _storage = storage;
        _timer.Tick += (sender, e) => Tick();
    }

    public void Start(IMonitorFactory factory, TimeSpan interval, TimeSpan idleThreshold)
    {
        if (IsRunning)
            return;

        _cpu = factory.CreateCpuReader();
        _memory = factory.CreateMemoryReader();
        _input = factory.CreateInputReader();
        _windows = factory.CreateWindowReader();

        _interval = interval;
        _idleThreshold = idleThreshold;
        _totalKeys = 0;
        _totalClicks = 0;
        _totalDistance = 0;
        _currentIdle = null;
        _activeWindow = null;
        _openWindows = _windows.GetOpenWindows().ToDictionary(w => w.ProcessId);

        DateTime now = DateTime.Now;
        _session = new SessionPeriod { Timestamp = now, LastSeen = now };
        _history.Add(_session);
        _lastSave = now;

        _input.Start();
        _timer.Interval = (int)interval.TotalMilliseconds;
        _timer.Start();

        Log?.Invoke("Система", $"Мониторинг запущен ({factory.Name})");
    }

    public void Stop()
    {
        if (!IsRunning)
            return;

        _timer.Stop();
        DateTime now = DateTime.Now;

        CloseActiveWindow(now);
        if (_currentIdle != null)
        {
            _currentIdle.End = now;
            _currentIdle = null;
        }
        if (_session != null)
            _session.LastSeen = now;

        _input?.Stop();
        _storage.Save(_history);

        Log?.Invoke("Система", "Мониторинг остановлен, данные сохранены");
    }

    private void Tick()
    {
        if (_cpu == null || _memory == null || _input == null || _windows == null || _session == null)
            return;

        DateTime now = DateTime.Now;
        bool idle = UpdateIdle(now, _input, _session);

        float cpu = _cpu.ReadUsage();
        MemoryInfo memory = _memory.Read();
        InputCounters input = _input.TakeCounters();

        _history.Add(new CpuSample { Timestamp = now, UsagePercent = cpu, IsIdle = idle });
        _history.Add(new MemorySample { Timestamp = now, UsedMb = memory.UsedMb, TotalMb = memory.TotalMb, IsIdle = idle });
        _history.Add(new KeyboardActivity { Timestamp = now, KeyPresses = input.KeyPresses, Interval = _interval, IsIdle = idle });
        _history.Add(new MouseActivity
        {
            Timestamp = now,
            LeftClicks = input.LeftClicks,
            RightClicks = input.RightClicks,
            DistancePx = input.DistancePx,
            Interval = _interval,
            IsIdle = idle
        });

        _totalKeys += input.KeyPresses;
        _totalClicks += input.LeftClicks + input.RightClicks;
        _totalDistance += input.DistancePx;

        string activeTitle = UpdateActiveWindow(now, idle, _windows);
        UpdateOpenWindows(now, _windows);

        _session.LastSeen = now;

        if (now - _lastSave >= TimeSpan.FromMinutes(5))
        {
            _storage.Save(_history);
            _lastSave = now;
        }

        Updated?.Invoke(new MonitorSnapshot(
            cpu, memory.UsedMb, memory.TotalMb,
            _totalKeys, _totalClicks, _totalDistance,
            activeTitle, idle));
    }

    private bool UpdateIdle(DateTime now, IInputReader input, SessionPeriod session)
    {
        TimeSpan idleTime = input.GetIdleTime();
        bool idle = idleTime >= _idleThreshold;

        if (idle && _currentIdle == null)
        {
            DateTime start = now - idleTime;
            if (start < session.Timestamp)
                start = session.Timestamp;

            _currentIdle = new IdlePeriod { Timestamp = start, End = now };
            _history.Add(_currentIdle);
            CloseActiveWindow(start);
            Log?.Invoke("Простой", "Пользователь отошёл от компьютера");
        }
        else if (idle && _currentIdle != null)
        {
            _currentIdle.End = now;
        }
        else if (!idle && _currentIdle != null)
        {
            _currentIdle.End = now;
            Log?.Invoke("Простой", $"Пользователь вернулся, простой {_currentIdle.Duration.ToString(@"hh\:mm\:ss")}");
            _currentIdle = null;
        }

        return idle;
    }

    private string UpdateActiveWindow(DateTime now, bool idle, IWindowReader windows)
    {
        WindowInfo? info = windows.GetActiveWindow();
        if (info == null)
            return "—";

        if (idle)
            return info.Title;

        bool changed = _activeWindow == null
            || _activeWindow.ProcessName != info.ProcessName
            || _activeWindow.Title != info.Title;

        if (changed)
        {
            CloseActiveWindow(now);
            _activeWindow = new WindowActivity
            {
                Timestamp = now,
                EventType = WindowEventType.Activated,
                ProcessName = info.ProcessName,
                Title = info.Title
            };
            _history.Add(_activeWindow);
            Log?.Invoke("Окно", $"Активно: {info.ProcessName} — {info.Title}");
        }
        else if (_activeWindow != null)
        {
            _activeWindow.FocusDuration = now - _activeWindow.Timestamp;
        }

        return info.Title;
    }

    private void CloseActiveWindow(DateTime time)
    {
        if (_activeWindow == null)
            return;

        TimeSpan duration = time - _activeWindow.Timestamp;
        _activeWindow.FocusDuration = duration < TimeSpan.Zero ? TimeSpan.Zero : duration;
        _activeWindow = null;
    }

    private void UpdateOpenWindows(DateTime now, IWindowReader windows)
    {
        var current = windows.GetOpenWindows().ToDictionary(w => w.ProcessId);

        foreach (WindowInfo window in current.Values.Where(w => !_openWindows.ContainsKey(w.ProcessId)))
        {
            _history.Add(new WindowActivity
            {
                Timestamp = now,
                EventType = WindowEventType.Opened,
                ProcessName = window.ProcessName,
                Title = window.Title
            });
            Log?.Invoke("Окно", $"Открыто: {window.ProcessName} — {window.Title}");
        }

        foreach (WindowInfo window in _openWindows.Values.Where(w => !current.ContainsKey(w.ProcessId)))
        {
            _history.Add(new WindowActivity
            {
                Timestamp = now,
                EventType = WindowEventType.Closed,
                ProcessName = window.ProcessName,
                Title = window.Title
            });
            Log?.Invoke("Окно", $"Закрыто: {window.ProcessName} — {window.Title}");
        }

        _openWindows = current;
    }
}
