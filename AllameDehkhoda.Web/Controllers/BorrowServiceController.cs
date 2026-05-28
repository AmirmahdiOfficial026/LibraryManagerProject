using AllameDehkhoda.Application.DTO;
using AllameDehkhoda.Application.Interfaces;
using AllameDehkhoda.Domain.Entities;
using AllameDehkhoda.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace AllameDehkhoda.Web.Controllers
{
    public class BorrowServiceController : Controller
    {
        private readonly IBorrowService _borrowService;
        private readonly IBookService _bookService;
        private readonly IMemberService _memberService;

        public BorrowServiceController
            (IBorrowService borrowService, IBookService bookService, IMemberService memberService)
        {
            _borrowService = borrowService;
            _bookService = bookService;
            _memberService = memberService;
        }

        public async Task<IActionResult> Index()
        {
            var viewModel = new BorrowServiceViewModel
            {
                AddBorrowViewModel = new AddBorrowViewModel
                {
                    BookDTO = null,
                    MemberDTO = null,
                },
                ReturnBorrowViewModel = new ReturnBorrowViewModel
                {
                    BookDTO = null,
                    MemberDTO = null,
                    BorrowDTO = null,
                },
                BorrowsViewModel = new BorrowsViewModel
                {
                    BorrowsDTO = await _borrowService.GetAllBorrowsAsync(),
                    StatusValue = 1
                }
            };
            return View(viewModel);
        }
        public async Task<IActionResult> AddBorrow(int bookIdAddBorrow, int memberIdAddBorrow, DateTime BorrowDateAdded)
        {
            BorrowDTO borrow = new BorrowDTO
            {
                BookId = bookIdAddBorrow,
                MemberId = memberIdAddBorrow,
                BorrowDate = BorrowDateAdded,
                IsReturn = false,
                ReturnDate = null,
                DouDate = BorrowDateAdded.AddDays(14)
            };
            var result = await _borrowService.AddBorrowAsync(borrow);
            return View("ShowMessageService", result);
        }
        public async Task<IActionResult> SearchInfoBookAndMember(string isbnSearchAdd, string ssnSearchAdd)
        {
            if (!string.IsNullOrEmpty(isbnSearchAdd) || !string.IsNullOrEmpty(ssnSearchAdd))
            {
                var (book, member) = await _borrowService.GetBookAndMemberAsync(isbnSearchAdd, ssnSearchAdd);
                if (member != null && book != null)
                {
                    var viewModel = new BorrowServiceViewModel
                    {
                        AddBorrowViewModel = new AddBorrowViewModel
                        {
                            BookDTO = book,
                            MemberDTO = member
                        },
                        ReturnBorrowViewModel = new ReturnBorrowViewModel
                        {
                            BookDTO = null,
                            MemberDTO = null,
                            BorrowDTO = null,
                        },
                        BorrowsViewModel = new BorrowsViewModel
                        {
                            BorrowsDTO = await _borrowService.GetAllBorrowsAsync(),
                            StatusValue = 1
                        }
                    };
                    return View("Index", viewModel);
                }
                else
                {
                    TempData["ErrorService"] = "کتابی با این کدشابک یا کاربری با این کدملی یافت نشد";
                    return View("ShowMessageService");
                }
            }
            else
            {
                TempData["ErrorService"] = "لطفا تمامی فیلد هارا پر کنید";
                return View("ShowMessageService");
            }
        }
        public async Task<IActionResult> ReturnBorrow(int borrowIdFromRemove)
        {
            if (borrowIdFromRemove > 0)
            {
                var result = await _borrowService.ReturnBorrowAsync(borrowIdFromRemove);
                return View("ShowMessageService", result);
            }
            else
            {
                TempData["ErrorService"] = "امانتی با این شناسه یاقت نشد";
                return View("ShowMessageService");
            }
        }
        public async Task<IActionResult> SearchBorrowInfoFromReturn(int BorrowIdReturned)
        {
            if (BorrowIdReturned > 0)
            {
                var (borrow, member, book) = await _borrowService.GetBorrowInfoFromReturn(BorrowIdReturned);
                if (borrow != null && member != null && book != null)
                {
                    if (!borrow.IsReturn)
                    {
                        var modelView = new BorrowServiceViewModel
                        {
                            AddBorrowViewModel = new AddBorrowViewModel
                            {
                                BookDTO = null,
                                MemberDTO = null
                            },
                            ReturnBorrowViewModel = new ReturnBorrowViewModel
                            {
                                BookDTO = book,
                                BorrowDTO = borrow,
                                MemberDTO = member,
                            },
                            BorrowsViewModel = new BorrowsViewModel
                            {
                                BorrowsDTO = await _borrowService.GetAllBorrowsAsync(),
                                StatusValue = 1
                            }
                        };
                        return View("Index", modelView);
                    }
                    TempData["ErrorService"] = "امانتی با این شناسه قبلا بازگشت داده شده";
                    return View("ShowMessageService");
                }
                else
                {
                    TempData["ErrorService"] = "امانتی با این شناسه یافت نشد";
                    return View("ShowMessageService");
                }
            }
            TempData["ErrorService"] = "لطفا شناسه امانت را وارد کنید";
            return View("ShowMessageService");
        }
        public async Task<IActionResult> FilterBorrows(int statusValue)
        {
            List<BorrowDTO> Borrows = await _borrowService.GetAllBorrowsAsync();
            switch (statusValue)
            {
                case 1:
                    Borrows = Borrows;
                    break;
                case 2:
                    Borrows = Borrows.Where(br => br.IsReturn).ToList();
                    break;
                case 3:
                    Borrows = Borrows.Where(br => !br.IsReturn && br.DouDate >= DateTime.Now).ToList();
                    break;
                case 4:
                    Borrows = Borrows.Where(br => !br.IsReturn && br.DouDate < DateTime.Now).ToList();
                    break;
            }
            var modelView = new BorrowServiceViewModel
            {
                AddBorrowViewModel = new AddBorrowViewModel
                {
                    BookDTO = null,
                    MemberDTO = null
                },
                ReturnBorrowViewModel = new ReturnBorrowViewModel
                {
                    BookDTO = null,
                    BorrowDTO = null,
                    MemberDTO = null,
                },
                BorrowsViewModel = new BorrowsViewModel
                {
                    BorrowsDTO = Borrows,
                    StatusValue = statusValue
                }
            };
            return View("Index", modelView);

        }

    }
}
