using Yomimono.Application.Common;
using Yomimono.Domain.Entities;

namespace Yomimono.Application.Books.Common;

public interface IBookRepository
{
    Task<Book?> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);
    Task<PagedResult<Book>> GetAllPagedAsync(Guid userId, Guid? genreId, Guid? authorId, string? readingStatus, string? searchTerm, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task AddAsync(Book entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(Book entity);
    void Delete(Book entity);
    Task<IEnumerable<Book>> GetAllForReportsAsync(Guid userId, CancellationToken cancellationToken = default);
}
