using MeasurementService.Api.Modules.InsidePressure.Models;

namespace MeasurementService.Api.Modules.InsidePressure.Repositories;

public sealed class InMemoryInsidePressureRepository
    : IInsidePressureRepository
{
    private readonly object _lock = new();
    private PressureMeasurementResponse? _latestMeasurement;

    public void Save(PressureMeasurementResponse measurement)
    {
        lock (_lock)
        {
            _latestMeasurement = measurement;
        }
    }

    public PressureMeasurementResponse? GetLatest()
    {
        lock (_lock)
        {
            return _latestMeasurement;
        }
    }
}