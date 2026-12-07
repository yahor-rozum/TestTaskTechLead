# FxVol

## Your task

This service is about to go to production. Get to know the codebase, find what's
wrong and rank it by production impact. Fix the two or three most important
issues, then implement FEATURE.md. Fakes/ is scaffolding, leave it alone.

## What it does

Traders' pricing tools ask this service for a number called a **vol**, for a
currency pair, a time period and an exchange rate level. The service loads the
numbers from an upstream API every few minutes; traders can also upload them by
hand in the same format. For in-between periods and levels it works the number
out from its neighbours.

## Terms

- **Tenor**: a time period, written like `1W`, `3M`, `1Y`.
- **Strike**: an exchange rate level, like `1.08`.
- **Surface**: all vols for one currency pair, a grid of tenors by strikes.
- **Quoted tenor**: a tenor that has values on the surface: 1W, 1M, 3M, 6M, 1Y, 2Y, 5Y, 10Y.
- **Stale**: too old to be trusted.
- `Smile(tenor)` in the code: all points for one tenor, ordered by strike.

## Rules

1. Vols are stored and returned as decimals (`0.072` = 7.2%). Upstream sends percentages (`7.2`).
2. Tenors in days: `D` = 1, `W` = 7, `M` = 30, `Y` = 365.
3. Between two tenors, interpolate linearly by days to expiry (the tenor in days).
4. Outside the quoted tenors, use the nearest quoted tenor's vol. Never extend the trend.
5. Never give out a vol from stale data.
6. All timestamps are UTC.
7. Valid vols are 0.001 to 2.0. Reject anything else.

Strikes work the same way: linear between quoted strikes, nearest strike outside them.

## API

| Method | Path | |
| --- | --- | --- |
| GET | `/api/pairs` | Pairs and when each was last updated |
| GET | `/api/surfaces/{pair}` | Full surface |
| GET | `/api/surfaces/{pair}/vol?tenor=4M&strike=1.09` | One vol |
| POST | `/api/surfaces/{pair}/quotes` | Upload quotes (upstream format) |
| POST | `/api/surfaces/refresh` | Reload all pairs from upstream |
| GET | `/health` | Health check |

Sample requests: `src/FxVol.Api/FxVol.Api.http`.

## Run

Needs the .NET 10 SDK.

```
dotnet test
dotnet run --project src/FxVol.Api     # http://localhost:5080
```

In Development the upstream API is faked (`src/FxVol.Infrastructure/Fakes/`), so nothing external is needed.
