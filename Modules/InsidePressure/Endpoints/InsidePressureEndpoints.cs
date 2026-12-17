using MeasurementService.Api.Modules.InsidePressure.Models;
using MeasurementService.Api.Modules.InsidePressure.Services;

namespace MeasurementService.Api.Modules.InsidePressure.Endpoints;

public static class InsidePressureEndpoints
{
    public static void MapInsidePressureEndpoints(this WebApplication app)
    {
        app.MapPost(
            "/api/measurements/inside/pressure",
            CreateMeasurement);

        app.MapGet(
            "/api/measurements/inside/pressure/latest",
            GetLatestMeasurement);
    }

    private static IResult CreateMeasurement(
        PressureMeasurementRequest request,
        IInsidePressureService service)
    {
        var result = service.Create(request);

        if (!result.IsSuccess)
        {
            return Results.ValidationProblem(result.Errors);
        }

        return Results.Created(
            "/api/measurements/inside/pressure/latest",
            result.Measurement);
    }

    private static IResult GetLatestMeasurement(
        IInsidePressureService service)
    {
        var measurement = service.GetLatest();

        if (measurement is null)
        {
            return Results.NotFound(new
            {
                message = "Ingen lufttrycksmätning finns ännu."
            });
        }

        return Results.Ok(measurement);
    }
}