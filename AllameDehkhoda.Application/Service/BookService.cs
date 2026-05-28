
using AllameDehkhoda.Application.Common;
using AllameDehkhoda.Application.DTO;
using AllameDehkhoda.Application.Interfaces;
using AllameDehkhoda.Domain.Entities;
using AllameDehkhoda.Domain.Interfacies;
using System.Globalization;
using System.Text.RegularExpressions;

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
        public async Task<ServiceResult> AddBookAsync(BookDTO bookDto)
        {
            try
            {

                Regex persianLettersComplete = new Regex(@"[\u0600-\u06FF\u0750-\u077F\u08A0-\u08FF\uFB50-\uFDFF\uFE70-\uFEFF]");
                var IsAvailbe = await _bookRepository.GetBookByIsbnAsync(bookDto.ISBN);
                if (IsAvailbe == null)
                {
                    if (!Regex.IsMatch(bookDto.ISBN, @"^\d{5,}$"))
                    {
                        return ServiceResult.Failure(AppMessage.ISBNNotTrue);
                    }
                    else if (!persianLettersComplete.IsMatch(bookDto.Title))
                    {
                        return ServiceResult.Failure(AppMessage.TitleWasFarsi);
                    }
                    else if (!persianLettersComplete.IsMatch(bookDto.AutherName))
                    {
                        return ServiceResult.Failure(AppMessage.AutherWasFarsi);
                    }
                    else
                    {
                        Book book = new Book
                        {
                            ISBN = bookDto.ISBN,
                            Title = bookDto.Title,
                            AutherName = bookDto.AutherName,
                            TotalCount = bookDto.TotalCount,
                            AvailableCount = bookDto.AvialableCount,
                            PublishYear = bookDto.PublishYear,
                            IsDeleted = false,
                            CategoryId = bookDto.CategoryId,
                        };
                        await _bookRepository.AddAsync(book);
                        return ServiceResult.Success(AppMessage.BookAdded);
                    }
                }
                return ServiceResult.Failure(AppMessage.ISBNIsAvaile);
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
                books = await _bookRepository.GetAllBookReportAsync(null,null);
                books = books.Where(b => b.IsDeleted).OrderBy(b=>b.Id).ToList();
            }
            else
            {
                books = await _bookRepository.GetAllBookReportAsync(null, null);
                books = books.Where(b => !b.IsDeleted).OrderBy(b => b.Id).ToList();
            }
            return books.Select(b => new BookDTO
            {
                Id = b.Id,
                Title = b.Title,
                ISBN = b.ISBN,
                AutherName = b.AutherName,
                TotalCount = b.TotalCount,
                AvialableCount = b.TotalCount - b.Borrrows.Count(br => br.BookId == b.Id && !br.IsReturn),
                IsDeleted = b.IsDeleted,
                CategoryId = b.CategoryId,
                Category = new CategoryDTO
                {
                    Id = b.CategoryId,
                    Name = b.Category.Name,
                    Description = b.Category.Description,
                },
                PublishYear = b.PublishYear,
                BorrowCount = b.Borrrows.Count(br => br.BookId == b.Id)
            }).ToList();
        }

        public async Task<BookDTO> GetBookByIdAsync(int id)
        {
            Book book = await _bookRepository.GetByIdAsync(id);
            var avialableCount = await _bookRepository.GetAvialableCountByIsbnAsync(book.ISBN);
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
                    AvialableCount = avialableCount,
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
                Category = new CategoryDTO
                {
                    Id = book.CategoryId,
                    Name = book.Category.Name
                },
                CategoryId = book.CategoryId,
                Status = book.IsDeleted ? "حذف شده" : "موجود",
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
                Book book = await _bookRepository.GetBookByIsbnAsync(bookDTO.ISBN);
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
