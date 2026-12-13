using Microsoft.EntityFrameworkCore;
using Yomimono.Application.Comics.Common;
using Yomimono.Application.Comics.DTOs;
using Yomimono.Application.Common;
using Yomimono.Domain.Entities;
using Yomimono.Infrastructure.Data;

namespace Yomimono.Infrastructure.Repositories;

public class ComicRepository(AppDbContext context) : IComicRepository
{
    public async Task<BookEdition?> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
    {
        return await VisibleTo(userId).FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    public async Task<PagedResult<BookEdition>> GetAllPagedAsync(Guid userId, string? searchTerm, string? source, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = VisibleTo(userId);

        if (source == ComicSources.Standalone)
            query = query.Where(e => e.BookId == null);
        else if (source == ComicSources.Book)
            query = query.Where(e => e.BookId != null);

        if (!string.IsNullOrWhiteSpace(searchTerm))
            query = query.Where(e => e.Name.Contains(searchTerm));

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(e => e.Name)
            .ThenBy(e => e.Number)
            .ThenBy(e => e.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);

        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        return new PagedResult<BookEdition>(
            items, totalCount, pageNumber, pageSize, totalPages,
            HasNextPage: pageNumber < totalPages,
            HasPrevPage: pageNumber > 1);
    }

    public async Task AddAsync(BookEdition entity, CancellationToken cancellationToken = default)
    {
        await context.BookEditions.AddAsync(entity, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(BookEdition entity, CancellationToken cancellationToken = default)
    {
        // Mesma estratégia do BookRepository: recria as associações para evitar conflitos de concorrência
        // ao substituir coleções com chave composta.
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        await context.BookEditionAuthors.Where(a => a.BookEditionId == entity.Id).ExecuteDeleteAsync(cancellationToken);
        await context.BookEditionGenres.Where(g => g.BookEditionId == entity.Id).ExecuteDeleteAsync(cancellationToken);

        context.ChangeTracker.Clear();
        context.Attach(entity).State = EntityState.Modified;

        foreach (var author in entity.Authors)
            context.Entry(author).State = EntityState.Added;
        foreach (var genre in entity.Genres)
            context.Entry(genre).State = EntityState.Added;

        // Associar a HQ a um livro o torna encadernado (o livro foi anexado como Unchanged).
        if (entity.Book is { IsTradePaperback: true } book)
        {
            context.Entry(book).Property(b => b.IsTradePaperback).IsModified = true;
            context.Entry(book).Property(b => b.UpdatedAt).IsModified = true;
        }

        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        context.ChangeTracker.Clear();
    }

    /// <summary>HQs avulsas do usuário + HQs dos livros (não excluídos) do usuário.</summary>
    private IQueryable<BookEdition> VisibleTo(Guid userId)
    {
        return context.BookEditions
            .IgnoreQueryFilters()
            .Include(e => e.Authors).ThenInclude(a => a.Author)
            .Include(e => e.Genres).ThenInclude(g => g.Genre)
            .Include(e => e.Book!).ThenInclude(b => b.BookAuthors).ThenInclude(ba => ba.Author)
            .Include(e => e.Book!).ThenInclude(b => b.Genres).ThenInclude(bg => bg.Genre)
            .Where(e =>
                e.DeletedAt == null &&
                ((e.BookId == null && e.UserId == userId) ||
                 (e.BookId != null && e.Book!.UserId == userId && e.Book.DeletedAt == null)));
    }
}
