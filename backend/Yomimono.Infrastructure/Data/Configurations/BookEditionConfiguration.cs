using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Yomimono.Domain.Entities;

namespace Yomimono.Infrastructure.Data.Configurations;

public class BookEditionConfiguration : IEntityTypeConfiguration<BookEdition>
{
    public void Configure(EntityTypeBuilder<BookEdition> builder)
    {
        builder.ToTable("BookEditions");

        builder.HasKey(e => e.Id);

        builder.Ignore(e => e.IsStandalone);

        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(e => e.Number)
            .IsRequired();

        builder.Property(e => e.Publisher)
            .HasMaxLength(150);

        builder.Property(e => e.Description)
            .HasMaxLength(2000);

        builder.Property(e => e.CoverUrl)
            .HasMaxLength(500);

        builder.Property(e => e.ReadingStatus)
            .HasMaxLength(20);

        builder.Property(e => e.IsLiked)
            .HasDefaultValue(false);

        builder.Property(e => e.IsDigital)
            .HasDefaultValue(false);

        builder.HasOne(e => e.Book)
            .WithMany(b => b.BookEditions)
            .HasForeignKey(e => e.BookId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => e.UserId);

        builder.HasMany(e => e.Authors)
            .WithOne(a => a.BookEdition)
            .HasForeignKey(a => a.BookEditionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(e => e.Genres)
            .WithOne(g => g.BookEdition)
            .HasForeignKey(g => g.BookEditionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
