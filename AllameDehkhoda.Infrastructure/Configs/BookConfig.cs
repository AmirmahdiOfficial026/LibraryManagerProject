using AllameDehkhoda.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AllameDehkhoda.Infrastructure.Configs
{
    public class BookConfig : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.Property(b => b.Title).IsRequired().HasMaxLength(200);
            builder.Property(b => b.AutherName).IsRequired().HasMaxLength(100);
            builder.Property(b => b.ISBN).IsRequired().HasMaxLength(10);
            builder.Property(b => b.PublishYear).IsRequired();
            builder.Property(b => b.TotalCount).IsRequired();
            builder.Ignore(b => b.AvailableCount);
            builder.HasMany(b => b.Borrrows).WithOne(b => b.Book).HasForeignKey(b => b.BookId);
            builder.HasOne(b => b.Category).WithMany(c => c.Books).HasForeignKey(b => b.CategoryId);
        }
    }
}
