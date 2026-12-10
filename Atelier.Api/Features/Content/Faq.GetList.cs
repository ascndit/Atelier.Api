using Atelier.Api.Abstraction;
using Atelier.Api.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Atelier.Api.Features.Content;

public record FaqDto(
    int Id,
    string Question,
    string Answer,
    string? DirectionName,
    string? DirectionSlug);

public record GetFaqsQuery(string? DirectionSlug) : IRequest<IReadOnlyList<FaqDto>>;

public sealed class GetFaqsHandler(AtelierDbContext db)
    : IRequestHandler<GetFaqsQuery, IReadOnlyList<FaqDto>>
{
    public async Task<IReadOnlyList<FaqDto>> HandleAsync(
        GetFaqsQuery request,
        CancellationToken ct = default)
    {
        var query = db.Faqs
            .AsNoTracking()
            .Where(f => f.IsPublished);

        if (!string.IsNullOrWhiteSpace(request.DirectionSlug))
        {
            // Возвращаем вопросы выбранного направления + общие вопросы (DirectionId == null)
            query = query.Where(f => f.DirectionId == null || f.Direction!.Slug == request.DirectionSlug);
        }

        return await query
            .OrderBy(f => f.SortOrder)
            .ThenBy(f => f.Id)
            .Select(f => new FaqDto(
                f.Id,
                f.Question,
                f.Answer,
                f.Direction != null ? f.Direction.Name : null,
                f.Direction != null ? f.Direction.Slug : null))
            .ToListAsync(ct);
    }
}