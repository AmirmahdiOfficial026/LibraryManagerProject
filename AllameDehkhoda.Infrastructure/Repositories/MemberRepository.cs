
using AllameDehkhoda.Domain.Entities;
using AllameDehkhoda.Domain.Interfacies;
using AllameDehkhoda.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AllameDehkhoda.Infrastructure.Repositories
{
    public class MemberRepository : BaseRepository<Member>, IMemberRepository
    {
        private readonly IDbContextFactory<AppDbContext> _contextFactory;
        public MemberRepository(IDbContextFactory<AppDbContext> contextFactory) : base(contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<Member> GetMemberBySSN(string ssn)
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Members.SingleOrDefaultAsync(m => m.SocialSecurityNumber == ssn);
        }
        public async Task<Member> GetMemberAndBorrowsAsync(string ssn)
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Members.Include(m => m.Borrows).AsNoTracking().SingleOrDefaultAsync(m => m.SocialSecurityNumber == ssn);
        }
        public async Task<List<Member>> GetReportDataAsync(string? ssn, string? fname, string? lname, string status)
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            var query = context.Members.Include(m => m.Borrows).AsQueryable();
            if (!string.IsNullOrWhiteSpace(ssn))
                query = query.Where(m => m.SocialSecurityNumber == ssn);
            if (!string.IsNullOrWhiteSpace(fname))
                query = query.Where(m => m.Firstname.Contains(fname));
            if (!string.IsNullOrWhiteSpace(lname))
                query = query.Where(m => m.Lastname.Contains(lname));
            if (!string.IsNullOrWhiteSpace(status))
            {
                switch (status)
                {
                    case "فعال":
                        query = query.Where(m => m.Borrows.Any(br => !br.IsDeleted));
                        break;
                    case "غیر فعال":
                        query = query.Where(m => m.Borrows.Any(br => br.IsDeleted));
                        break;
                    default:
                        query = query;
                        break;
                }
            }
            return query.OrderByDescending(m => m.Lastname).ThenByDescending(m => m.Firstname).ToList();
        }
    }
}
