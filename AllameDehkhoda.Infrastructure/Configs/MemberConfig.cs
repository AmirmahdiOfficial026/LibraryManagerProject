using AllameDehkhoda.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AllameDehkhoda.Infrastructure.Configs
{
    public class MemberConfig : IEntityTypeConfiguration<Member>
    {
        public void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.Property(m => m.Firstname).IsRequired().HasMaxLength(100);
            builder.Property(m => m.Lastname).IsRequired().HasMaxLength(100);
            builder.Property(m => m.SocialSecurityNumber).IsRequired().HasMaxLength(10);
            builder.Property(m => m.PhoneNumber).IsRequired().HasMaxLength(11);
            builder.Property(m => m.Address).IsRequired().HasMaxLength(100);
            builder.Property(m => m.RegisterDate).IsRequired();
            builder.HasMany(m => m.Borrrows).WithOne(b => b.Member).HasForeignKey(b => b.MemberId);
        }
    }
}
