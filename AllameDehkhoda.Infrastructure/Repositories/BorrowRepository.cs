
using AllameDehkhoda.Domain.Entities;
using AllameDehkhoda.Domain.Interfacies;
using AllameDehkhoda.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AllameDehkhoda.Infrastructure.Repositories
{
    public class BorrowRepository : BaseRepository<Borrow>, IBorrowRepository
    {
        private readonly IDbContextFactory<AppDbContext> _contextFactory;
        public BorrowRepository(IDbContextFactory<AppDbContext> contextFactory) : base(contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<List<Borrow>> GetAllBorrowReportAsync
            (DateTime fromDate, DateTime toDate, string? ssn, string? titleBook, string? status)

        {
            using var context = await _contextFactory.CreateDbContextAsync();
            var query = context.Borrows.Include(br => br.Book).Include(br => br.Member)
                .Where(br => br.BorrowDate >= fromDate && br.BorrowDate <= toDate).AsQueryable();
            if (!string.IsNullOrWhiteSpace(ssn))
            {
                query = query.Where(br => br.Member.SocialSecurityNumber == ssn && !br.Member.IsDeleted);
            }
            if (!string.IsNullOrWhiteSpace(titleBook))
            {
                query = query.Where(br => br.Book.Title == titleBook && !br.Book.IsDeleted);
            }
            if (!string.IsNullOrWhiteSpace(status))
            {
                switch (status)
                {
                    case "بازگشت داده شده":
                        query = query.Where(br => br.IsReturn);
                        break;
                    case "در امانت":
                        query = query.Where(br => !br.IsReturn && br.DouDate >= DateTime.Now);
                        break;
                    case "موعد گذشته":
                        query = query.Where(br => !br.IsReturn && br.DouDate < DateTime.Now);
                        break;
                    case "همه":
                        query = query;
                        break;
                }
            }
            return await query.OrderByDescending(br => br.BorrowDate).ToListAsync();

        }

        public async Task<bool> HasActiveBorrowAsync(int bookid, int memberid)
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            Borrow borrowActive = await context.Borrows
                .FirstOrDefaultAsync(br => br.BookId == bookid && br.MemberId == memberid&& !br.IsReturn);
            if (borrowActive == null)
                return false;
            return true;
        }
        public async Task<List<Borrow>> GetAllBorrowWithMemberAndBook()
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Borrows.Include(br => br.Member).Include(br => br.Book).AsNoTracking().ToListAsync();
        }

    }
}
