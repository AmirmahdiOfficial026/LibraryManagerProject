
using AllameDehkhoda.Application.Interfaces;
using AllameDehkhoda.Domain.Interfacies;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AllameDehkhoda.Presentation
{
    public partial class frmReport : Form
    {
        private readonly IBorrowService _borrowService;
        private readonly IMemberService _memberService;
        private readonly IBookService _bookService;
        private Regex PersianSymbol = new Regex("^[\\u0600-\\u06FF\\s]+$");
        private Regex Number = new Regex("^\\d+$");
        public frmReport(IBorrowService borrwService, IMemberService memberService, IBookService bookService)
        {
            InitializeComponent();
            _borrowService = borrwService;
            _memberService = memberService;
            _bookService = bookService;
        }
        private string ToShamsi(DateTime date)
        {
            PersianCalendar pc = new PersianCalendar();
            return $"{pc.GetYear(date)}\\{pc.GetMonth(date)}\\{pc.GetDayOfMonth(date)}";
        }
        private void frmReport_Load(object sender, EventArgs e)
        {
            dtpFromDate.Value = DateTime.Now.AddMonths(-1);
            dtpToDate.Value = DateTime.Now;
            cmbStatus.Items.AddRange(new string[] { "بازگشت داده شده", "در امانت", "موعد گذشته", "همه" });
            cmbStatus.SelectedIndex = 0;
            cmbStatusMemberReport.Items.AddRange(new string[] { "فعال", "غیر فعال", "همه" });
            cmbStatusMemberReport.SelectedIndex = 0;
        }
        public void SelectTabByName(string tabname)
        {
            foreach (TabPage tab in tabReport.TabPages)
            {
                if (tabname == tab.Name)
                {
                    tabReport.SelectedTab = tab;
                    return;
                }
            }
        }

        private async void btnBorrowReport_Click(object sender, EventArgs e)
        {
            var fromdate = dtpFromDate.Value;
            var todate = dtpToDate.Value;
            string ssn = txtSSN.Text.Trim();
            string booktitle = txtTitleBook.Text.Trim();
            string status = cmbStatus.SelectedItem.ToString();
            if (!FormReportSSNValidation())
                return;
            if (!FormReportTitleValidation())
                return;
            var borrows = await _borrowService.GetAllBorrowReportAsync(fromdate, todate, ssn, booktitle, status);
            dgvBorrowsReport.DataSource = null;
            dgvBorrowsReport.AutoGenerateColumns = true;
            dgvBorrowsReport.DataSource = borrows.Select(br => new
            {
                شناسه = br.Id,
                نام_عضو = br.MemberName,
                کد_ملی = br.SSN,
                نام_کتاب = br.BookTitle,
                کد_شابک = br.ISBN,
                تاریخ_امانت = ToShamsi(br.BorrowDate),
                وضعیت = br.status,
            }).ToList();
        }

        private void btnSaveToExcel_Click(object sender, EventArgs e)
        {
            if (dgvBorrowsReport.Rows.Count == 0)
            {
                MessageBox.Show("رکوردی برای ذخیره در اکسل یافت نشد", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Workbook|*.xlsx" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (var workbook = new ClosedXML.Excel.XLWorkbook())
                    {
                        var worksheet = workbook.Worksheets.Add("گزارش");
                        for (int i = 0; i < dgvBorrowsReport.Columns.Count; i++)
                        {
                            worksheet.Cell(1, i + 1).Value = dgvBorrowsReport.Columns[i].HeaderText;
                        }
                        for (int i = 0; i < dgvBorrowsReport.Rows.Count; i++)
                        {
                            for (int j = 0; j < dgvBorrowsReport.Columns.Count; j++)
                            {
                                worksheet.Cell(i + 2, j + 1).Value = dgvBorrowsReport.Rows[i].Cells[j].Value?.ToString();
                            }
                        }
                        workbook.SaveAs(sfd.FileName);
                        MessageBox.Show("ذخیره در اکسل موفقیت آمیز بود", "عملیات موفق", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private async void btnSearchMember_Click(object sender, EventArgs e)
        {
            string ssn = txtSSNMemberRepoort.Text.Trim();
            string firstname = txtFirstname.Text.Trim();
            string lastname = txtLastname.Text.Trim();
            string status = cmbStatus.SelectedItem.ToString();
            if (!FormReportMemebrSSNValidation())
                return;
            if (!FormReportFirstnameValidation())
                return;
            if (!FormReportlastnameValidation())
                return;
            var members = await _memberService.GetAllMemberReportAsync(ssn, firstname, lastname, status);
            dgvMemberReport.DataSource = null;
            dgvMemberReport.AutoGenerateColumns = true;
            dgvMemberReport.DataSource = members.Select(m => new
            {
                شناسه = m.Id,
                کد_ملی = m.SSN,
                نام = m.Fullname,
                شماره_تماس = m.PhoneNumber,
                آدرس = m.Address,
                تاریخ_عضویت = ToShamsi(m.RegisterDate),
                تعداد_سفارش = m.TotalBorrowCount,
                تعداد_سفارشات_فعال = m.ActiveBorrowCount,
                وضعیت = m.Status,
            }).ToList();
        }

        private async void btnSearchBook_Click(object sender, EventArgs e)
        {
            string isbn = txtISBNBookReport.Text.Trim();
            string title = txtTitleBookReport.Text.Trim();
            if (!FormReportISBNValidation())
                return;
            if (!FormReportBookTitleValidation())
                return;
            var books = await _bookService.GetReportBookDTO(isbn, title);
            dgvBookReport.DataSource = null;
            dgvBookReport.AutoGenerateColumns = true;
            dgvBookReport.DataSource = books.Select(b => new
            {
                شناسه = b.Id,
                کدشابک = b.ISBN,
                نام_کتاب = b.Title,
                نام_نویسنده = b.AutherName,
                سال_انتشار = b.PublishYear,
                مجموع_امانت = b.TotalBorrow,
                تعداد_بازگشت = b.ReturnCount,
                امانات_فعال = b.ActiveCount,
                موعد_گذشته = b.OverDouCount,
            }).ToList();
        }

        private void trustReportTab_Click(object sender, EventArgs e)
        {

        }
        #region Validation's
        private bool FormReportTitleValidation()
        {
            if (string.IsNullOrWhiteSpace(txtTitleBook.Text))
                return true;
            else if (!PersianSymbol.IsMatch(txtTitleBook.Text))
            {
                MessageBox.Show("لطفا نام کتاب را به فارسی وارد کنید", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }
        private bool FormReportSSNValidation()
        {
            if (string.IsNullOrWhiteSpace(txtSSN.Text))
                return true;
            else if (!Number.IsMatch(txtSSN.Text) || txtSSN.Text.Count() != 10)
            {
                MessageBox.Show("لطفا کد ملی را به درستی وارد کنید", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }
        private bool FormReportMemebrSSNValidation()
        {
            if (string.IsNullOrWhiteSpace(txtSSNMemberRepoort.Text))
                return true;
            else if (!Number.IsMatch(txtSSNMemberRepoort.Text) || txtSSNMemberRepoort.Text.Count() != 10)
            {
                MessageBox.Show("لطفا کد ملی را به درستی وارد کنید", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }
        private bool FormReportFirstnameValidation()
        {
            if (string.IsNullOrWhiteSpace(txtFirstname.Text))
                return true;
            else if (!PersianSymbol.IsMatch(txtFirstname.Text))
            {
                MessageBox.Show("لطفا نام را به فارسی وارد کنید", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }
        private bool FormReportlastnameValidation()
        {
            if (string.IsNullOrWhiteSpace(txtLastname.Text))
                return true;
            else if (!PersianSymbol.IsMatch(txtLastname.Text))
            {
                MessageBox.Show("لطفا نام خانوادگی را به فارسی وارد کنید", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }
        private bool FormReportISBNValidation()
        {
            if (string.IsNullOrWhiteSpace(txtISBNBookReport.Text))
                return true;
            else if (!Number.IsMatch(txtISBNBookReport.Text) || txtISBNBookReport.Text.Count() != 5)
            {
                MessageBox.Show("لطفا کد شابک را به درستی وارد کنید", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }
        private bool FormReportBookTitleValidation()
        {
            if (string.IsNullOrWhiteSpace(txtTitleBookReport.Text))
                return true;
            else if (!PersianSymbol.IsMatch(txtTitleBookReport.Text))
            {
                MessageBox.Show("لطفا نام کتاب را به فارسی وارد کنید", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }
        #endregion
    }
}
