using FxVol.Api.Endpoints;
using FxVol.Api.Health;
using FxVol.Api.Hosting;
using FxVol.Core;
using FxVol.Core.Options;
using FxVol.Infrastructure;
using FxVol.Infrastructure.Upstream;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOptions<MarketDataOptions>()
    .Bind(builder.Configuration.GetSection(MarketDataOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddOptions<UpstreamOptions>()
    .Bind(builder.Configuration.GetSection(UpstreamOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddCore();
builder.Services.AddInfrastructure();
builder.Services.AddHostedService<SurfaceRefreshWorker>();

builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks()
    .AddCheck<SurfacesLoadedHealthCheck>("surfaces");

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapHealthChecks("/health");
app.MapPairEndpoints();
app.MapSurfaceEndpoints();

app.Run();

public partial class Program;
