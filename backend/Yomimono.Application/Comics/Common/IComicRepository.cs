using Yomimono.Application.Common;
using Yomimono.Domain.Entities;

namespace Yomimono.Application.Comics.Common;

/// <summary>Acesso ao catálogo de HQ: HQs avulsas do usuário e edições dos livros do usuário.</summary>
public interface IComicRepository
{
    Task<BookEdition?> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);
    Task<PagedResult<BookEdition>> GetAllPagedAsync(Guid userId, string? searchTerm, string? source, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task AddAsync(BookEdition entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(BookEdition entity, CancellationToken cancellationToken = default);
}
