namespace SystemActivityMonitor.Domain;

public interface IActivityVisitor
{
    void Visit(CpuSample sample);
    void Visit(MemorySample sample);
    void Visit(KeyboardActivity activity);
    void Visit(MouseActivity activity);
    void Visit(WindowActivity activity);
    void Visit(IdlePeriod period);
    void Visit(SessionPeriod period);
}

public abstract class ActivityVisitorBase : IActivityVisitor
{
    public virtual void Visit(CpuSample sample) { }
    public virtual void Visit(MemorySample sample) { }
    public virtual void Visit(KeyboardActivity activity) { }
    public virtual void Visit(MouseActivity activity) { }
    public virtual void Visit(WindowActivity activity) { }
    public virtual void Visit(IdlePeriod period) { }
    public virtual void Visit(SessionPeriod period) { }
}
