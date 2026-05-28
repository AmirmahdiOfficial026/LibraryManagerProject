using AllameDehkhoda.Domain.Entities;

namespace AllameDehkhoda.Domain.Interfacies
{
    public interface IBorrowRepository : IRepository<Borrow>
    {
        Task<List<Borrow>> GetAllBorrowReportAsync(DateTime fromDate, DateTime toDate, string? ssn, string? titleBook,string? status);
        Task<bool> HasActiveBorrowAsync(int bookid, int memberid);
        Task<List<Borrow>> GetAllBorrowWithMemberAndBook();
    }
}
