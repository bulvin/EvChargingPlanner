using EvChargingPlanner.Api.Features.FindBestChargingWindow;
using EvChargingPlanner.Api.Features.GetGenerationMix;
using Refit;
using EvChargingPlanner.Api.Services.CarbonIntensity;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddRefitClient<ICarbonIntensityApi>()
    .ConfigureHttpClient(client => client.BaseAddress = new Uri("https://api.carbonintensity.org.uk"));
builder.Services.AddScoped<CarbonIntensityService>();
builder.Services.AddScoped<GetGenerationMix>();
builder.Services.AddScoped<FindBestChargingWindow>();

builder.Services.AddSingleton(TimeProvider.System);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapGet("/", () => "EvChargingPlanner API works!");
app.MapGet("/generation-mix", async (GetGenerationMix query, CancellationToken cancellationToken = default) =>
{
    var generation = await query.Handle(cancellationToken);
   
    return Results.Ok(generation);
});

app.MapGet("/best-charging-window", async (int chargingHours, FindBestChargingWindow query, CancellationToken cancellationToken = default) =>
{
    var result = await query.Handle(chargingHours, cancellationToken);
    return Results.Ok(result);
});

app.Run();
