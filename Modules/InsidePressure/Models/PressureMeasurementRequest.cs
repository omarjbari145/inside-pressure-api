namespace MeasurementService.Api.Modules.InsidePressure.Models;

public sealed class PressureMeasurementRequest
{
    public string? DeviceId { get; set; }
    public string? Type { get; set; }
    public string? Location { get; set; }
    public double? Value { get; set; }
    public string? Unit { get; set; }
    public string? Timestamp { get; set; }
}