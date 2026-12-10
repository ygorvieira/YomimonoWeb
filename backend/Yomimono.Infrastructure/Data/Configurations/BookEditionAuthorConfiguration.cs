using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Yomimono.Domain.Entities;

namespace Yomimono.Infrastructure.Data.Configurations;

public class BookEditionAuthorConfiguration : IEntityTypeConfiguration<BookEditionAuthor>
{
    public void Configure(EntityTypeBuilder<BookEditionAuthor> builder)
    {
        builder.ToTable("BookEditionAuthors");

        builder.HasKey(a => new { a.BookEditionId, a.AuthorId, a.Role });

        builder.Property(a => a.Role)
            .IsRequired()
            .HasMaxLength(20);

        builder.HasOne(a => a.Author)
            .WithMany()
            .HasForeignKey(a => a.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
