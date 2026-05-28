using AllameDehkhoda.Application.DTO;
using AllameDehkhoda.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AllameDehkhoda.Presentation
{
    public partial class frmBook : Form
    {
        private readonly IBookService _bookService;
        private readonly ICategoryService _categoryService;
        private readonly IServiceProvider _serviceProvider;
        public frmBook(IBookService bookService, ICategoryService categoryService, IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _bookService = bookService;
            _categoryService = categoryService;
            _serviceProvider = serviceProvider;
        }
        private async Task LoadBookAsync()
        {
            var books = await _bookService.GetAllBookAsync(chkIsDeleted.Checked);
            dgvBooks.DataSource = null;
            dgvBooks.AutoGenerateColumns = true;
            dgvBooks.DataSource = books.Select(b => new
            {
                شناسه = b.Id,
                کدشابک_کتاب = b.ISBN,
                عنوان_کتاب = b.Title,
                نام_نویسنده = b.AutherName,
                سال_انتشار = b.PublishYear,
                تعداد_نسخه = b.TotalCount,
            }).ToList();
            btnRestoreBook.Enabled = chkIsDeleted.Checked;
            btnRemoveBook.Enabled = !chkIsDeleted.Checked;
            btnAddBook.Enabled = !chkIsDeleted.Checked;
            btnUpdateBook.Enabled = !chkIsDeleted.Checked;
            dgvBooks.ClearSelection();
            await ClearForm();
        }
        private async Task ClearForm()
        {
            txtTitle.Text = string.Empty;
            txtISBN.Text = string.Empty;
            txtAutherName.Text = string.Empty;
            numPublishYear.Value = 2000;
            numTotalCount.Value = 1;
            txtTitle.Focus();
            //cmbCategory.SelectedIndex = 0;
            dgvBooks.ClearSelection();
        }
        private async Task LoadCategory()
        {
            var categories = await _categoryService.GetAllCategoryAsync();
            cmbCategory.DisplayMember = "Name";
            cmbCategory.ValueMember = "Id";
            cmbCategory.DataSource = categories;
            dgvBooks.ClearSelection();
        }
        private async void frmBook_Load_1(object sender, EventArgs e)
        {
            numPublishYear.Maximum = DateTime.Now.Year;
            await LoadBookAsync();
            await LoadCategory();
            await ClearForm();
        }

        private void chkIsDeleted_CheckedChanged(object sender, EventArgs e)
        {
            LoadBookAsync();
        }

        private async void btnAddBook_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) || string.IsNullOrWhiteSpace(txtISBN.Text) || string.IsNullOrWhiteSpace(txtAutherName.Text)
                || cmbCategory.SelectedIndex == -1)
            {
                MessageBox.Show("لطفا تمامی فیلدهای الزامی را پر کنید", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (!FormValidation())
            {
                return;
            }
            else
            {
                BookDTO book = new BookDTO()
                {
                    Title = txtTitle.Text.Trim(),
                    AutherName = txtAutherName.Text.Trim(),
                    ISBN = txtISBN.Text.Trim(),
                    PublishYear = (int)numPublishYear.Value,
                    TotalCount = (int)numTotalCount.Value,
                    CategoryId = (int)cmbCategory.SelectedValue,
                    IsDeleted = false,

                };
                var result = await _bookService.AddBookAsync(book);
                MessageBox.Show(result.Message, result.IsSuccess ? "ثبت موفق" : "خطا", MessageBoxButtons.OK
                    , result.IsSuccess ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                if (result.IsSuccess)
                {
                    ClearForm();
                    await LoadBookAsync();
                }
            }

        }

        private async void dgvBooks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvBooks.SelectedRows.Count == 0)
                MessageBox.Show("لطفا یک ردیف را انتخاب کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                var selectedRows = dgvBooks.SelectedRows[0];
                int bookId = Convert.ToInt32(selectedRows.Cells["شناسه"].Value);
                BookDTO book = await _bookService.GetBookByIdAsync(bookId);
                if (book == null)
                {
                    return;
                }
                else
                {
                    txtTitle.Text = book.Title;
                    txtISBN.Text = book.ISBN;
                    txtAutherName.Text = book.AutherName;
                    numPublishYear.Value = book.PublishYear;
                    numTotalCount.Value = book.TotalCount;
                    cmbCategory.SelectedValue = book.CategoryId;
                    btnAddBook.Enabled = false;
                }
            }
        }

        private async void btnRemoveBook_Click(object sender, EventArgs e)
        {
            if (dgvBooks.SelectedRows.Count == 0)
            {
                MessageBox.Show("لطفا یک کتاب برای حذف انتخاب کنید", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int bookId = Convert.ToInt32(dgvBooks.SelectedRows[0].Cells["شناسه"].Value);
            var dialogResult = MessageBox.Show("آیا از حذف این کتاب مطمعین هستید؟", "توجه", MessageBoxButtons.YesNo
                , MessageBoxIcon.Question);
            if (DialogResult.Yes != dialogResult)
            {
                MessageBox.Show("عملیات حذف انجام نشد", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var result = await _bookService.DeleteBookAsync(bookId);
            MessageBox.Show(result.Message, result.IsSuccess ? "عملیات موفق" : "خطا", MessageBoxButtons.OK,
                result.IsSuccess ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            if (result.IsSuccess)
                await LoadBookAsync();
        }
        private async void btnRestoreBook_Click(object sender, EventArgs e)
        {
            if (dgvBooks.SelectedRows.Count == 0)
                MessageBox.Show("لطفا یک کتاب برای بازگردانی انتخاب کنید", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            int bookid = Convert.ToInt32(dgvBooks.SelectedRows[0].Cells["شناسه"].Value);
            var result = await _bookService.RestoreBookAsync(bookid);
            MessageBox.Show(result.Message, result.IsSuccess ? "عملیات موفق" : "خطا", MessageBoxButtons.OK,
                    result.IsSuccess ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            if (result.IsSuccess)
                await LoadBookAsync();

        }

        private async void btnClearForm_Click(object sender, EventArgs e)
        {
            await ClearForm();
        }

        private async void btnUpdateBook_Click(object sender, EventArgs e)
        {
            if (dgvBooks.SelectedRows.Count == 0)
            {
                MessageBox.Show("لطفا یک ردیف را برای ویرایش انتخاب کنید", "توجه", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            int bookid = Convert.ToInt32(dgvBooks.SelectedRows[0].Cells["شناسه"].Value);
            BookDTO book = await _bookService.GetBookByIdAsync(bookid);
            bool IsChange = txtTitle.Text != book.Title || txtISBN.Text != book.ISBN || txtAutherName.Text != book.AutherName
                || (int)numPublishYear.Value != book.PublishYear || (int)numTotalCount.Value != book.TotalCount ||
                (int)cmbCategory.SelectedValue != book.CategoryId;
            if (!IsChange)
            {
                MessageBox.Show("لطفا یک فیلد را تغییر دهید", "توجه", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            else if (!FormValidation())
            {
                return;
            }
            else
            {
                book.Id = bookid;
                book.Title = txtTitle.Text;
                book.ISBN = txtISBN.Text;
                book.AutherName = txtAutherName.Text;
                book.PublishYear = (int)numPublishYear.Value;
                book.TotalCount = (int)numTotalCount.Value;
                book.CategoryId = (int)cmbCategory.SelectedValue;
                var result = await _bookService.UpdateBookAsync(book);
                MessageBox.Show(result.Message, result.IsSuccess ? "عملیات موفق" : "خطا", MessageBoxButtons.OK,
                result.IsSuccess ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                if (result.IsSuccess)
                    await LoadBookAsync();
            }
        }

        private void menuExit_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void frmMember_Click(object sender, EventArgs e)
        {
            using var scope = _serviceProvider.CreateAsyncScope();
            var form = scope.ServiceProvider.GetRequiredService<frmMember>();
            form.ShowDialog();
        }

        private void frmBorrow_Click(object sender, EventArgs e)
        {
            using var scope = _serviceProvider.CreateAsyncScope();
            var form = scope.ServiceProvider.GetRequiredService<frmBorrow>();
            form.ShowDialog();
        }

        private void frmReportBorrow_Click(object sender, EventArgs e)
        {
            using var scope = _serviceProvider.CreateAsyncScope();
            var form = scope.ServiceProvider.GetRequiredService<frmReport>();
            form.ShowDialog();
        }
        private bool FormValidation()
        {
            Regex PersionSymbol = new Regex("^[\\u0600-\\u06FF\\s]+$");
            Regex Number = new Regex("^\\d+$");
            if (!PersionSymbol.IsMatch(txtAutherName.Text) || !PersionSymbol.IsMatch(txtTitle.Text))
            {
                MessageBox.Show("لطفا فیلد های نام نویسنده و نام کتاب را به فارسی وارد کنید", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!Number.IsMatch(txtISBN.Text) || txtISBN.Text.Length != 5)
            {
                MessageBox.Show("لطفا فیلد کد شابک را به عدد و به طول پنچ کاراکتر وارد کنید", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
    }
}
