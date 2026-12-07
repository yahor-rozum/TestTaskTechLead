using FxVol.Api.Contracts;
using FxVol.Core.Options;
using FxVol.Core.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace FxVol.Api.Endpoints;

public static class SurfaceEndpoints
{
    public static IEndpointRouteBuilder MapSurfaceEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/surfaces").WithTags("Surfaces");

        group.MapGet("/{pair}", GetSurface)
            .WithName("GetSurface")
            .WithSummary("Get the full vol surface for a currency pair.");

        group.MapGet("/{pair}/vol", GetVol)
            .WithName("GetVol")
            .WithSummary("Get the vol for a tenor and strike, interpolated between quoted tenors.");

        group.MapPost("/{pair}/quotes", UploadQuotes)
            .WithName("UploadQuotes")
            .WithSummary("Replace a pair's surface with uploaded quotes, in the upstream market data format.");

        group.MapPost("/refresh", RefreshAll)
            .WithName("RefreshAll")
            .WithSummary("Reload every supported pair from the upstream market data API.");

        return app;
    }

    private static async Task<Results<Ok<SurfaceResponse>, NotFound>> GetSurface(
        string pair,
        ISurfaceService service,
        CancellationToken cancellationToken)
    {
        var surface = await service.GetSurfaceAsync(pair.ToUpperInvariant(), cancellationToken);
        return surface is null
            ? TypedResults.NotFound()
            : TypedResults.Ok(SurfaceResponse.From(surface));
    }

    private static async Task<Ok<VolResponse>> GetVol(
        string pair,
        [FromQuery] string tenor,
        [FromQuery] double strike,
        ISurfaceService service,
        CancellationToken cancellationToken)
    {
        var quote = await service.GetVolAsync(pair.ToUpperInvariant(), tenor, strike, cancellationToken);
        return TypedResults.Ok(VolResponse.From(quote));
    }

    private static async Task<Results<Ok<SurfaceSummary>, NotFound, ValidationProblem>> UploadQuotes(
        string pair,
        UploadQuotesRequest request,
        ISurfaceService service,
        IOptions<MarketDataOptions> options,
        CancellationToken cancellationToken)
    {
        pair = pair.ToUpperInvariant();
        if (!options.Value.IsSupported(pair))
        {
            return TypedResults.NotFound();
        }

        var result = await service.UploadAsync(pair, request.Quotes ?? [], cancellationToken);
        if (!result.Succeeded)
        {
            return TypedResults.ValidationProblem(new Dictionary<string, string[]>
            {
                ["quotes"] = result.Errors.ToArray()
            });
        }

        return TypedResults.Ok(SurfaceSummary.From(result.Surface!));
    }

    private static async Task<Ok<RefreshResponse>> RefreshAll(
        ISurfaceRefreshService refresh,
        CancellationToken cancellationToken)
    {
        var result = await refresh.RefreshAllAsync(cancellationToken);
        return TypedResults.Ok(RefreshResponse.From(result));
    }
}
