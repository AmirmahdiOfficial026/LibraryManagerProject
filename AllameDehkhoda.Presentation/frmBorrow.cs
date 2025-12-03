using AllameDehkhoda.Application.DTO;
using AllameDehkhoda.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AllameDehkhoda.Presentation
{
    public partial class frmBorrow : Form
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IBorrowService _borrowService;
        private readonly IMemberService _memberService;
        private readonly IBookService _bookService;
        private MemberDTO? _selectMember;
        private BookDTO? _selectBook;
        private Regex Number = new Regex("^\\d+$");

        public frmBorrow(IServiceProvider serviceProvider, IBorrowService borrowService, IBookService bookService, IMemberService memberService)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
            _borrowService = borrowService;
            _bookService = bookService;
            _memberService = memberService;
        }

        private void ftmBook_Click(object sender, EventArgs e)
        {
            using var scope = _serviceProvider.CreateAsyncScope();
            var form = scope.ServiceProvider.GetRequiredService<frmBook>();
            form.ShowDialog();
        }

        private void frmMember_Click(object sender, EventArgs e)
        {
            using var scope = _serviceProvider.CreateAsyncScope();
            var form = scope.ServiceProvider.GetRequiredService<frmMember>();
            form.ShowDialog();
        }

        private void menuExit_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }
        private async Task LoadFormAsync()
        {
            var borrows = await _borrowService.GetAllBorrowAsync(chkIsReturn.Checked);
            var members = await _memberService.GetAllMemberAsync();
            var books = await _bookService.GetAllBookAsync();
            dgvBorrows.DataSource = null;
            dgvBorrows.AutoGenerateColumns = true;
            dgvBorrows.DataSource = borrows.Select(br => new
            {
                شناسه = br.Id,
                شناسه_کتاب = br.BookId,
                نام_کتاب = GetBookName(books, br.BookId),
                شناسه_عضو = br.MemberId,
                نام_عضو = GetMemberName(members, br.MemberId),
                تاریخ_امانت = ToShamsi(br.BorrowDate),
                تاریخ_بازگشت = br.ReturnDate != null ? ToShamsi(br.ReturnDate.Value) : "در امانت",
                موعد_بازگشت = ToShamsi(br.DouDate),
                وضعیت = br.IsReturn ? "بازگشت داده شده" : (br.DouDate > DateTime.Now ? "در امانت" : "موعد گذشته"),
            }).OrderByDescending(b => b.موعد_بازگشت).ToList();
            dgvBorrows.ClearSelection();
        }
        private void ClearForm()
        {
            txtISBN.Text = string.Empty;
            txtSSN.Text = string.Empty;
            lblShowInfoBook.Text = string.Empty;
            lblShowInfoMember.Text = string.Empty;
            chkIsReturn.Checked = false;
            dtpBorrowDate.Value = DateTime.Now;
            dtpReturnDate.Value = DateTime.Now;
            txtISBN.Focus();
            dgvBorrows.ClearSelection();
        }

        private object ToShamsi(DateTime borrowDate)
        {
            PersianCalendar pc = new PersianCalendar();
            return $"{pc.GetYear(borrowDate)}\\{pc.GetMonth(borrowDate):00}\\{pc.GetDayOfMonth(borrowDate)}";
        }

        private object GetBookName(List<BookDTO> books, int bookId)
        {
            BookDTO book = books.SingleOrDefault(b => b.Id == bookId);
            return book == null ? "-" : $"{book.Title}";
        }

        private object GetMemberName(List<MemberDTO> members, int id)
        {
            MemberDTO member = members.SingleOrDefault(m => m.Id == id);
            return member == null ? "-" : $"{member.Firstname} {member.Lastname}";
        }
        private async void frmBorrow_Load(object sender, EventArgs e)
        {
            lblShowInfoBook.Text = string.Empty;
            lblShowInfoMember.Text = string.Empty;
            await LoadFormAsync();
        }

        private void btnClearForm_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private async void btnSearchBook_Click(object sender, EventArgs e)
        {
            string isbn = txtISBN.Text.Trim();
            if (string.IsNullOrWhiteSpace(isbn))
                MessageBox.Show("لطفا کد شابک کتاب را وارد کنید", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (!FormBookValidation())
                return;
            _selectBook = await _bookService.GetBookByIsbnAsync(isbn);
            if (_selectBook == null)
            {
                lblShowInfoBook.Text = "کتابی با این کد شابک یافت نشد";
                return;
            }
            lblShowInfoBook.Text = $"کدشابک : {_selectBook.ISBN}\n\n" +
                $"نام کتاب : {_selectBook.Title}\n\nتعداد موجود : {_selectBook.AvialableCount} از {_selectBook.TotalCount}";
            if (_selectBook.AvialableCount <= 0)
                MessageBox.Show("درحال حاضر نسخه ایی از این کتاب موجود نمی باشد", "توجه", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
        }

        private async void btnSerachMember_Click(object sender, EventArgs e)
        {
            string ssn = txtSSN.Text.Trim();
            if (string.IsNullOrWhiteSpace(ssn))
                MessageBox.Show("لطفا کد ملی کتاب را وارد کنید", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (!FormMemberValidation())
                return;
            _selectMember = await _memberService.GetMemberBySSN(ssn);
            if (_selectMember == null)
            {
                lblShowInfoMember.Text = "عضو با این کدملی یافت نشد";
                return;
            }
            lblShowInfoMember.Text = $"کدملی : {_selectMember.SSN}\n\n" +
                $"نام و نام خانوادگی : {_selectMember.Firstname + " " + _selectMember.Lastname}" +
                $"\n\nشماره تماس : {_selectMember.PhoneNumber}";
        }

        private async void chkIsReturn_CheckedChanged(object sender, EventArgs e)
        {
            await LoadFormAsync();
        }

        private async void btnAddBorrow_Click(object sender, EventArgs e)
        {
            if (_selectBook == null)
            {
                MessageBox.Show("لطفا کدشابک عضو را وارد کنید", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (_selectMember == null)
            {
                MessageBox.Show("لطفا کدملی عضو را وارد کنید", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (!FormBookValidation())
                return;
            else if (!FormMemberValidation())
                return;
            else if (_selectBook.AvialableCount <= 0)
            {
                MessageBox.Show("درحال حاضر نسخه ایی از این کتاب موجود نیست", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var allowBorrow = await _borrowService.GetAllBorrowAsync();
            bool memberHasThisBook = allowBorrow.Any(x => x.MemberId == _selectMember.Id && !x.IsReturn && x.BookId == _selectBook.Id);
            if (memberHasThisBook)
            {
                MessageBox.Show($"عضو با مشخصات : {_selectMember.Firstname} {_selectMember.Lastname}\n" +
                    $"هم کانون کتاب با مشخصات : {_selectBook.Title}\nرا در امانت دارد", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            BorrowDTO borrow = new BorrowDTO
            {
                BorrowDate = dtpBorrowDate.Value,
                ReturnDate = null,
                IsReturn = false,
                DouDate = dtpBorrowDate.Value.AddDays(14),
                BookId = _selectBook.Id,
                MemberId = _selectMember.Id,
            };
            var result = await _borrowService.AddBorrowAsync(borrow);
            MessageBox.Show(result.Message, result.IsSuccess ? "عملیات موفق" : "خطا", MessageBoxButtons.OK,
                result.IsSuccess ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            if (result.IsSuccess)
            {
                await LoadFormAsync();
                ClearForm();
            }
        }

        private async void dgvBorrows_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvBorrows.SelectedRows.Count == 0)
            {
                MessageBox.Show("لطفا یک ردیف را انتخاب کنید", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int borrowId = Convert.ToInt32(dgvBorrows.SelectedRows[0].Cells["شناسه"].Value);
            BorrowDTO borrow = await _borrowService.GetBorrowByIdAsync(borrowId);
            MemberDTO member = await _memberService.GetMemberByIdAsync(borrow.MemberId);
            BookDTO book = await _bookService.GetBookByIdAsync(borrow.BookId);
            txtSSN.Text = member.SSN;
            txtISBN.Text = book.ISBN;
            dtpBorrowDate.Value = borrow.BorrowDate;
        }

        private async void btnAddReturn_Click(object sender, EventArgs e)
        {
            if (dgvBorrows.SelectedRows.Count == 0)
            {
                MessageBox.Show("لطفا یک ردیف را انتخاب کنید", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int borrowId = Convert.ToInt32(dgvBorrows.SelectedRows[0].Cells["شناسه"].Value);
            BorrowDTO borrow = await _borrowService.GetBorrowByIdAsync(borrowId);
            if (borrow == null)
            {
                MessageBox.Show("اطلاعات مورد نظر یافت نشد", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (borrow.IsReturn)
            {
                MessageBox.Show("این کتاب قبلا بازگشت داده شده", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            borrow.ReturnDate = dtpReturnDate.Value;
            borrow.IsReturn = true;
            var result = await _borrowService.UpdateBorrowAsync(borrow);
            MessageBox.Show(result.Message, result.IsSuccess ? "عملیات موفق" : "خطا", MessageBoxButtons.OK,
                result.IsSuccess ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            if (result.IsSuccess)
            {
                await LoadFormAsync();
                ClearForm();
            }
        }

        private void frmReposrtBorrow_Click(object sender, EventArgs e)
        {
            using var scope = _serviceProvider.CreateAsyncScope();
            var form = scope.ServiceProvider.GetRequiredService<frmReport>();
            form.ShowDialog();
        }
        private bool FormBookValidation()
        {
            if (!Number.IsMatch(txtISBN.Text) || txtISBN.Text.Count() != 5)
            {
                MessageBox.Show("لطفا کدشابک را به درستی وارد کنید", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }
        private bool FormMemberValidation()
        {
            if (!Number.IsMatch(txtSSN.Text) || txtSSN.Text.Count() != 10)
            {
                MessageBox.Show("لطفا کدملی را به درستی وارد کنید", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }
    }
}
