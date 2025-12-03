
using AllameDehkhoda.Application.Common;
using AllameDehkhoda.Application.DTO;
using AllameDehkhoda.Application.Interfaces;
using AllameDehkhoda.Domain.Entities;
using AllameDehkhoda.Domain.Interfacies;

namespace AllameDehkhoda.Application.Service
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;
        private readonly IBorrowRepository _borrowRepository;
        public BookService(IBookRepository bookRepository, IBorrowRepository borrowRepository)
        {
            _bookRepository = bookRepository;
            _borrowRepository = borrowRepository;
        }
        public async Task<ServiceResult> AddBookAsync(BookDTO bookDTO)
        {
            try
            {
                Book book = new Book()
                {
                    Id = bookDTO.Id,
                    Title = bookDTO.Title,
                    ISBN = bookDTO.ISBN,
                    AutherName = bookDTO.AutherName,
                    TotalCount = bookDTO.TotalCount,
                    AvailableCount = bookDTO.AvialableCount,
                    IsDeleted = bookDTO.IsDeleted,
                    PublishYear = bookDTO.PublishYear,
                    CategoryId = bookDTO.CategoryId,
                };
                await _bookRepository.AddAsync(book);
                return ServiceResult.Success(AppMessage.BookAdded);
            }
            catch
            {
                return ServiceResult.Failure(AppMessage.UnknowError);
            }
        }

        public async Task<ServiceResult> DeleteBookAsync(int id)
        {
            try
            {
                var book = await _bookRepository.GetByIdAsync(id);
                book.Borrrows = await _borrowRepository.FindAsync(br => br.BookId == id);
                if (book == null)
                    return ServiceResult.Failure(AppMessage.BookNotFound);
                else if (book.IsDeleted)
                    return ServiceResult.Failure(AppMessage.BookAlreadyDeleted);
                else if (book.Borrrows.Count(br => !br.IsReturn) > 0)
                {
                    return ServiceResult.Failure(AppMessage.BookHasBorrow);
                }
                book.IsDeleted = true;
                await _bookRepository.UpdateAsync(book);
                return ServiceResult.Success(AppMessage.BookDeleted);
            }
            catch
            {
                return ServiceResult.Failure(AppMessage.UnknowError);
            }
        }

        public async Task<List<BookDTO>> GetAllBookAsync(bool includeDeleted = false)
        {
            List<Book> books;
            if (includeDeleted)
            {
                books = await _bookRepository.FindAsync(b => b.IsDeleted);
            }
            else
            {
                books = await _bookRepository.FindAsync(b => !b.IsDeleted);
            }
            return books.Select(b => new BookDTO
            {
                Id = b.Id,
                Title = b.Title,
                ISBN = b.ISBN,
                AutherName = b.AutherName,
                TotalCount = b.TotalCount,
                AvialableCount = b.AvailableCount,
                IsDeleted = b.IsDeleted,
                CategoryId = b.CategoryId,
                PublishYear = b.PublishYear,
            }).ToList();
        }

        public async Task<BookDTO> GetBookByIdAsync(int id)
        {
            Book book = await _bookRepository.GetByIdAsync(id);
            if (book == null)
                return null;
            else
                return new BookDTO
                {
                    Id = book.Id,
                    ISBN = book.ISBN,
                    Title = book.Title,
                    AutherName = book.AutherName,
                    TotalCount = book.TotalCount,
                    AvialableCount = book.AvailableCount,
                    IsDeleted = book.IsDeleted,
                    CategoryId = book.CategoryId,
                    PublishYear = book.PublishYear
                };
        }

        public async Task<BookDTO> GetBookByIsbnAsync(string isbn)
        {
            Book book = await _bookRepository.GetBookByIsbnAsync(isbn);
            if (book == null) return null;
            var avialableCount = await _bookRepository.GetAvialableCountByIsbnAsync(isbn);
            return new BookDTO
            {
                Id = book.Id,
                ISBN = book.ISBN,
                Title = book.Title,
                AutherName = book.AutherName,
                AvialableCount = avialableCount,
                TotalCount = book.TotalCount,
                PublishYear = book.PublishYear,
                IsDeleted = book.IsDeleted,
                CategoryId = book.CategoryId,
            };
        }

        public async Task<List<BookReportDTO>> GetReportBookDTO(string? isbn, string? title)
        {
            var books = await _bookRepository.GetAllBookReportAsync(isbn, title);
            return books.Select(b => new BookReportDTO
            {
                Id = b.Id,
                Title = b.Title,
                ISBN = b.ISBN,
                AutherName = b.AutherName,
                PublishYear = b.PublishYear,
                TotalBorrow = b.Borrrows.Count(),
                ReturnCount = b.Borrrows.Count(br => br.IsReturn),
                ActiveCount = b.Borrrows.Count(br => !br.IsReturn && br.DouDate >= DateTime.Now),
                OverDouCount = b.Borrrows.Count(br => !br.IsDeleted && br.DouDate < DateTime.Now),
            }).ToList();
        }

        public async Task<ServiceResult> RestoreBookAsync(int id)
        {
            try
            {
                Book book = await _bookRepository.GetByIdAsync(id);
                if (book == null)
                    return ServiceResult.Failure(AppMessage.BookNotFound);
                if (book.IsDeleted == false)
                    return ServiceResult.Failure(AppMessage.BookUnAlreadyDeleted);
                else
                {
                    book.IsDeleted = false;
                    await _bookRepository.UpdateAsync(book);
                    return ServiceResult.Success(AppMessage.BookRestored);
                }
            }
            catch
            {
                return ServiceResult.Failure(AppMessage.UnknowError);
            }
        }

        public async Task<ServiceResult> UpdateBookAsync(BookDTO bookDTO)
        {
            try
            {
                Book book = await _bookRepository.GetByIdAsync(bookDTO.Id);
                if (book == null)
                    return ServiceResult.Failure(AppMessage.BookNotFound);
                else
                {
                    book.Title = bookDTO.Title;
                    book.ISBN = bookDTO.ISBN;
                    book.AutherName = bookDTO.AutherName;
                    book.TotalCount = bookDTO.TotalCount;
                    book.CategoryId = bookDTO.CategoryId;
                    book.PublishYear = bookDTO.PublishYear;
                    await _bookRepository.UpdateAsync(book);
                    return ServiceResult.Success(AppMessage.BookUpdated);
                }
            }
            catch
            {
                return ServiceResult.Failure(AppMessage.UnknowError);
            }
        }
    }
}
