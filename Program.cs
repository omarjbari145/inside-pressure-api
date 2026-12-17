using MeasurementService.Api.Modules.InsidePressure.Endpoints;
using MeasurementService.Api.Modules.InsidePressure.Repositories;
using MeasurementService.Api.Modules.InsidePressure.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin();
        policy.AllowAnyMethod();
        policy.AllowAnyHeader();
    });
});

builder.Services.AddSingleton<
    IInsidePressureRepository,
    InMemoryInsidePressureRepository>();

builder.Services.AddScoped<
    IInsidePressureService,
    InsidePressureService>();

var app = builder.Build();

app.UseCors();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapOpenApi();
app.MapInsidePressureEndpoints();

app.Run();