namespace ShaloTrack_API.DTOs.Renewals;

/// <summary>
/// The price list as the public website shows it. Built from the offered renewal packages only:
/// no margins, no dealer or distributor prices, nothing about any customer.
/// </summary>
public class PublicPriceListDto
{
    public string Currency { get; init; } = "LKR";
    public IReadOnlyList<PublicPriceDto> Plans { get; init; } = Array.Empty<PublicPriceDto>();
    public DateTime GeneratedAt { get; init; }
}

public class PublicPriceDto
{
    /// <summary>ThreeMonths | SixMonths | OneYear | TwoYears | ThreeYears | SixYears</summary>
    public string Duration { get; init; } = string.Empty;
    public string Label { get; init; } = string.Empty;
    public int Months { get; init; }
    public decimal PriceLkr { get; init; }
    public int WarrantyMonths { get; init; }
}
