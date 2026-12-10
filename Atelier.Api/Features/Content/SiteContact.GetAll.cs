using System.Text.Json;
using Atelier.Api.Abstraction;
using Atelier.Api.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Atelier.Api.Features.Content;

public record SiteContactDto(
    int Id,
    string Title,
    string Phone,
    string? Email,
    string Address,
    string? WorkingHours,
    decimal? Latitude,
    decimal? Longitude,
    IReadOnlyDictionary<string, string> SocialLinks,
    bool IsPrimary);

public record GetSiteContactsQuery : IRequest<IReadOnlyList<SiteContactDto>>;

public sealed class GetSiteContactsHandler(AtelierDbContext db)
    : IRequestHandler<GetSiteContactsQuery, IReadOnlyList<SiteContactDto>>
{
    public async Task<IReadOnlyList<SiteContactDto>> HandleAsync(
        GetSiteContactsQuery request,
        CancellationToken ct = default)
    {
        var rawContacts = await db.SiteContacts
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderByDescending(c => c.IsPrimary)
            .ThenBy(c => c.Id)
            .ToListAsync(ct);

        return rawContacts
            .Select(c => new SiteContactDto(
                c.Id,
                c.Title,
                c.Phone,
                c.Email,
                c.Address,
                c.WorkingHours,
                c.Latitude,
                c.Longitude,
                ParseSocialLinks(c.SocialLinks),
                c.IsPrimary))
            .ToList();
    }

    private static Dictionary<string, string> ParseSocialLinks(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return [];

        try
        {
            return JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }
}