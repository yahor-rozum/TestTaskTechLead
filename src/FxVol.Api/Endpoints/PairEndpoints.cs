using FxVol.Api.Contracts;
using FxVol.Core.Options;
using FxVol.Core.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Options;

namespace FxVol.Api.Endpoints;

public static class PairEndpoints
{
    public static IEndpointRouteBuilder MapPairEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/pairs", ListPairs)
            .WithTags("Pairs")
            .WithName("ListPairs")
            .WithSummary("List the supported currency pairs and when each surface was last updated.");

        return app;
    }

    private static async Task<Ok<IReadOnlyList<PairResponse>>> ListPairs(
        ISurfaceService service,
        IOptions<MarketDataOptions> options,
        CancellationToken cancellationToken)
    {
        var loaded = (await service.GetAllAsync(cancellationToken))
            .ToDictionary(s => s.Pair, StringComparer.OrdinalIgnoreCase);

        IReadOnlyList<PairResponse> pairs = options.Value.Pairs
            .Select(p => loaded.TryGetValue(p, out var s)
                ? new PairResponse(p, true, s.AsOf)
                : new PairResponse(p, false, null))
            .ToList();

        return TypedResults.Ok(pairs);
    }
}
