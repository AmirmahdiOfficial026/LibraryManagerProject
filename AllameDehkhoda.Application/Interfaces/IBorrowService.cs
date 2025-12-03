
using AllameDehkhoda.Application.Common;
using AllameDehkhoda.Application.DTO;

namespace AllameDehkhoda.Application.Interfaces
{
    public interface IBorrowService
    {
        Task<List<BorrowDTO>> GetAllBorrowAsync(bool includeReturn = false);
        Task<BorrowDTO> GetBorrowByIdAsync(int id);
        Task<ServiceResult> AddBorrowAsync(BorrowDTO borrowDTO);
        Task<ServiceResult> UpdateBorrowAsync(BorrowDTO borrowDTO);
        Task<ServiceResult> DeleteBorrowAsync(int id);
        Task<List<BorrowReportDTO>> GetAllBorrowReportAsync(DateTime fromdate, DateTime todate,
            string? ssn, string? bookTitle, string? status);
    }
}
