using MeasurementService.Api.Modules.InsidePressure.Models;

namespace MeasurementService.Api.Modules.InsidePressure.Services;

public interface IInsidePressureService
{
    PressureServiceResult Create(PressureMeasurementRequest request);
    PressureMeasurementResponse? GetLatest();
}

public sealed record PressureServiceResult(
    PressureMeasurementResponse? Measurement,
    Dictionary<string, string[]> Errors)
{
    public bool IsSuccess => Errors.Count == 0;
}