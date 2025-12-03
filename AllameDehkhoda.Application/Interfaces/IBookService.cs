
using AllameDehkhoda.Application.Common;
using AllameDehkhoda.Application.DTO;

namespace AllameDehkhoda.Application.Interfaces
{
    public interface IBookService
    {
        Task<List<BookDTO>> GetAllBookAsync(bool includeDeleted = false);
        Task<BookDTO> GetBookByIdAsync(int id);
        Task<ServiceResult> AddBookAsync(BookDTO bookDTO);
        Task<ServiceResult> UpdateBookAsync(BookDTO bookDTO);
        Task<ServiceResult> DeleteBookAsync(int id);
        Task<ServiceResult> RestoreBookAsync(int id);
        Task<BookDTO> GetBookByIsbnAsync(string isbn);
        Task<List<BookReportDTO>> GetReportBookDTO(string? isbn, string? title);
    }
}
