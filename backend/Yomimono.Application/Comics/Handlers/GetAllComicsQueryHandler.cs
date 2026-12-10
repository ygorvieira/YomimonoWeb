using MediatR;
using Yomimono.Application.Comics.Common;
using Yomimono.Application.Comics.DTOs;
using Yomimono.Application.Comics.Queries;
using Yomimono.Application.Common;

namespace Yomimono.Application.Comics.Handlers;

public class GetAllComicsQueryHandler(IComicRepository repository)
    : IRequestHandler<GetAllComicsQuery, Result<PagedResult<ComicDto>>>
{
    public async Task<Result<PagedResult<ComicDto>>> Handle(GetAllComicsQuery request, CancellationToken cancellationToken)
    {
        if (!ComicSources.IsValid(request.Source))
            return Result<PagedResult<ComicDto>>.Failure(
                $"Origem inválida. Use '{ComicSources.Standalone}' ou '{ComicSources.Book}'.");

        var paged = await repository.GetAllPagedAsync(
            request.UserId, request.SearchTerm, request.Source, request.PageNumber, request.PageSize, cancellationToken);

        return Result<PagedResult<ComicDto>>.Success(new PagedResult<ComicDto>(
            paged.Items.Select(ComicMapper.ToDto).ToList(),
            paged.TotalCount, paged.PageNumber, paged.PageSize, paged.TotalPages,
            paged.HasNextPage, paged.HasPrevPage));
    }
}
