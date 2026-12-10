using MediatR;
using Yomimono.Application.Comics.DTOs;
using Yomimono.Application.Common;

namespace Yomimono.Application.Comics.Queries;

public record GetAllComicsQuery(
    Guid UserId,
    string? SearchTerm = null,
    string? Source = null,
    int PageNumber = 1,
    int PageSize = 50
) : IRequest<Result<PagedResult<ComicDto>>>;

public record GetComicByIdQuery(Guid Id, Guid UserId) : IRequest<Result<ComicDto>>;
