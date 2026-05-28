using AllameDehkhoda.Application.DTO;
using AllameDehkhoda.Application.Interfaces;
using AllameDehkhoda.Domain.Entities;
using AllameDehkhoda.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace AllameDehkhoda.Web.Controllers
{
    public class BookServiceController : Controller
    {
        private readonly IBookService _bookService;
        private readonly ICategoryService _categoryService;
        public BookServiceController(IBookService bookService, ICategoryService categoryService)
        {
            _bookService = bookService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index()
        {
            var viewModel = new BookServiceViewModel
            {
                EditBookViewModel = new EditBookViewModel
                {
                    BookDto = new BookDTO(),
                    CategoryDtos = await _categoryService.GetAllCategoryAsync()
                },
                RemoveBookViewModel = new RemoveBookViewModel
                {
                    BookDto = null
                },
                BookFilterViewModel = new BookFilterViewModel
                {
                    StatusValue = 1,
                    CategoryValue = 0,
                    BookDtos = await _bookService.GetAllBookAsync(),
                    CategorieDtos = await _categoryService.GetAllCategoryAsync(),
                },
                BookInfoViewModel = new BookInfoViewModel
                {
                    BookDTO = null,
                    CategoryName = null,
                }
            };
            return View(viewModel);
        }
        public async Task<IActionResult> AddBook(string isbn, string title, string description, string authername, int count,
            int publishyear, int categoryid)
        {
            if (!string.IsNullOrEmpty(isbn) || !string.IsNullOrEmpty(title) || !string.IsNullOrEmpty(description) ||
                !string.IsNullOrEmpty(authername))
            {
                BookDTO book = new BookDTO
                {
                    ISBN = isbn.Trim(),
                    Title = title.Trim(),
                    AutherName = authername.Trim(),
                    TotalCount = count,
                    AvialableCount = count,
                    PublishYear = publishyear,
                    CategoryId = categoryid,
                    IsDeleted = false,
                };
                var result = await _bookService.AddBookAsync(book);
                return View("ShowMessageService", result);
            }
            else
            {
                TempData["ErrorService"] = "لطفا تمامی فیلد هارا پر کنید";
                return View("ShowMessageService");
            }
        }
        public async Task<IActionResult> EditBook(string isbnEdit, string titleEdit, string descriptionEdit, string authernameEdit, int countEdit,
            int publishyearEdit, int categoryidEdit)
        {
            if (!string.IsNullOrEmpty(isbnEdit) || !string.IsNullOrEmpty(titleEdit) || !string.IsNullOrEmpty(descriptionEdit) ||
                    !string.IsNullOrEmpty(authernameEdit))
            {
                BookDTO book = new BookDTO
                {
                    ISBN = isbnEdit.Trim(),
                    Title = titleEdit.Trim(),
                    AutherName = authernameEdit.Trim(),
                    TotalCount = countEdit,
                    PublishYear = publishyearEdit,
                    CategoryId = categoryidEdit,
                };
                var result = await _bookService.UpdateBookAsync(book);
                return View("ShowMessageService", result);
            }
            TempData["ErrorService"] = "لطفا تمامی فیلد هارا پر کنید";
            return View("ShowMessageService");
        }
        public async Task<IActionResult> RemoveBook(string isbnRemove)
        {
            if (!string.IsNullOrEmpty(isbnRemove))
            {
                BookDTO book = await _bookService.GetBookByIsbnAsync(isbnRemove);
                var result = await _bookService.DeleteBookAsync(book.Id);
                return View("ShowMessageService", result);
            }
            TempData["ErrorService"] = "لطفا فیلد کدشابک را پر کنید";
            return View("ShowMessageService");
        }
        public async Task<IActionResult> RestoreBook(string isbnRestore)
        {
            if (!string.IsNullOrEmpty(isbnRestore))
            {
                BookDTO book = await _bookService.GetBookByIsbnAsync(isbnRestore);
                var result = await _bookService.RestoreBookAsync(book.Id);
                return View("ShowMessageService", result);
            }
            TempData["ErrorService"] = "لطفا فیلد کدشابک را پر کنید";
            return View("ShowMessageService");
        }
        public async Task<IActionResult> EditSerachBox(string isbnSearch)
        {
            if (!string.IsNullOrEmpty(isbnSearch))
            {
                BookDTO book = await _bookService.GetBookByIsbnAsync(isbnSearch);
                if (book == null)
                {
                    TempData["ErrorService"] = "کتابی با این کدشابک یافت نشد";
                    return View("ShowMessageService");
                }
                else if (book.IsDeleted == true)
                {
                    TempData["ErrorService"] = "کتابی با این کدشابک یافت نشد";
                    return View("ShowMessageService");
                }
                else
                {
                    var viewModel = new BookServiceViewModel()
                    {
                        EditBookViewModel = new EditBookViewModel()
                        {
                            BookDto = book,
                            CategoryDtos = await _categoryService.GetAllCategoryAsync()
                        },
                        RemoveBookViewModel = new RemoveBookViewModel()
                        {
                            BookDto = null
                        },
                        BookFilterViewModel = new BookFilterViewModel()
                        {
                            BookDtos = await _bookService.GetAllBookAsync(),
                            CategorieDtos = await _categoryService.GetAllCategoryAsync(),
                            CategoryValue = 0,
                            StatusValue = 0,
                        },
                        BookInfoViewModel = new BookInfoViewModel
                        {
                            BookDTO = null,
                            CategoryName = null,
                        }
                    };
                    return View("Index", viewModel);
                }
            }
            TempData["ErrorService"] = "لطفا فیلد کدشابک را پر کنید";
            return View("ShowMessageService");
        }
        public async Task<IActionResult> RemoveSerachBox(string isbnSearchDeleted)
        {
            if (!string.IsNullOrEmpty(isbnSearchDeleted))
            {
                BookDTO book = await _bookService.GetBookByIsbnAsync(isbnSearchDeleted);
                if (book == null)
                {
                    TempData["ErrorService"] = "کتابی با این کدشابک یافت نشد";
                    return View("ShowMessageService");
                }
                else
                {
                    var viewModel = new BookServiceViewModel()
                    {
                        EditBookViewModel = new EditBookViewModel()
                        {
                            BookDto = null,
                            CategoryDtos = await _categoryService.GetAllCategoryAsync()
                        },
                        RemoveBookViewModel = new RemoveBookViewModel()
                        {
                            BookDto = book
                        },
                        BookFilterViewModel = new BookFilterViewModel()
                        {
                            BookDtos = await _bookService.GetAllBookAsync(),
                            CategorieDtos = await _categoryService.GetAllCategoryAsync(),
                            CategoryValue = 0,
                            StatusValue = 0,
                        },
                        BookInfoViewModel = new BookInfoViewModel
                        {
                            BookDTO = null,
                            CategoryName = null,
                        }
                    };
                    return View("Index", viewModel);
                }
            }
            TempData["ErrorService"] = "لطفا فیلد کدشابک را پر کنید";
            return View("ShowMessageService");
        }
        public async Task<IActionResult> FilterBooks(int statusValue, int categoryValue)
        {
            List<BookDTO> books = await _bookService.GetAllBookAsync();
            switch (statusValue)
            {
                case 2:
                    books = books.Where(b => b.IsDeleted).ToList();
                    break;
                case 3:
                    books = books.Where(b => !b.IsDeleted).ToList();
                    break;
                default:
                    books = books.ToList();
                    break;
            }
            if (categoryValue > 0)
            {
                books = books.Where(b => b.CategoryId == categoryValue).ToList();
            }
            else
            {
                books = books.ToList();
            }
            if (books == null)
            {
                TempData["ErrorService"] = "کتابی با این شرط ها یافت نشد";
                return View("ShowMessageService");
            }
            var viewModel = new BookServiceViewModel()
            {
                EditBookViewModel = new EditBookViewModel()
                {
                    BookDto = null,
                    CategoryDtos = await _categoryService.GetAllCategoryAsync()
                },
                RemoveBookViewModel = new RemoveBookViewModel()
                {
                    BookDto = null
                },
                BookFilterViewModel = new BookFilterViewModel()
                {
                    CategorieDtos = await _categoryService.GetAllCategoryAsync(),
                    StatusValue = statusValue,
                    CategoryValue = categoryValue,
                    BookDtos = books,
                    CategoryName = await _categoryService.GetCategoryNameById(categoryValue),
                },
                BookInfoViewModel = new BookInfoViewModel
                {
                    BookDTO = null,
                    CategoryName = null,
                }
            };
            return View("Index", viewModel);
        }
        public async Task<IActionResult> ShowInfoByIsbn(string isbnSearchBook)
        {
            if (!string.IsNullOrEmpty(isbnSearchBook))
            {
                BookDTO book = await _bookService.GetBookByIsbnAsync(isbnSearchBook);
                if (book == null)
                {
                    TempData["ErrorService"] = "کتابی با این کدشابک یافت نشد";
                    return View("ShowMessageService");
                }
                else if (book.IsDeleted == true)
                {
                    TempData["ErrorService"] = "کتابی با این کدشابک یافت نشد";
                    return View("ShowMessageService");
                }
                else
                {
                    var viewModel = new BookServiceViewModel
                    {
                        EditBookViewModel = new EditBookViewModel()
                        {
                            BookDto = null,
                            CategoryDtos = await _categoryService.GetAllCategoryAsync()
                        },
                        RemoveBookViewModel = new RemoveBookViewModel()
                        {
                            BookDto = null,
                        },
                        BookFilterViewModel = new BookFilterViewModel()
                        {
                            BookDtos = await _bookService.GetAllBookAsync(),
                            CategorieDtos = await _categoryService.GetAllCategoryAsync(),
                            CategoryValue = 0,
                            StatusValue = 0,
                        },
                        BookInfoViewModel = new BookInfoViewModel
                        {
                            BookDTO = book,
                            CategoryName = await _categoryService.GetCategoryNameById(book.CategoryId),
                        }
                    };
                    return View("Index", viewModel);
                }
            }
            TempData["ErrorService"] = "لطفا فیلد کدشابک را پر کنید";
            return View("ShowMessageService");
        }
    }
}
