using Yomimono.Application.Authors.Common;
using Yomimono.Application.Genres.Common;

namespace Yomimono.Application.Comics.Handlers;

/// <summary>Confere se autores, organizadores e gêneros referenciados por uma HQ existem.</summary>
internal static class ComicReferenceValidator
{
    public static async Task<string?> ValidateAsync(
        IAuthorRepository authorRepository, IGenreRepository genreRepository,
        IEnumerable<Guid>? authorIds, IEnumerable<Guid>? organizerIds, IEnumerable<Guid>? genreIds,
        CancellationToken cancellationToken)
    {
        foreach (var genreId in genreIds ?? [])
        {
            if (await genreRepository.GetByIdAsync(genreId, cancellationToken) is null)
                return $"Gênero com ID {genreId} não encontrado.";
        }

        foreach (var authorId in (authorIds ?? []).Concat(organizerIds ?? []))
        {
            if (await authorRepository.GetByIdAsync(authorId, cancellationToken) is null)
                return $"Autor com ID {authorId} não encontrado.";
        }

        return null;
    }
}
