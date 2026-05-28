using AllameDehkhoda.Application.Common;
using AllameDehkhoda.Application.DTO;
using AllameDehkhoda.Application.Interfaces;
using AllameDehkhoda.Domain.Entities;
using AllameDehkhoda.Domain.Interfacies;
using Microsoft.Extensions.Caching.Memory;

namespace AllameDehkhoda.Application.Service
{
    public class BorrowService : IBorrowService
    {
        private readonly IBorrowRepository _borrowRepository;
        private readonly IBookRepository _bookRepository;
        private readonly IMemberRepository _memberRepository;
        private readonly IMemoryCache _cache;
        public BorrowService(IBorrowRepository borrowRepository, IBookRepository bookRepository, IMemberRepository memberRepository, IMemoryCache cache)
        {
            _borrowRepository = borrowRepository;
            _bookRepository = bookRepository;
            _memberRepository = memberRepository;
            _cache = cache;
        }

        public async Task<ServiceResult> AddBorrowAsync(BorrowDTO borrowDTO)
        {
            try
            {
                Book book = await _bookRepository.GetByIdAsync(borrowDTO.BookId);
                bool memberHasThisBook = await _borrowRepository.HasActiveBorrowAsync(borrowDTO.BookId, borrowDTO.MemberId);
                if (book == null)
                    return ServiceResult.Failure(AppMessage.BookNotFound);
                else if (memberHasThisBook)
                    return ServiceResult.Failure(AppMessage.MemberHaveBook);
                var activeBorrows = await _borrowRepository.FindAsync(br => br.BookId == borrowDTO.BookId && !br.IsReturn);
                int active = activeBorrows.Count;
                if (book.TotalCount - active <= 0)
                    return ServiceResult.Failure(AppMessage.BookNotExistsForBorrow);
                else
                {
                    Borrow borrow = new Borrow
                    {
                        BorrowDate = borrowDTO.BorrowDate,
                        IsReturn = false,
                        DouDate = borrowDTO.DouDate,
                        BookId = borrowDTO.BookId,
                        MemberId = borrowDTO.MemberId,
                    };
                    await _borrowRepository.AddAsync(borrow);
                    return ServiceResult.Success(AppMessage.BorrowAdded);
                }
            }
            catch
            {
                return ServiceResult.Failure(AppMessage.UnknowError);
            }
        }

        public async Task<ServiceResult> ReturnBorrowAsync(int id)
        {
            try
            {
                Borrow borrow = await _borrowRepository.GetByIdAsync(id);
                if (borrow == null)
                    return ServiceResult.Failure(AppMessage.BorrowNotFound);
                else if (borrow.IsReturn)
                    return ServiceResult.Failure(AppMessage.BorrowHasReturned);
                else
                {
                    borrow.IsReturn = true;
                    borrow.ReturnDate = DateTime.Now;
                    await _borrowRepository.UpdateAsync(borrow);
                    return ServiceResult.Success(AppMessage.BorrowIsReturned);
                }

            }
            catch
            {
                return ServiceResult.Failure(AppMessage.UnknowError);
            }
        }

        public async Task<List<BorrowDTO>> GetAllBorrowAsync(bool includeReturn = false)
        {
            List<Borrow> borrows;
            if (includeReturn)
            {
                borrows = await _borrowRepository.FindAsync(br => br.IsReturn);
            }
            else
            {
                borrows = await _borrowRepository.FindAsync(br => !br.IsReturn);
            }
            return borrows.Select(br => new BorrowDTO
            {
                Id = br.Id,
                BorrowDate = br.BorrowDate,
                ReturnDate = br.ReturnDate,
                DouDate = br.DouDate,
                IsReturn = br.IsReturn,
                BookId = br.BookId,
                MemberId = br.MemberId,
            }).ToList();

        }

        public async Task<List<BorrowReportDTO>> GetAllBorrowReportAsync(DateTime fromdate, DateTime todate, string? ssn, string? bookTitle, string? status)
        {
            var borrows = await _borrowRepository.GetAllBorrowReportAsync(fromdate, todate, ssn, bookTitle, status);
            return borrows.Select(br => new BorrowReportDTO
            {
                Id = br.Id,
                MemberName = br.Member.Firstname + " " + br.Member.Lastname,
                SSN = br.Member.SocialSecurityNumber,
                BookTitle = br.Book.Title,
                ISBN = br.Book.ISBN,
                BorrowDate = br.BorrowDate,
                ReturnDate = br.ReturnDate,
                DouDate = br.DouDate,
                status = br.IsReturn ? "بازگشت داده شده" : (br.DouDate >= DateTime.Now ? "در امانت" : "موعد گذشته"),
            }).ToList();
        }

        public async Task<(BookDTO book, MemberDTO member)> GetBookAndMemberAsync(string isbn, string ssn)
        {
            var bookTask = _cache.GetOrCreateAsync($"book_{isbn}", async entry =>
            {
                entry.SlidingExpiration = TimeSpan.FromMinutes(10);
                return await _bookRepository.GetBookByIsbnAsync(isbn);
            });

            var memberTask = _cache.GetOrCreateAsync($"member_{ssn}", async entry =>
            {
                entry.SlidingExpiration = TimeSpan.FromMinutes(10);
                return await _memberRepository.GetMemberBySSN(ssn);
            });
            var avialableCountTask = _bookRepository.GetAvialableCountByIsbnAsync(isbn);

            await Task.WhenAll(bookTask, memberTask, avialableCountTask);

            var bookEntity = await bookTask;
            var memberEntity = await memberTask;
            var avialableCount = await avialableCountTask;

            if (bookEntity == null || memberEntity == null)
            {
                return (null, null);
            }

            return (
                new BookDTO
                {
                    Id = bookEntity.Id,
                    ISBN = bookEntity.ISBN,
                    Title = bookEntity.Title,
                    AutherName = bookEntity.AutherName,
                    TotalCount = bookEntity.TotalCount,
                    AvialableCount = avialableCount,
                    IsDeleted = bookEntity.IsDeleted,
                    CategoryId = bookEntity.CategoryId,
                    PublishYear = bookEntity.PublishYear
                },
                new MemberDTO
                {
                    Id = memberEntity.Id,
                    Firstname = memberEntity.Firstname,
                    Lastname = memberEntity.Lastname,
                    SSN = memberEntity.SocialSecurityNumber,
                    PhoneNumber = memberEntity.PhoneNumber,
                    Address = memberEntity.Address,
                    RegisterDate = memberEntity.RegisterDate,
                    IsDeleted = memberEntity.IsDeleted,
                    Status = memberEntity.IsDeleted ? "حذف شده" : "حذف نشده"
                }
            );
        }

        public async Task<BorrowDTO> GetBorrowByIdAsync(int id)
        {
            Borrow borrow = await _borrowRepository.GetByIdAsync(id);
            return new BorrowDTO
            {
                Id = borrow.Id,
                BorrowDate = borrow.BorrowDate,
                ReturnDate = borrow.ReturnDate,
                DouDate = borrow.DouDate,
                IsReturn = borrow.IsReturn,
                MemberId = borrow.MemberId,
                BookId = borrow.BookId,
            };
        }

        public async Task<(BorrowDTO borrow, MemberDTO member, BookDTO book)> GetBorrowInfoFromReturn(int borrowId)
        {
            Borrow borrowIsAviale = await _borrowRepository.GetByIdAsync(borrowId);
            if (borrowIsAviale != null)
            {
                var borrowTask = _cache.GetOrCreateAsync($"borrow_{borrowId}", async entry =>
                {
                    entry.SlidingExpiration = TimeSpan.FromMinutes(10);
                    return await _borrowRepository.GetByIdAsync(borrowId);
                });
                var borrowEntity = await borrowTask;
                var bookTask = _cache.GetOrCreateAsync($"book_{borrowEntity.BookId}", async entry =>
                {
                    entry.SlidingExpiration = TimeSpan.FromMinutes(10);
                    return await _bookRepository.GetByIdAsync(borrowEntity.BookId);
                });
                var memberTask = _cache.GetOrCreateAsync($"member{borrowEntity.MemberId}", async entry =>
                {
                    entry.SlidingExpiration = TimeSpan.FromMinutes(10);
                    return await _memberRepository.GetByIdAsync(borrowEntity.MemberId);
                });
                await Task.WhenAll(memberTask, bookTask, borrowTask);
                var borrow = await borrowTask;
                var member = await memberTask;
                var book = await bookTask;
                if (book == null || member == null || borrow == null)
                {
                    return (null, null, null);
                }
                return (new BorrowDTO
                {
                    Id = borrow.Id,
                    BorrowDate = borrow.BorrowDate,
                    ReturnDate = borrow.ReturnDate,
                    DouDate = borrow.DouDate,
                    IsReturn = borrow.IsReturn,
                    MemberId = borrow.MemberId,
                    BookId = borrow.BookId,
                    Status = borrow.IsReturn ? "بازگشت داده شده" : (borrow.DouDate >= DateTime.Now ? "در امانت" : "موعد گذشته")
                }, new MemberDTO
                {
                    Id = member.Id,
                    Firstname = member.Firstname,
                    Lastname = member.Lastname,
                    SSN = member.SocialSecurityNumber,
                    PhoneNumber = member.PhoneNumber,
                    Address = member.Address,
                    RegisterDate = member.RegisterDate,
                    IsDeleted = member.IsDeleted,
                    Status = member.IsDeleted ? "حذف شده" : "حذف نشده"
                }, new BookDTO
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
                });
            }
            else
            {
                return (null, null, null);
            }
        }

        public async Task<ServiceResult> UpdateBorrowAsync(BorrowDTO borrowDTO)
        {
            try
            {
                Borrow borrow = await _borrowRepository.GetByIdAsync(borrowDTO.Id);
                if (borrow == null)
                    return ServiceResult.Failure(AppMessage.BorrowNotFound);
                borrow.Id = borrowDTO.Id;
                borrow.BorrowDate = borrowDTO.BorrowDate;
                borrow.ReturnDate = borrowDTO.ReturnDate;
                borrow.DouDate = borrowDTO.DouDate;
                borrow.IsReturn = borrowDTO.IsReturn;
                borrow.MemberId = borrowDTO.MemberId;
                borrow.BookId = borrowDTO.BookId;
                await _borrowRepository.UpdateAsync(borrow);
                return ServiceResult.Success(AppMessage.BorrowIsReturned);
            }
            catch
            {
                return ServiceResult.Failure(AppMessage.UnknowError);
            }
        }
        public async Task<List<BorrowDTO>> GetAllBorrowsAsync()
        {
            var borrows = await _borrowRepository.GetAllBorrowWithMemberAndBook();
            return borrows.Select(br => new BorrowDTO
            {
                Id = br.Id,
                BookDTO = new BookDTO
                {
                    Id = br.BookId,
                    ISBN = br.Book.ISBN,
                    Title = br.Book.Title,
                    AutherName = br.Book.AutherName,
                    TotalCount = br.Book.TotalCount,
                    AvialableCount = br.Book.AvailableCount,
                    IsDeleted = br.Book.IsDeleted,
                    CategoryId = br.Book.CategoryId,
                    PublishYear = br.Book.PublishYear
                },
                MemberDTO = new MemberDTO
                {
                    Id = br.MemberId,
                    Firstname = br.Member.Firstname,
                    Lastname = br.Member.Lastname,
                    SSN = br.Member.SocialSecurityNumber,
                    PhoneNumber = br.Member.PhoneNumber,
                    Address = br.Member.Address,
                    RegisterDate = br.Member.RegisterDate,
                    IsDeleted = br.Member.IsDeleted,
                    Status = br.Member.IsDeleted ? "حذف شده" : "حذف نشده"
                },
                BookId = br.BookId,
                MemberId = br.MemberId,
                BorrowDate = br.BorrowDate,
                DouDate = br.DouDate,
                IsReturn = br.IsReturn,
                ReturnDate = br.ReturnDate,
                Status = br.IsReturn ? "بازگشت داده شده" : (br.DouDate >= DateTime.Now ? "در امانت" : "موعد گذشته")
            }).OrderByDescending(br => br.Id).ToList();
        }
    }
}
