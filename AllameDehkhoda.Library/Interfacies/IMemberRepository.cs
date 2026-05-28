using AllameDehkhoda.Domain.Entities;

namespace AllameDehkhoda.Domain.Interfacies
{
    public interface IMemberRepository : IRepository<Member>
    {
        Task<Member> GetMemberBySSN(string ssn);
        Task<Member> GetMemberAndBorrowsAsync(string ssn);
        Task<List<Member>> GetReportDataAsync(string? ssn, string? fname, string? lname, string status);
    }
}
