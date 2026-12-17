namespace MeasurementService.Api.Modules.InsidePressure.Models;

public sealed record PressureMeasurementResponse(
    string DeviceId,
    string Type,
    string Location,
    double Value,
    string Unit,
    DateTimeOffset Timestamp
);