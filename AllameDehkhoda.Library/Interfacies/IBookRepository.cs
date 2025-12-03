using AllameDehkhoda.Domain.Entities;

namespace AllameDehkhoda.Domain.Interfacies
{
    public interface IBookRepository : IRepository<Book>
    {
        Task<Book> GetBookByIsbnAsync(string isbn);
        Task<int> GetAvialableCountByIsbnAsync(string isbn);
        Task<List<Book>> GetAllBookReportAsync(string? isbn, string? title);
    }
}
