[![](https://img.shields.io/nuget/v/soenneker.equibles.openapiclient.svg?style=for-the-badge)](https://www.nuget.org/packages/soenneker.equibles.openapiclient/)
[![](https://img.shields.io/github/actions/workflow/status/soenneker/soenneker.equibles.openapiclient/publish-package.yml?style=for-the-badge)](https://github.com/soenneker/soenneker.equibles.openapiclient/actions/workflows/publish-package.yml)
[![](https://img.shields.io/nuget/dt/soenneker.equibles.openapiclient.svg?style=for-the-badge)](https://www.nuget.org/packages/soenneker.equibles.openapiclient/)

# ![](https://user-images.githubusercontent.com/4441470/224455560-91ed3ee7-f510-4041-a8d2-3fc093025112.png) Soenneker.Equibles.OpenApiClient
### A Kiota-generated .NET client for the Equibles financial market data API.

## Installation

```
dotnet add package Soenneker.Equibles.OpenApiClient
```

## Stock price history

Pass an authenticated Kiota request adapter to the client. For dependency injection and bearer authentication, use [Soenneker.Equibles.OpenApiClientUtil](https://github.com/soenneker/soenneker.equibles.openapiclientutil).

```csharp
var client = new EquiblesOpenApiClient(requestAdapter);
var prices = await client.V1.Stocks["AAPL"].Prices.GetAsync(options =>
{
    options.QueryParameters.Limit = 10;
}, cancellationToken);
```

The [Equibles specification](https://api.equibles.com/openapi/v1.json) includes the version in each path. The base URL is `https://api.equibles.com`. For market status, read the top-level fields for the default US session or `Data` for a market list.
