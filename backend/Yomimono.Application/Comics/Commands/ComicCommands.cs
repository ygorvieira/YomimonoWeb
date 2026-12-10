using MediatR;
using Yomimono.Application.Comics.DTOs;
using Yomimono.Application.Common;

namespace Yomimono.Application.Comics.Commands;

public record CreateComicCommand(CreateComicDto Comic, Guid UserId) : IRequest<Result<ComicDto>>;

public record UpdateComicCommand(Guid Id, UpdateComicDto Comic, Guid UserId) : IRequest<Result<ComicDto>>;

public record UpdateComicStatusCommand(Guid Id, UpdateComicStatusDto Status, Guid UserId) : IRequest<Result<ComicDto>>;

public record DeleteComicCommand(Guid Id, Guid UserId) : IRequest<Result<bool>>;
