using AllameDehkhoda.Application.Common;
using AllameDehkhoda.Application.DTO;
using AllameDehkhoda.Application.Interfaces;
using AllameDehkhoda.Domain.Entities;
using AllameDehkhoda.Domain.Interfacies;

namespace AllameDehkhoda.Application.Service
{
    public class BorrowService : IBorrowService
    {
        private readonly IBorrowRepository _borrowRepository;
        private readonly IBookRepository _bookRepository;
        public BorrowService(IBorrowRepository borrowRepository, IBookRepository bookRepository)
        {
            _borrowRepository = borrowRepository;
            _bookRepository = bookRepository;
        }

        public async Task<ServiceResult> AddBorrowAsync(BorrowDTO borrowDTO)
        {
            try
            {
                Book book = await _bookRepository.GetByIdAsync(borrowDTO.BookId);
                if (book == null)
                    return ServiceResult.Failure(AppMessage.BookNotFound);
                var activeBorrows = await _borrowRepository.FindAsync(br => br.Id == borrowDTO.Id && !br.IsReturn);
                int active = activeBorrows.Count;
                if (book.TotalCount - active <= 0)
                    return ServiceResult.Failure(AppMessage.BookNotExistsForBorrow);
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
            catch
            {
                return ServiceResult.Success(AppMessage.UnknowError);
            }
        }

        public async Task<ServiceResult> DeleteBorrowAsync(int id)
        {
            try
            {
                await _borrowRepository.DeleteAsync(id);
                return ServiceResult.Success(AppMessage.BorrowDeleted);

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
    }
}
