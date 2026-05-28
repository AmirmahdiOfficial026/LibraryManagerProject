
using AllameDehkhoda.Domain.Entities;
using AllameDehkhoda.Domain.Interfacies;
using AllameDehkhoda.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AllameDehkhoda.Infrastructure.Repositories
{
    public class BookRepository : BaseRepository<Book>, IBookRepository
    {
        private readonly IDbContextFactory<AppDbContext> _contextFactory;
        public BookRepository(IDbContextFactory<AppDbContext> contextFactory) : base(contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<List<Book>> GetAllBookReportAsync(string? isbn, string? title)
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            var query = context.Books.Include(b => b.Borrrows).Include(b=>b.Category).AsNoTracking()
                .Where(b => !b.IsDeleted).AsQueryable();
            if (!string.IsNullOrWhiteSpace(isbn))
                query = query.Where(b => b.ISBN == isbn);
            if (!string.IsNullOrWhiteSpace(title))
                query = query.Where(b => b.Title.Contains(title));
            return query.OrderByDescending(b => b.Title).ToList();
        }
        public async Task<int> GetAvialableCountByIsbnAsync(string isbn)
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            var avialable = await context.Books
                .Where(b => b.ISBN == isbn)
                .Select(b => b.TotalCount - b.Borrrows.Count(br => br.BookId == b.Id && !br.IsReturn)).SingleOrDefaultAsync();
            return Math.Max(0, avialable);
        }

        public async Task<Book> GetBookByIsbnAsync(string isbn)
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Books.Include(b=>b.Category)
                .AsNoTracking().SingleOrDefaultAsync(b => b.ISBN == isbn);
        }
    }
}
