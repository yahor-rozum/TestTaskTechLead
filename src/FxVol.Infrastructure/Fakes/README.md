# Fakes

Test scaffolding. Please leave this folder as it is.

- `InMemoryVolSurfaceStore` stands in for the database, which does not exist yet.
- `FakeMarketDataHandler` stands in for the upstream market data API. It answers
  `GET surfaces/{pair}` in the same JSON format as the real API, with vols in percent.
- `FakeMarketData` holds the seed data the fake upstream serves.

The service uses these in local runs (`Upstream:UseFakeHandler = true` in
`appsettings.Development.json`) and the tests use them directly.
