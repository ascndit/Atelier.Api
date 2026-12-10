using Atelier.Api.Abstraction;
using Atelier.Api.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Atelier.Api.Features.Content;

public record ContentBlockDto(
    int Id,
    string BlockKey,
    string? Title,
    string Content,
    string? ImageUrl,
    int SortOrder);

public record GetContentBlocksQuery : IRequest<IReadOnlyList<ContentBlockDto>>;

public sealed class GetContentBlocksHandler(AtelierDbContext db)
    : IRequestHandler<GetContentBlocksQuery, IReadOnlyList<ContentBlockDto>>
{
    public async Task<IReadOnlyList<ContentBlockDto>> HandleAsync(
        GetContentBlocksQuery request,
        CancellationToken ct = default)
    {
        return await db.ContentBlocks
            .AsNoTracking()
            .Where(b => b.IsActive)
            .OrderBy(b => b.SortOrder)
            .Select(b => new ContentBlockDto(
                b.Id,
                b.BlockKey,
                b.Title,
                b.Content,
                b.ImageUrl,
                b.SortOrder))
            .ToListAsync(ct);
    }
}