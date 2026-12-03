# shalotrack-api: public price list for the website

Copy these into the shalotrack-api repo at the same paths:

| File | Change |
|---|---|
| `Controllers/PublicPricesController.cs` | **New.** `GET /api/public/prices`, anonymous, read-only |
| `DTOs/Renewals/PublicPriceListDto.cs` | **New.** The response shape |
| `Extensions/RateLimitingExtensions.cs` | Adds the `public_prices` policy (60/min, one shared bucket) |

No database change, no migration, no new config, no new package.

The endpoint returns exactly what `GET /api/Renewals/packages` already gives signed-in customers
(offered packages: duration, label, months, customer price, warranty months). No margins.
It caches the answer in memory for 5 minutes and sends `Cache-Control: public, max-age=300`.

Build and check before deploying (not compiled in Claude's workspace: NuGet is blocked there):

    dotnet build
    # after deploy:
    curl -s https://api.shalotrack.com/api/public/prices

Expected: `{"currency":"LKR","plans":[{"duration":"OneYear",...,"priceLkr":2999,...}],"generatedAt":"..."}`
