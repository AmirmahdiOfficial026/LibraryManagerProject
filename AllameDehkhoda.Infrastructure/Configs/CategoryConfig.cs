using AllameDehkhoda.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AllameDehkhoda.Infrastructure.Configs
{
    public class CategoryConfig : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
            builder.Property(c => c.Description).IsRequired().HasMaxLength(200);
            builder.HasData
                (
                    new Category { Id = 1, Name = "علمی", Description = "کتاب های علمی" },
                    new Category { Id = 2, Name = "داستانی", Description = "کتاب های داستانی" },
                    new Category { Id = 3, Name = "رمان", Description = "کتاب های رمان" },
                    new Category { Id = 4, Name = "تاریخی", Description = "کتاب های تاریخی" },
                    new Category { Id = 5, Name = "تخیلی", Description = "کتاب های تخیلی" }
                );
            builder.HasMany(c => c.Books).WithOne(b => b.Category).HasForeignKey(b => b.CategoryId);
        }
    }
}
