using MeasurementService.Api.Modules.InsidePressure.Models;

namespace MeasurementService.Api.Modules.InsidePressure.Repositories;

public interface IInsidePressureRepository
{
    void Save(PressureMeasurementResponse measurement);
    PressureMeasurementResponse? GetLatest();
}