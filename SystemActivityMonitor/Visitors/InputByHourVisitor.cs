using SystemActivityMonitor.Domain;

namespace SystemActivityMonitor.Visitors;

public sealed class InputByHourVisitor : ActivityVisitorBase
{
    public int[] Keys { get; } = new int[24];
    public int[] Clicks { get; } = new int[24];
    public double[] Distance { get; } = new double[24];

    public override void Visit(KeyboardActivity activity)
    {
        Keys[activity.Timestamp.Hour] += activity.KeyPresses;
    }

    public override void Visit(MouseActivity activity)
    {
        int hour = activity.Timestamp.Hour;
        Clicks[hour] += activity.LeftClicks + activity.RightClicks;
        Distance[hour] += activity.DistancePx;
    }
}
