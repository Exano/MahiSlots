using System.Diagnostics.Metrics;

namespace MahiSlots.Api.Observability;

public sealed class MahiSlotsMetrics
{
    public static readonly string MeterName = "MahiSlots";

    private readonly Counter<long> _spinsTotal;
    private readonly Counter<long> _topOffsTotal;
    private readonly Histogram<double> _spinDurationMs;
    private readonly Counter<long> _spinWinsTotal;
    private readonly Counter<long> _spinLossesTotal;

    public MahiSlotsMetrics(IMeterFactory meterFactory)
    {
        var meter = meterFactory.Create(MeterName);
        _spinsTotal = meter.CreateCounter<long>("mahislots.spins.total", "spins", "Total spins executed");
        _topOffsTotal = meter.CreateCounter<long>("mahislots.topoffs.total", "topoffs", "Total top-offs");
        _spinDurationMs = meter.CreateHistogram<double>("mahislots.spin.duration_ms", "ms", "Spin handler duration");
        _spinWinsTotal = meter.CreateCounter<long>("mahislots.spins.wins", "spins", "Total winning spins");
        _spinLossesTotal = meter.CreateCounter<long>("mahislots.spins.losses", "spins", "Total losing spins");
    }

    public void RecordSpin(double durationMs, bool isWin)
    {
        _spinsTotal.Add(1);
        _spinDurationMs.Record(durationMs);
        if (isWin)
            _spinWinsTotal.Add(1);
        else
            _spinLossesTotal.Add(1);
    }

    public void RecordTopOff() => _topOffsTotal.Add(1);
}
