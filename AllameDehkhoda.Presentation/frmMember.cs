using AllameDehkhoda.Application.DTO;
using AllameDehkhoda.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AllameDehkhoda.Presentation
{
    public partial class frmMember : Form
    {
        private readonly IMemberService _memberService;
        private readonly IServiceProvider _serviceProvider;
        public frmMember(IMemberService memberService, IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _memberService = memberService;
            _serviceProvider = serviceProvider;
        }
        private object ToShamsi(DateTime Date)
        {
            PersianCalendar pc = new PersianCalendar();
            return $"{pc.GetYear(Date)}\\{pc.GetMonth(Date):00}\\{pc.GetDayOfMonth(Date)} {pc.GetHour(Date):00}:{pc.GetMinute(Date):00}:{pc.GetSecond(Date):00}";
        }
        private async Task LoadFormAsync()
        {
            var members = await _memberService.GetAllMemberAsync(chkIsDeleted.Checked);
            dgvMembers.DataSource = null;
            dgvMembers.AutoGenerateColumns = true;
            dgvMembers.DataSource = members.Select(m => new
            {
                شناسه = m.Id,
                کد_ملی = m.SSN,
                نام = m.Firstname,
                نام_خانوادگی = m.Lastname,
                شماره_تماس = m.PhoneNumber,
                آدرس = m.Address,
                تاریخ_عضویت = ToShamsi(m.RegisterDate),
            }).ToList();
            btnRestoreMember.Enabled = chkIsDeleted.Checked;
            btnAddMember.Enabled = !chkIsDeleted.Checked;
            btnUpdateMember.Enabled = !chkIsDeleted.Checked;
            btnDeleteMember.Enabled = !chkIsDeleted.Checked;
        }
        private void ClearForm()
        {
            txtSSN.Text = string.Empty;
            txtFirstname.Text = string.Empty;
            txtLastname.Text = string.Empty;
            txtPhoneNumber.Text = string.Empty;
            txtAddress.Text = string.Empty;
            dtpRegisterDate.Value = DateTime.Now;
            txtSSN.Focus();
            chkIsDeleted.Checked = false;
            dgvMembers.ClearSelection();
            btnAddMember.Enabled = true;
        }
        private async void frmMember_Load(object sender, EventArgs e)
        {
            await LoadFormAsync();
            ClearForm();
        }

        private void frmBook_Click(object sender, EventArgs e)
        {
            using var scope = _serviceProvider.CreateAsyncScope();
            var form = scope.ServiceProvider.GetRequiredService<frmBook>();
            form.ShowDialog();
        }

        private void menuExit_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private async void btnAddMember_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSSN.Text) || string.IsNullOrWhiteSpace(txtFirstname.Text) || string.IsNullOrWhiteSpace(txtLastname.Text)
                || string.IsNullOrWhiteSpace(txtPhoneNumber.Text) || string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("لطفا تمامی فیلد های الزامی را پر کنید", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (!FormValidation())
            {
                return;
            }
            else
            {
                MemberDTO member = new MemberDTO
                {
                    SSN = txtSSN.Text,
                    Firstname = txtFirstname.Text,
                    Lastname = txtLastname.Text,
                    PhoneNumber = txtPhoneNumber.Text,
                    Address = txtAddress.Text,
                    RegisterDate = dtpRegisterDate.Value,
                    IsDeleted = false,
                };
                var result = await _memberService.AddMemberAsync(member);
                MessageBox.Show(result.Message, result.IsSuccess ? "عملیات موفق" : "خطا", MessageBoxButtons.OK,
                    result.IsSuccess ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                if (result.IsSuccess)
                {
                    await LoadFormAsync();
                    ClearForm();
                }
            }
        }

        private async void chkIsDeleted_CheckedChanged(object sender, EventArgs e)
        {
            await LoadFormAsync();
            dgvMembers.ClearSelection();
        }

        private async void dgvMembers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvMembers.SelectedRows.Count == 0)
            {
                MessageBox.Show("لطفا یک ردیف را انتخاب کنید", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int memberId = Convert.ToInt32(dgvMembers.SelectedRows[0].Cells["شناسه"].Value);
            MemberDTO member = await _memberService.GetMemberByIdAsync(memberId);
            if (member == null)
                return;
            txtSSN.Text = member.SSN;
            txtFirstname.Text = member.Firstname;
            txtLastname.Text = member.Lastname;
            txtPhoneNumber.Text = member.PhoneNumber;
            txtAddress.Text = member.Address;
            dtpRegisterDate.Value = member.RegisterDate;
            btnAddMember.Enabled = false;
        }

        private async void btnDeleteMember_Click(object sender, EventArgs e)
        {
            if (dgvMembers.SelectedRows.Count == 0)
            {
                MessageBox.Show("لطفا یک ردیف را برای حذف انتخاب کنید", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var dialogResult = MessageBox.Show("آیا از حذف این عضو اطمینان دارید", "توجه", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (DialogResult.No == dialogResult)
            {
                MessageBox.Show("حذف عضو انجام نشد", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int memberId = Convert.ToInt32(dgvMembers.SelectedRows[0].Cells["شناسه"].Value);
            MemberDTO member = await _memberService.GetMemberByIdAsync(memberId);
            if (member == null) return;
            var result = await _memberService.DeleteMemberAsync(member.Id);
            MessageBox.Show(result.Message, result.IsSuccess ? "عملیات موفق" : "خطا", MessageBoxButtons.OK,
                            result.IsSuccess ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            if (result.IsSuccess)
            {
                await LoadFormAsync();
                ClearForm();
            }

        }

        private async void btnRestoreMember_Click(object sender, EventArgs e)
        {
            if (dgvMembers.SelectedRows.Count == 0)
            {
                MessageBox.Show("لطفا یک ردیف را برای بازیابی انتخاب کنید", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int memberId = Convert.ToInt32(dgvMembers.SelectedRows[0].Cells["شناسه"].Value);
            MemberDTO member = await _memberService.GetMemberByIdAsync(memberId);
            if (member == null) return;
            var result = await _memberService.RestoreMemberAsync(member.Id);
            MessageBox.Show(result.Message, result.IsSuccess ? "عملیات موفق" : "خطا", MessageBoxButtons.OK,
                            result.IsSuccess ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            if (result.IsSuccess)
            {
                await LoadFormAsync();
                ClearForm();
            }
        }

        private async void btnUpdateMember_Click(object sender, EventArgs e)
        {
            if (dgvMembers.SelectedRows.Count == 0)
            {
                MessageBox.Show("لطفا یک ردیف را برای ویرایش انتخاب کنید", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int memberId = Convert.ToInt32(dgvMembers.SelectedRows[0].Cells["شناسه"].Value);
            MemberDTO member = await _memberService.GetMemberByIdAsync(memberId);
            bool IsChange = member.SSN != txtSSN.Text || member.Firstname != txtFirstname.Text || member.Lastname != txtLastname.Text
                || member.PhoneNumber != txtPhoneNumber.Text || member.Address != txtAddress.Text || member.RegisterDate != dtpRegisterDate.Value;
            if (!IsChange)
            {
                MessageBox.Show("لطفا یک فیلد را تغییر دهید", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (!FormValidation())
            {
                return;
            }
            member.Id = memberId;
            member.SSN = txtSSN.Text;
            member.Firstname = txtFirstname.Text;
            member.Lastname = txtLastname.Text;
            member.PhoneNumber = txtPhoneNumber.Text;
            member.Address = txtAddress.Text;
            member.RegisterDate = dtpRegisterDate.Value;
            var result = await _memberService.UpdateMemberAsync(member);
            MessageBox.Show(result.Message, result.IsSuccess ? "عملیات موفق" : "خطا", MessageBoxButtons.OK,
                             result.IsSuccess ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            if (result.IsSuccess)
            {
                await LoadFormAsync();
                ClearForm();
            }

        }

        private void btnClearForm_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void frmBorrow_Click(object sender, EventArgs e)
        {
            using var scope = _serviceProvider.CreateAsyncScope();
            var form = scope.ServiceProvider.GetRequiredService<frmBorrow>();
            form.ShowDialog();
        }

        private void frmReposrtBorrow_Click(object sender, EventArgs e)
        {
            using var scope = _serviceProvider.CreateAsyncScope();
            var form = scope.ServiceProvider.GetRequiredService<frmReport>();
            form.ShowDialog();
        }
        private bool FormValidation()
        {
            Regex PersianSymbol = new Regex("^[\\u0600-\\u06FF\\s]+$");
            Regex Number = new Regex("^\\d+$");
            if (!Number.IsMatch(txtSSN.Text) || txtSSN.Text.Count() != 10)
            {
                MessageBox.Show("لطفا کد ملی را به درستی وارد کنید", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            else if (!PersianSymbol.IsMatch(txtFirstname.Text) || !PersianSymbol.IsMatch(txtLastname.Text))
            {
                MessageBox.Show("لطفا نام و نام خانوادگی را به فارسی وارد کنید", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            else if (!Number.IsMatch(txtPhoneNumber.Text) || txtPhoneNumber.Text.Count() != 11)
            {
                MessageBox.Show("لطفا شماره تماس را به درستی وارد کنید", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            else if (!PersianSymbol.IsMatch(txtAddress.Text))
            {
                MessageBox.Show("لطفا آدرس را به فارسی وارد کنید", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }
    }
}
