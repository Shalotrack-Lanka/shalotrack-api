using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Caching.Memory;
using ShaloTrack_API.DTOs.Renewals;
using ShaloTrack_API.Extensions;
using ShaloTrack_API.Services.Interfaces;

namespace ShaloTrack_API.Controllers;

/// <summary>
/// The customer price list for the public website (shalotrack.com/pricing). Anonymous and read-only.
/// It returns exactly what the signed-in app already shows from GET api/Renewals/packages (offered
/// packages: duration, label, months, customer price, warranty months) and nothing else.
///
/// Load protection, three layers deep: the website's Cloudflare Worker caches the answer at the edge,
/// this controller caches it in memory for 5 minutes, and one shared rate-limit bucket (60/min) caps
/// whatever gets through. A price change in the admin portal shows on the website within about
/// 15 minutes (5 here + 10 at the edge).
/// </summary>
[ApiController]
[Route("api/public/prices")]
[AllowAnonymous]
public class PublicPricesController : ControllerBase
{
    private const string CacheKey = "public-prices:v1";
    private static readonly TimeSpan CacheFor = TimeSpan.FromMinutes(5);

    private readonly IRenewalPackageService _packages;
    private readonly IMemoryCache _cache;

    public PublicPricesController(IRenewalPackageService packages, IMemoryCache cache)
    {
        _packages = packages;
        _cache = cache;
    }

    [HttpGet]
    [EnableRateLimiting(RateLimitingExtensions.Policies.PublicPrices)]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        Response.Headers["X-Robots-Tag"] = "noindex, nofollow";

        if (!_cache.TryGetValue(CacheKey, out PublicPriceListDto? body) || body is null)
        {
            var response = await _packages.GetOfferedAsync(cancellationToken);
            if (!response.Success || response.Data is null)
            {
                // The website keeps its built-in prices when this fails; never cache a failure.
                Response.Headers.CacheControl = "no-store";
                return StatusCode(StatusCodes.Status503ServiceUnavailable);
            }

            body = new PublicPriceListDto
            {
                Plans = response.Data.Select(p => new PublicPriceDto
                {
                    Duration = p.Duration,
                    Label = p.Label,
                    Months = p.Months,
                    PriceLkr = p.PriceLkr,
                    WarrantyMonths = p.WarrantyMonths,
                }).ToList(),
                GeneratedAt = DateTime.UtcNow,
            };
            _cache.Set(CacheKey, body, CacheFor);
        }

        Response.Headers.CacheControl = "public, max-age=300";
        return Ok(body);
    }
}
