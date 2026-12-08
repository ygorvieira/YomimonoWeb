using MediatR;
using Yomimono.Application.Common;

namespace Yomimono.Application.Books.Commands;

public record DeleteBookCommand(Guid Id, Guid UserId) : IRequest<Result<bool>>;
