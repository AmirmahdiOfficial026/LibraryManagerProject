namespace AllameDehkhoda.Presentation
{
    partial class frmReport
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabReport = new TabControl();
            trustReportTab = new TabPage();
            dgvBorrowsReport = new DataGridView();
            btnSaveToExcel = new Button();
            btnBorrowReport = new Button();
            cmbStatus = new ComboBox();
            dtpFromDate = new DateTimePicker();
            dtpToDate = new DateTimePicker();
            txtSSN = new TextBox();
            txtTitleBook = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            memberReportTab = new TabPage();
            dgvMemberReport = new DataGridView();
            btnSearchMember = new Button();
            cmbStatusMemberReport = new ComboBox();
            txtLastname = new TextBox();
            txtFirstname = new TextBox();
            txtSSNMemberRepoort = new TextBox();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            bookReportTab = new TabPage();
            dgvBookReport = new DataGridView();
            btnSearchBook = new Button();
            txtTitleBookReport = new TextBox();
            txtISBNBookReport = new TextBox();
            label11 = new Label();
            label10 = new Label();
            tabReport.SuspendLayout();
            trustReportTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrowsReport).BeginInit();
            memberReportTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMemberReport).BeginInit();
            bookReportTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBookReport).BeginInit();
            SuspendLayout();
            // 
            // tabReport
            // 
            tabReport.Controls.Add(trustReportTab);
            tabReport.Controls.Add(memberReportTab);
            tabReport.Controls.Add(bookReportTab);
            tabReport.Location = new Point(0, 0);
            tabReport.Name = "tabReport";
            tabReport.RightToLeftLayout = true;
            tabReport.SelectedIndex = 0;
            tabReport.Size = new Size(906, 499);
            tabReport.TabIndex = 0;
            // 
            // trustReportTab
            // 
            trustReportTab.Controls.Add(dgvBorrowsReport);
            trustReportTab.Controls.Add(btnSaveToExcel);
            trustReportTab.Controls.Add(btnBorrowReport);
            trustReportTab.Controls.Add(cmbStatus);
            trustReportTab.Controls.Add(dtpFromDate);
            trustReportTab.Controls.Add(dtpToDate);
            trustReportTab.Controls.Add(txtSSN);
            trustReportTab.Controls.Add(txtTitleBook);
            trustReportTab.Controls.Add(label5);
            trustReportTab.Controls.Add(label4);
            trustReportTab.Controls.Add(label3);
            trustReportTab.Controls.Add(label2);
            trustReportTab.Controls.Add(label1);
            trustReportTab.Location = new Point(4, 24);
            trustReportTab.Name = "trustReportTab";
            trustReportTab.Padding = new Padding(3);
            trustReportTab.Size = new Size(898, 471);
            trustReportTab.TabIndex = 0;
            trustReportTab.Text = "گزارش امانات";
            trustReportTab.UseVisualStyleBackColor = true;
            trustReportTab.Click += trustReportTab_Click;
            // 
            // dgvBorrowsReport
            // 
            dgvBorrowsReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBorrowsReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBorrowsReport.Location = new Point(235, 246);
            dgvBorrowsReport.Name = "dgvBorrowsReport";
            dgvBorrowsReport.ReadOnly = true;
            dgvBorrowsReport.Size = new Size(656, 213);
            dgvBorrowsReport.TabIndex = 12;
            // 
            // btnSaveToExcel
            // 
            btnSaveToExcel.Location = new Point(772, 194);
            btnSaveToExcel.Name = "btnSaveToExcel";
            btnSaveToExcel.Size = new Size(93, 29);
            btnSaveToExcel.TabIndex = 5;
            btnSaveToExcel.Text = "ذخیره در اکسل";
            btnSaveToExcel.UseVisualStyleBackColor = true;
            btnSaveToExcel.Click += btnSaveToExcel_Click;
            // 
            // btnBorrowReport
            // 
            btnBorrowReport.Location = new Point(593, 194);
            btnBorrowReport.Name = "btnBorrowReport";
            btnBorrowReport.Size = new Size(91, 29);
            btnBorrowReport.TabIndex = 6;
            btnBorrowReport.Text = "جستجو";
            btnBorrowReport.UseVisualStyleBackColor = true;
            btnBorrowReport.Click += btnBorrowReport_Click;
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(295, 172);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(140, 23);
            cmbStatus.TabIndex = 4;
            // 
            // dtpFromDate
            // 
            dtpFromDate.Location = new Point(235, 24);
            dtpFromDate.Name = "dtpFromDate";
            dtpFromDate.Size = new Size(200, 23);
            dtpFromDate.TabIndex = 2;
            // 
            // dtpToDate
            // 
            dtpToDate.Location = new Point(235, 114);
            dtpToDate.Name = "dtpToDate";
            dtpToDate.Size = new Size(200, 23);
            dtpToDate.TabIndex = 3;
            // 
            // txtSSN
            // 
            txtSSN.Location = new Point(612, 24);
            txtSSN.Name = "txtSSN";
            txtSSN.Size = new Size(174, 23);
            txtSSN.TabIndex = 0;
            // 
            // txtTitleBook
            // 
            txtTitleBook.Location = new Point(612, 106);
            txtTitleBook.Name = "txtTitleBook";
            txtTitleBook.Size = new Size(174, 23);
            txtTitleBook.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(468, 175);
            label5.Name = "label5";
            label5.Size = new Size(50, 15);
            label5.TabIndex = 4;
            label5.Text = "وضعیت:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(474, 114);
            label4.Name = "label4";
            label4.Size = new Size(44, 15);
            label4.TabIndex = 3;
            label4.Text = "تا تاریخ:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(473, 30);
            label3.Name = "label3";
            label3.Size = new Size(45, 15);
            label3.TabIndex = 2;
            label3.Text = "از تاریخ:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(837, 114);
            label2.Name = "label2";
            label2.Size = new Size(51, 15);
            label2.TabIndex = 1;
            label2.Text = "نام کتاب:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(814, 32);
            label1.Name = "label1";
            label1.Size = new Size(74, 15);
            label1.TabIndex = 0;
            label1.Text = "کد ملی عضو:";
            // 
            // memberReportTab
            // 
            memberReportTab.Controls.Add(dgvMemberReport);
            memberReportTab.Controls.Add(btnSearchMember);
            memberReportTab.Controls.Add(cmbStatusMemberReport);
            memberReportTab.Controls.Add(txtLastname);
            memberReportTab.Controls.Add(txtFirstname);
            memberReportTab.Controls.Add(txtSSNMemberRepoort);
            memberReportTab.Controls.Add(label9);
            memberReportTab.Controls.Add(label8);
            memberReportTab.Controls.Add(label7);
            memberReportTab.Controls.Add(label6);
            memberReportTab.Location = new Point(4, 24);
            memberReportTab.Name = "memberReportTab";
            memberReportTab.Padding = new Padding(3);
            memberReportTab.Size = new Size(898, 471);
            memberReportTab.TabIndex = 1;
            memberReportTab.Text = "گزارش اعضا";
            memberReportTab.UseVisualStyleBackColor = true;
            // 
            // dgvMemberReport
            // 
            dgvMemberReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvMemberReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMemberReport.Location = new Point(238, 234);
            dgvMemberReport.Name = "dgvMemberReport";
            dgvMemberReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMemberReport.Size = new Size(652, 225);
            dgvMemberReport.TabIndex = 9;
            // 
            // btnSearchMember
            // 
            btnSearchMember.Location = new Point(408, 148);
            btnSearchMember.Name = "btnSearchMember";
            btnSearchMember.Size = new Size(79, 28);
            btnSearchMember.TabIndex = 8;
            btnSearchMember.Text = "جستجو";
            btnSearchMember.UseVisualStyleBackColor = true;
            btnSearchMember.Click += btnSearchMember_Click;
            // 
            // cmbStatusMemberReport
            // 
            cmbStatusMemberReport.FormattingEnabled = true;
            cmbStatusMemberReport.Location = new Point(296, 35);
            cmbStatusMemberReport.Name = "cmbStatusMemberReport";
            cmbStatusMemberReport.Size = new Size(154, 23);
            cmbStatusMemberReport.TabIndex = 7;
            // 
            // txtLastname
            // 
            txtLastname.Location = new Point(607, 163);
            txtLastname.Name = "txtLastname";
            txtLastname.Size = new Size(150, 23);
            txtLastname.TabIndex = 6;
            // 
            // txtFirstname
            // 
            txtFirstname.Location = new Point(607, 98);
            txtFirstname.Name = "txtFirstname";
            txtFirstname.Size = new Size(150, 23);
            txtFirstname.TabIndex = 5;
            // 
            // txtSSNMemberRepoort
            // 
            txtSSNMemberRepoort.Location = new Point(607, 35);
            txtSSNMemberRepoort.Name = "txtSSNMemberRepoort";
            txtSSNMemberRepoort.Size = new Size(150, 23);
            txtSSNMemberRepoort.TabIndex = 4;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(467, 43);
            label9.Name = "label9";
            label9.Size = new Size(50, 15);
            label9.TabIndex = 3;
            label9.Text = "وضعیت:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(782, 171);
            label8.Name = "label8";
            label8.Size = new Size(72, 15);
            label8.TabIndex = 2;
            label8.Text = "نام خانوادگی:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(833, 106);
            label7.Name = "label7";
            label7.Size = new Size(24, 15);
            label7.TabIndex = 1;
            label7.Text = "نام:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(809, 43);
            label6.Name = "label6";
            label6.Size = new Size(46, 15);
            label6.TabIndex = 0;
            label6.Text = "کد ملی:";
            // 
            // bookReportTab
            // 
            bookReportTab.Controls.Add(dgvBookReport);
            bookReportTab.Controls.Add(btnSearchBook);
            bookReportTab.Controls.Add(txtTitleBookReport);
            bookReportTab.Controls.Add(txtISBNBookReport);
            bookReportTab.Controls.Add(label11);
            bookReportTab.Controls.Add(label10);
            bookReportTab.Location = new Point(4, 24);
            bookReportTab.Name = "bookReportTab";
            bookReportTab.Padding = new Padding(3);
            bookReportTab.Size = new Size(898, 471);
            bookReportTab.TabIndex = 2;
            bookReportTab.Text = "گزارش کتاب";
            bookReportTab.UseVisualStyleBackColor = true;
            // 
            // dgvBookReport
            // 
            dgvBookReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvBookReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBookReport.Location = new Point(238, 209);
            dgvBookReport.Name = "dgvBookReport";
            dgvBookReport.ReadOnly = true;
            dgvBookReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBookReport.Size = new Size(652, 250);
            dgvBookReport.TabIndex = 5;
            // 
            // btnSearchBook
            // 
            btnSearchBook.Location = new Point(708, 117);
            btnSearchBook.Name = "btnSearchBook";
            btnSearchBook.Size = new Size(93, 34);
            btnSearchBook.TabIndex = 2;
            btnSearchBook.Text = "جستجو";
            btnSearchBook.UseVisualStyleBackColor = true;
            btnSearchBook.Click += btnSearchBook_Click;
            // 
            // txtTitleBookReport
            // 
            txtTitleBookReport.Location = new Point(360, 38);
            txtTitleBookReport.Name = "txtTitleBookReport";
            txtTitleBookReport.Size = new Size(142, 23);
            txtTitleBookReport.TabIndex = 1;
            // 
            // txtISBNBookReport
            // 
            txtISBNBookReport.Location = new Point(658, 38);
            txtISBNBookReport.Name = "txtISBNBookReport";
            txtISBNBookReport.Size = new Size(143, 23);
            txtISBNBookReport.TabIndex = 0;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(521, 41);
            label11.Name = "label11";
            label11.Size = new Size(51, 15);
            label11.TabIndex = 1;
            label11.Text = "نام کتاب:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(816, 41);
            label10.Name = "label10";
            label10.Size = new Size(53, 15);
            label10.TabIndex = 0;
            label10.Text = "کد شابک:";
            // 
            // frmReport
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(676, 495);
            Controls.Add(tabReport);
            Name = "frmReport";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "گزارشات";
            Load += frmReport_Load;
            tabReport.ResumeLayout(false);
            trustReportTab.ResumeLayout(false);
            trustReportTab.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrowsReport).EndInit();
            memberReportTab.ResumeLayout(false);
            memberReportTab.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMemberReport).EndInit();
            bookReportTab.ResumeLayout(false);
            bookReportTab.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBookReport).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabReport;
        private TabPage trustReportTab;
        private TabPage memberReportTab;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TabPage bookReportTab;
        private DataGridView dgvBorrowsReport;
        private Button btnSaveToExcel;
        private Button btnBorrowReport;
        private ComboBox cmbStatus;
        private DateTimePicker dtpFromDate;
        private DateTimePicker dtpToDate;
        private TextBox txtSSN;
        private TextBox txtTitleBook;
        private Button btnSearchMember;
        private ComboBox cmbStatusMemberReport;
        private TextBox txtLastname;
        private TextBox txtFirstname;
        private TextBox txtSSNMemberRepoort;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private DataGridView dgvMemberReport;
        private DataGridView dgvBookReport;
        private Button btnSearchBook;
        private TextBox txtTitleBookReport;
        private TextBox txtISBNBookReport;
        private Label label11;
        private Label label10;
    }
}