namespace AllameDehkhoda.Presentation
{
    partial class frmBook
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
            frmMember = new ToolStripMenuItem();
            frmBorrow = new ToolStripMenuItem();
            گزارشاتToolStripMenuItem = new ToolStripMenuItem();
            frmReportBorrow = new ToolStripMenuItem();
            menuExit = new ToolStripMenuItem();
            groupBox1 = new GroupBox();
            cmbCategory = new ComboBox();
            numTotalCount = new NumericUpDown();
            numPublishYear = new NumericUpDown();
            txtISBN = new TextBox();
            txtAutherName = new TextBox();
            txtTitle = new TextBox();
            lblCategory = new Label();
            lblTotalCount = new Label();
            lblPublishYear = new Label();
            lblISBN = new Label();
            lblAutherName = new Label();
            lblTitle = new Label();
            btnAddBook = new Button();
            btnUpdateBook = new Button();
            btnRemoveBook = new Button();
            btnRestoreBook = new Button();
            btnClearForm = new Button();
            chkIsDeleted = new CheckBox();
            dgvBooks = new DataGridView();
            menuStrip1.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numTotalCount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPublishYear).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { مدیریتToolStripMenuItem, گزارشاتToolStripMenuItem, menuExit });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(720, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // مدیریتToolStripMenuItem
            // 
            مدیریتToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { frmMember, frmBorrow });
            مدیریتToolStripMenuItem.Name = "مدیریتToolStripMenuItem";
            مدیریتToolStripMenuItem.Size = new Size(57, 20);
            مدیریتToolStripMenuItem.Text = "مدیریت";
            // 
            // frmMember
            // 
            frmMember.Name = "frmMember";
            frmMember.Size = new Size(143, 22);
            frmMember.Text = "مدیریت اعضا";
            frmMember.Click += frmMember_Click;
            // 
            // frmBorrow
            // 
            frmBorrow.Name = "frmBorrow";
            frmBorrow.Size = new Size(143, 22);
            frmBorrow.Text = "مدیریت امانت";
            frmBorrow.Click += frmBorrow_Click;
            // 
            // گزارشاتToolStripMenuItem
            // 
            گزارشاتToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { frmReportBorrow });
            گزارشاتToolStripMenuItem.Name = "گزارشاتToolStripMenuItem";
            گزارشاتToolStripMenuItem.Size = new Size(60, 20);
            گزارشاتToolStripMenuItem.Text = "گزارشات";
            // 
            // frmReportBorrow
            // 
            frmReportBorrow.Name = "frmReportBorrow";
            frmReportBorrow.Size = new Size(136, 22);
            frmReportBorrow.Text = "گزارش امانت";
            frmReportBorrow.Click += frmReportBorrow_Click;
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
            groupBox1.Controls.Add(cmbCategory);
            groupBox1.Controls.Add(numTotalCount);
            groupBox1.Controls.Add(numPublishYear);
            groupBox1.Controls.Add(txtISBN);
            groupBox1.Controls.Add(txtAutherName);
            groupBox1.Controls.Add(txtTitle);
            groupBox1.Controls.Add(lblCategory);
            groupBox1.Controls.Add(lblTotalCount);
            groupBox1.Controls.Add(lblPublishYear);
            groupBox1.Controls.Add(lblISBN);
            groupBox1.Controls.Add(lblAutherName);
            groupBox1.Controls.Add(lblTitle);
            groupBox1.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(12, 27);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(696, 202);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(35, 131);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(151, 28);
            cmbCategory.TabIndex = 5;
            // 
            // numTotalCount
            // 
            numTotalCount.Location = new Point(35, 78);
            numTotalCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numTotalCount.Name = "numTotalCount";
            numTotalCount.Size = new Size(151, 27);
            numTotalCount.TabIndex = 4;
            numTotalCount.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // numPublishYear
            // 
            numPublishYear.Location = new Point(36, 26);
            numPublishYear.Maximum = new decimal(new int[] { 1800, 0, 0, 0 });
            numPublishYear.Minimum = new decimal(new int[] { 1800, 0, 0, 0 });
            numPublishYear.Name = "numPublishYear";
            numPublishYear.Size = new Size(150, 27);
            numPublishYear.TabIndex = 3;
            numPublishYear.Value = new decimal(new int[] { 1800, 0, 0, 0 });
            // 
            // txtISBN
            // 
            txtISBN.Location = new Point(380, 137);
            txtISBN.Name = "txtISBN";
            txtISBN.Size = new Size(180, 27);
            txtISBN.TabIndex = 2;
            // 
            // txtAutherName
            // 
            txtAutherName.Location = new Point(380, 85);
            txtAutherName.Name = "txtAutherName";
            txtAutherName.Size = new Size(180, 27);
            txtAutherName.TabIndex = 1;
            // 
            // txtTitle
            // 
            txtTitle.BackColor = SystemColors.Window;
            txtTitle.Location = new Point(380, 32);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(180, 27);
            txtTitle.TabIndex = 0;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(234, 140);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(80, 20);
            lblCategory.TabIndex = 2;
            lblCategory.Text = "دسته بندی:";
            // 
            // lblTotalCount
            // 
            lblTotalCount.AutoSize = true;
            lblTotalCount.Location = new Point(234, 80);
            lblTotalCount.Name = "lblTotalCount";
            lblTotalCount.Size = new Size(86, 20);
            lblTotalCount.TabIndex = 4;
            lblTotalCount.Text = "تعداد نسخه:";
            // 
            // lblPublishYear
            // 
            lblPublishYear.AutoSize = true;
            lblPublishYear.Location = new Point(239, 32);
            lblPublishYear.Name = "lblPublishYear";
            lblPublishYear.Size = new Size(81, 20);
            lblPublishYear.TabIndex = 3;
            lblPublishYear.Text = "سال انتشار:";
            // 
            // lblISBN
            // 
            lblISBN.AutoSize = true;
            lblISBN.Location = new Point(618, 140);
            lblISBN.Name = "lblISBN";
            lblISBN.Size = new Size(65, 20);
            lblISBN.TabIndex = 2;
            lblISBN.Text = "کدشابک:";
            // 
            // lblAutherName
            // 
            lblAutherName.AutoSize = true;
            lblAutherName.Location = new Point(604, 85);
            lblAutherName.Name = "lblAutherName";
            lblAutherName.Size = new Size(92, 20);
            lblAutherName.TabIndex = 1;
            lblAutherName.Text = "نام نویسنده: ";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(608, 35);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(88, 20);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "عنوان کتاب :";
            // 
            // btnAddBook
            // 
            btnAddBook.Location = new Point(16, 235);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(94, 36);
            btnAddBook.TabIndex = 6;
            btnAddBook.Text = "افزودن کتاب";
            btnAddBook.UseVisualStyleBackColor = true;
            btnAddBook.Click += btnAddBook_Click;
            // 
            // btnUpdateBook
            // 
            btnUpdateBook.Location = new Point(319, 235);
            btnUpdateBook.Name = "btnUpdateBook";
            btnUpdateBook.Size = new Size(102, 36);
            btnUpdateBook.TabIndex = 9;
            btnUpdateBook.Text = "ویرایش کتاب";
            btnUpdateBook.UseVisualStyleBackColor = true;
            btnUpdateBook.Click += btnUpdateBook_Click;
            // 
            // btnRemoveBook
            // 
            btnRemoveBook.Location = new Point(116, 235);
            btnRemoveBook.Name = "btnRemoveBook";
            btnRemoveBook.Size = new Size(94, 36);
            btnRemoveBook.TabIndex = 7;
            btnRemoveBook.Text = "حذف کتاب";
            btnRemoveBook.UseVisualStyleBackColor = true;
            btnRemoveBook.Click += btnRemoveBook_Click;
            // 
            // btnRestoreBook
            // 
            btnRestoreBook.Location = new Point(216, 235);
            btnRestoreBook.Name = "btnRestoreBook";
            btnRestoreBook.Size = new Size(97, 36);
            btnRestoreBook.TabIndex = 8;
            btnRestoreBook.Text = "بازگردانی کتاب";
            btnRestoreBook.UseVisualStyleBackColor = true;
            btnRestoreBook.Click += btnRestoreBook_Click;
            // 
            // btnClearForm
            // 
            btnClearForm.Location = new Point(596, 235);
            btnClearForm.Name = "btnClearForm";
            btnClearForm.Size = new Size(100, 36);
            btnClearForm.TabIndex = 10;
            btnClearForm.Text = "پاک کردن فرم";
            btnClearForm.UseVisualStyleBackColor = true;
            btnClearForm.Click += btnClearForm_Click;
            // 
            // chkIsDeleted
            // 
            chkIsDeleted.AutoSize = true;
            chkIsDeleted.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            chkIsDeleted.ForeColor = Color.Maroon;
            chkIsDeleted.Location = new Point(16, 290);
            chkIsDeleted.Name = "chkIsDeleted";
            chkIsDeleted.Size = new Size(178, 21);
            chkIsDeleted.TabIndex = 11;
            chkIsDeleted.Text = "نمایش کتاب های حذف شده";
            chkIsDeleted.UseVisualStyleBackColor = true;
            chkIsDeleted.CheckedChanged += chkIsDeleted_CheckedChanged;
            // 
            // dgvBooks
            // 
            dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBooks.Location = new Point(12, 331);
            dgvBooks.Name = "dgvBooks";
            dgvBooks.ReadOnly = true;
            dgvBooks.RightToLeft = RightToLeft.Yes;
            dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBooks.Size = new Size(700, 244);
            dgvBooks.TabIndex = 17;
            dgvBooks.CellClick += dgvBooks_CellClick;
            // 
            // frmBook
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(720, 587);
            Controls.Add(dgvBooks);
            Controls.Add(chkIsDeleted);
            Controls.Add(groupBox1);
            Controls.Add(btnClearForm);
            Controls.Add(menuStrip1);
            Controls.Add(btnRestoreBook);
            Controls.Add(btnAddBook);
            Controls.Add(btnRemoveBook);
            Controls.Add(btnUpdateBook);
            MainMenuStrip = menuStrip1;
            Name = "frmBook";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "مدیریت کتاب ها";
            Load += frmBook_Load_1;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numTotalCount).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPublishYear).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private GroupBox groupBox1;
        private NumericUpDown numTotalCount;
        private NumericUpDown numPublishYear;
        private TextBox txtISBN;
        private TextBox txtAutherName;
        private TextBox txtTitle;
        private Label lblCategory;
        private Label lblTotalCount;
        private Label lblPublishYear;
        private Label lblISBN;
        private Label lblAutherName;
        private Label lblTitle;
        private Button btnAddBook;
        private Button btnUpdateBook;
        private Button btnRemoveBook;
        private Button btnRestoreBook;
        private Button btnClearForm;
        private CheckBox chkIsDeleted;
        private DataGridView dgvBooks;
        private ToolStripMenuItem مدیریتToolStripMenuItem;
        private ToolStripMenuItem frmMember;
        private ToolStripMenuItem frmBorrow;
        private ToolStripMenuItem گزارشاتToolStripMenuItem;
        private ToolStripMenuItem frmReportBorrow;
        private ToolStripMenuItem menuExit;
        private ComboBox cmbCategory;
    }
}