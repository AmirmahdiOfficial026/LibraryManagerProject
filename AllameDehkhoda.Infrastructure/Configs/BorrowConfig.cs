using AllameDehkhoda.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AllameDehkhoda.Infrastructure.Configs
{
    public class BorrowConfig : IEntityTypeConfiguration<Borrow>
    {
        public void Configure(EntityTypeBuilder<Borrow> builder)
        {
            builder.Property(b => b.BorrowDate).IsRequired();
            builder.Property(b => b.IsReturn).IsRequired();
            builder.Property(b => b.DouDate).IsRequired();
            builder.HasOne(b => b.Member).WithMany(m => m.Borrrows).HasForeignKey(b => b.MemberId);
            builder.HasOne(b => b.Book).WithMany(m => m.Borrrows).HasForeignKey(b => b.BookId);
        }
    }
}
