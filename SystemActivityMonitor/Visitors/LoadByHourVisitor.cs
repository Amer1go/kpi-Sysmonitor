using SystemActivityMonitor.Domain;

namespace SystemActivityMonitor.Visitors;

public sealed class LoadByHourVisitor : ActivityVisitorBase
{
    private readonly double[] _cpuSum = new double[24];
    private readonly int[] _cpuCount = new int[24];
    private readonly double[] _ramSum = new double[24];
    private readonly int[] _ramCount = new int[24];

    public override void Visit(CpuSample sample)
    {
        int hour = sample.Timestamp.Hour;
        _cpuSum[hour] += sample.UsagePercent;
        _cpuCount[hour]++;
    }

    public override void Visit(MemorySample sample)
    {
        int hour = sample.Timestamp.Hour;
        _ramSum[hour] += sample.UsagePercent;
        _ramCount[hour]++;
    }

    public int Count(int hour) => _cpuCount[hour];

    public double AverageCpu(int hour) => _cpuCount[hour] == 0 ? 0 : _cpuSum[hour] / _cpuCount[hour];

    public double AverageRam(int hour) => _ramCount[hour] == 0 ? 0 : _ramSum[hour] / _ramCount[hour];

    public double OverallCpu => _cpuCount.Sum() == 0 ? 0 : _cpuSum.Sum() / _cpuCount.Sum();
}
