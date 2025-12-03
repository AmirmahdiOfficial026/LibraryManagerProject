namespace AllameDehkhoda.Presentation
{
    partial class frmBorrow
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
            menuStrip1 = new MenuStrip();
            مدیریتToolStripMenuItem = new ToolStripMenuItem();
            ftmBook = new ToolStripMenuItem();
            frmMember = new ToolStripMenuItem();
            گزارشاتToolStripMenuItem = new ToolStripMenuItem();
            frmReposrtBorrow = new ToolStripMenuItem();
            menuExit = new ToolStripMenuItem();
            groupBox1 = new GroupBox();
            dtpBorrowDate = new DateTimePicker();
            dtpReturnDate = new DateTimePicker();
            btnSerachMember = new Button();
            btnSearchBook = new Button();
            txtSSN = new TextBox();
            txtISBN = new TextBox();
            lblShowInfoMember = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            lblShowInfoBook = new Label();
            label1 = new Label();
            btnClearForm = new Button();
            chkIsReturn = new CheckBox();
            btnAddBorrow = new Button();
            btnAddReturn = new Button();
            dgvBorrows = new DataGridView();
            menuStrip1.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrows).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { مدیریتToolStripMenuItem, گزارشاتToolStripMenuItem, menuExit });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // مدیریتToolStripMenuItem
            // 
            مدیریتToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { ftmBook, frmMember });
            مدیریتToolStripMenuItem.Name = "مدیریتToolStripMenuItem";
            مدیریتToolStripMenuItem.Size = new Size(57, 20);
            مدیریتToolStripMenuItem.Text = "مدیریت";
            // 
            // ftmBook
            // 
            ftmBook.Name = "ftmBook";
            ftmBook.Size = new Size(140, 22);
            ftmBook.Text = "مدیریت کتاب";
            ftmBook.Click += ftmBook_Click;
            // 
            // frmMember
            // 
            frmMember.Name = "frmMember";
            frmMember.Size = new Size(140, 22);
            frmMember.Text = "مدیریت اعضا";
            frmMember.Click += frmMember_Click;
            // 
            // گزارشاتToolStripMenuItem
            // 
            گزارشاتToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { frmReposrtBorrow });
            گزارشاتToolStripMenuItem.Name = "گزارشاتToolStripMenuItem";
            گزارشاتToolStripMenuItem.Size = new Size(60, 20);
            گزارشاتToolStripMenuItem.Text = "گزارشات";
            // 
            // frmReposrtBorrow
            // 
            frmReposrtBorrow.Name = "frmReposrtBorrow";
            frmReposrtBorrow.Size = new Size(136, 22);
            frmReposrtBorrow.Text = "گزارش امانت";
            frmReposrtBorrow.Click += frmReposrtBorrow_Click;
            // 
            // menuExit
            // 
            menuExit.Name = "menuExit";
            menuExit.Size = new Size(44, 20);
            menuExit.Text = "خروج";
            menuExit.Click += menuExit_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dtpBorrowDate);
            groupBox1.Controls.Add(dtpReturnDate);
            groupBox1.Controls.Add(btnSerachMember);
            groupBox1.Controls.Add(btnSearchBook);
            groupBox1.Controls.Add(txtSSN);
            groupBox1.Controls.Add(txtISBN);
            groupBox1.Controls.Add(lblShowInfoMember);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(lblShowInfoBook);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(0, 27);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(800, 293);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            // 
            // dtpBorrowDate
            // 
            dtpBorrowDate.CalendarFont = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
            dtpBorrowDate.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            dtpBorrowDate.Location = new Point(479, 221);
            dtpBorrowDate.Name = "dtpBorrowDate";
            dtpBorrowDate.Size = new Size(236, 23);
            dtpBorrowDate.TabIndex = 4;
            // 
            // dtpReturnDate
            // 
            dtpReturnDate.CalendarFont = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
            dtpReturnDate.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            dtpReturnDate.Location = new Point(53, 222);
            dtpReturnDate.Name = "dtpReturnDate";
            dtpReturnDate.Size = new Size(227, 23);
            dtpReturnDate.TabIndex = 5;
            // 
            // btnSerachMember
            // 
            btnSerachMember.Location = new Point(53, 25);
            btnSerachMember.Name = "btnSerachMember";
            btnSerachMember.Size = new Size(89, 28);
            btnSerachMember.TabIndex = 3;
            btnSerachMember.Text = "جستجو";
            btnSerachMember.UseVisualStyleBackColor = true;
            btnSerachMember.Click += btnSerachMember_Click;
            // 
            // btnSearchBook
            // 
            btnSearchBook.Location = new Point(461, 24);
            btnSearchBook.Name = "btnSearchBook";
            btnSearchBook.Size = new Size(89, 28);
            btnSearchBook.TabIndex = 1;
            btnSearchBook.Text = "جستجو";
            btnSearchBook.UseVisualStyleBackColor = true;
            btnSearchBook.Click += btnSearchBook_Click;
            // 
            // txtSSN
            // 
            txtSSN.Location = new Point(161, 27);
            txtSSN.Name = "txtSSN";
            txtSSN.Size = new Size(144, 23);
            txtSSN.TabIndex = 2;
            // 
            // txtISBN
            // 
            txtISBN.Location = new Point(571, 24);
            txtISBN.Name = "txtISBN";
            txtISBN.Size = new Size(144, 23);
            txtISBN.TabIndex = 0;
            // 
            // lblShowInfoMember
            // 
            lblShowInfoMember.AutoSize = true;
            lblShowInfoMember.Location = new Point(192, 104);
            lblShowInfoMember.Name = "lblShowInfoMember";
            lblShowInfoMember.Size = new Size(39, 15);
            lblShowInfoMember.TabIndex = 7;
            lblShowInfoMember.Text = "label6";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(294, 228);
            label5.Name = "label5";
            label5.Size = new Size(75, 15);
            label5.TabIndex = 6;
            label5.Text = "تاریخ بازگشت:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(311, 32);
            label4.Name = "label4";
            label4.Size = new Size(43, 15);
            label4.TabIndex = 5;
            label4.Text = "کدملی:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(721, 227);
            label3.Name = "label3";
            label3.Size = new Size(65, 15);
            label3.TabIndex = 4;
            label3.Text = "تاریخ امانت:";
            // 
            // lblShowInfoBook
            // 
            lblShowInfoBook.AutoSize = true;
            lblShowInfoBook.Location = new Point(543, 104);
            lblShowInfoBook.Name = "lblShowInfoBook";
            lblShowInfoBook.Size = new Size(39, 15);
            lblShowInfoBook.TabIndex = 3;
            lblShowInfoBook.Text = "label2";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(721, 29);
            label1.Name = "label1";
            label1.Size = new Size(65, 15);
            label1.TabIndex = 2;
            label1.Text = "شابک کتاب:";
            // 
            // btnClearForm
            // 
            btnClearForm.Location = new Point(672, 326);
            btnClearForm.Name = "btnClearForm";
            btnClearForm.Size = new Size(99, 31);
            btnClearForm.TabIndex = 8;
            btnClearForm.Text = "پاک کردن فرم";
            btnClearForm.UseVisualStyleBackColor = true;
            btnClearForm.Click += btnClearForm_Click;
            // 
            // chkIsReturn
            // 
            chkIsReturn.AutoSize = true;
            chkIsReturn.ForeColor = SystemColors.ActiveCaptionText;
            chkIsReturn.Location = new Point(12, 370);
            chkIsReturn.Name = "chkIsReturn";
            chkIsReturn.Size = new Size(179, 19);
            chkIsReturn.TabIndex = 9;
            chkIsReturn.Text = "نمایش امانت بازگشت داده شده";
            chkIsReturn.UseVisualStyleBackColor = true;
            chkIsReturn.CheckedChanged += chkIsReturn_CheckedChanged;
            // 
            // btnAddBorrow
            // 
            btnAddBorrow.Location = new Point(69, 326);
            btnAddBorrow.Name = "btnAddBorrow";
            btnAddBorrow.Size = new Size(99, 31);
            btnAddBorrow.TabIndex = 6;
            btnAddBorrow.Text = "ثبت امانت";
            btnAddBorrow.UseVisualStyleBackColor = true;
            btnAddBorrow.Click += btnAddBorrow_Click;
            // 
            // btnAddReturn
            // 
            btnAddReturn.Location = new Point(204, 326);
            btnAddReturn.Name = "btnAddReturn";
            btnAddReturn.Size = new Size(99, 31);
            btnAddReturn.TabIndex = 7;
            btnAddReturn.Text = "ثبت بازگشت";
            btnAddReturn.UseVisualStyleBackColor = true;
            btnAddReturn.Click += btnAddReturn_Click;
            // 
            // dgvBorrows
            // 
            dgvBorrows.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBorrows.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBorrows.Location = new Point(12, 395);
            dgvBorrows.Name = "dgvBorrows";
            dgvBorrows.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBorrows.Size = new Size(776, 194);
            dgvBorrows.TabIndex = 16;
            dgvBorrows.CellClick += dgvBorrows_CellClick;
            // 
            // frmBorrow
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 601);
            Controls.Add(dgvBorrows);
            Controls.Add(btnAddBorrow);
            Controls.Add(btnAddReturn);
            Controls.Add(btnClearForm);
            Controls.Add(chkIsReturn);
            Controls.Add(groupBox1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "frmBorrow";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "مدیریت امانت";
            Load += frmBorrow_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrows).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem مدیریتToolStripMenuItem;
        private ToolStripMenuItem ftmBook;
        private ToolStripMenuItem frmMember;
        private ToolStripMenuItem گزارشاتToolStripMenuItem;
        private ToolStripMenuItem frmReposrtBorrow;
        private ToolStripMenuItem menuExit;
        private GroupBox groupBox1;
        private Button btnClearForm;
        private DateTimePicker dtpBorrowDate;
        private DateTimePicker dtpReturnDate;
        private Button btnSerachMember;
        private Button btnSearchBook;
        private TextBox txtSSN;
        private TextBox txtISBN;
        private Label lblShowInfoMember;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label lblShowInfoBook;
        private Label label1;
        private CheckBox chkIsReturn;
        private Button btnAddBorrow;
        private Button btnAddReturn;
        private DataGridView dgvBorrows;
    }
}