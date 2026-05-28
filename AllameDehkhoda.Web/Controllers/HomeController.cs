using AllameDehkhoda.Application.Interfaces;
using AllameDehkhoda.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace AllameDehkhoda.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IBorrowService _borrowService;
        private readonly IBookService _bookService;
        public HomeController(IBorrowService borrowService, IBookService bookService)
        {
            _borrowService = borrowService;
            _bookService = bookService;
        }

        public async Task<IActionResult> Index()
        {
            var borrows = await _borrowService.GetAllBorrowsAsync();
            var books = await _bookService.GetAllBookAsync();
            var viewModel = new HomeViewModel
            {
                BorrowsInHomeViewModel = new BorrowsInHomeViewModel
                {
                    BorrowDTOs = borrows.Where(br => br.DouDate.Date == DateTime.Now.Date && !br.IsReturn).ToList(),
                    BookDTOs = books.OrderByDescending(b => b.BorrowCount).ToList()
                }

            };
            return View(viewModel);
        }
    }
}
