using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Yomimono.Domain.Entities;

namespace Yomimono.Infrastructure.Data.Configurations;

public class BookEditionGenreConfiguration : IEntityTypeConfiguration<BookEditionGenre>
{
    public void Configure(EntityTypeBuilder<BookEditionGenre> builder)
    {
        builder.ToTable("BookEditionGenres");

        builder.HasKey(g => new { g.BookEditionId, g.GenreId });

        builder.HasOne(g => g.Genre)
            .WithMany()
            .HasForeignKey(g => g.GenreId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
