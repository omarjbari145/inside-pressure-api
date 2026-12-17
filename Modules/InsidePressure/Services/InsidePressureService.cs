using System.Globalization;
using System.Text.RegularExpressions;
using MeasurementService.Api.Modules.InsidePressure.Models;
using MeasurementService.Api.Modules.InsidePressure.Repositories;

namespace MeasurementService.Api.Modules.InsidePressure.Services;

public sealed class InsidePressureService : IInsidePressureService
{
    private readonly IInsidePressureRepository _repository;

    public InsidePressureService(IInsidePressureRepository repository)
    {
        _repository = repository;
    }

    public PressureServiceResult Create(PressureMeasurementRequest request)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(request.DeviceId))
        {
            errors["deviceId"] = ["DeviceId måste anges."];
        }

        if (request.Value is null || !double.IsFinite(request.Value.Value))
        {
            errors["value"] = ["Value måste vara ett giltigt, ändligt tal."];
        }

        if (!string.Equals(request.Unit, "hPa", StringComparison.Ordinal))
        {
            errors["unit"] = ["Unit måste vara hPa för lufttryck."];
        }

        if (!string.Equals(request.Type, "pressure", StringComparison.OrdinalIgnoreCase))
        {
            errors["type"] = ["Type måste vara pressure."];
        }

        if (!string.Equals(request.Location, "inside", StringComparison.OrdinalIgnoreCase))
        {
            errors["location"] = ["Location måste vara inside."];
        }

        DateTimeOffset parsedTimestamp = default;

        if (string.IsNullOrWhiteSpace(request.Timestamp))
        {
            errors["timestamp"] = ["Timestamp måste anges."];
        }
        else
        {
            var timestampText = request.Timestamp.Trim();
            var hasTimezone = Regex.IsMatch(
                timestampText,
                @"(Z|[+-]\d{2}:\d{2})$");

            var isValidTimestamp = DateTimeOffset.TryParse(
                timestampText,
                CultureInfo.InvariantCulture,
                DateTimeStyles.AllowWhiteSpaces,
                out parsedTimestamp);

            if (!hasTimezone || !isValidTimestamp)
            {
                errors["timestamp"] =
                    ["Timestamp måste vara giltig och innehålla tidszon."];
            }
        }

        if (errors.Count > 0)
        {
            return new PressureServiceResult(null, errors);
        }

        var measurement = new PressureMeasurementResponse(
            request.DeviceId!.Trim(),
            "pressure",
            "inside",
            request.Value!.Value,
            "hPa",
            parsedTimestamp);

        _repository.Save(measurement);

        return new PressureServiceResult(measurement, errors);
    }

    public PressureMeasurementResponse? GetLatest()
    {
        return _repository.GetLatest();
    }
}