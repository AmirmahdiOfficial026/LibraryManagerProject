namespace AllameDehkhoda.Presentation
{
    partial class frmMember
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
            frmBorrow = new ToolStripMenuItem();
            frmBook = new ToolStripMenuItem();
            گزارشاتToolStripMenuItem = new ToolStripMenuItem();
            frmReposrtBorrow = new ToolStripMenuItem();
            menuExit = new ToolStripMenuItem();
            groupBox1 = new GroupBox();
            dtpRegisterDate = new DateTimePicker();
            txtAddress = new TextBox();
            txtPhoneNumber = new TextBox();
            txtLastname = new TextBox();
            txtFirstname = new TextBox();
            txtSSN = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnAddMember = new Button();
            btnDeleteMember = new Button();
            btnRestoreMember = new Button();
            btnUpdateMember = new Button();
            btnClearForm = new Button();
            chkIsDeleted = new CheckBox();
            dgvMembers = new DataGridView();
            menuStrip1.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMembers).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { مدیریتToolStripMenuItem, گزارشاتToolStripMenuItem, menuExit });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(722, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // مدیریتToolStripMenuItem
            // 
            مدیریتToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { frmBorrow, frmBook });
            مدیریتToolStripMenuItem.Name = "مدیریتToolStripMenuItem";
            مدیریتToolStripMenuItem.Size = new Size(57, 20);
            مدیریتToolStripMenuItem.Text = "مدیریت";
            // 
            // frmBorrow
            // 
            frmBorrow.Name = "frmBorrow";
            frmBorrow.Size = new Size(143, 22);
            frmBorrow.Text = "مدیریت امانت";
            frmBorrow.Click += frmBorrow_Click;
            // 
            // frmBook
            // 
            frmBook.Name = "frmBook";
            frmBook.Size = new Size(143, 22);
            frmBook.Text = "مدیریت کتاب";
            frmBook.Click += frmBook_Click;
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
            frmReposrtBorrow.Size = new Size(180, 22);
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
            groupBox1.Controls.Add(dtpRegisterDate);
            groupBox1.Controls.Add(txtAddress);
            groupBox1.Controls.Add(txtPhoneNumber);
            groupBox1.Controls.Add(txtLastname);
            groupBox1.Controls.Add(txtFirstname);
            groupBox1.Controls.Add(txtSSN);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 178);
            groupBox1.Location = new Point(12, 27);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(707, 201);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            // 
            // dtpRegisterDate
            // 
            dtpRegisterDate.Location = new Point(19, 115);
            dtpRegisterDate.Name = "dtpRegisterDate";
            dtpRegisterDate.Size = new Size(221, 23);
            dtpRegisterDate.TabIndex = 5;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(100, 67);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(140, 23);
            txtAddress.TabIndex = 4;
            // 
            // txtPhoneNumber
            // 
            txtPhoneNumber.Location = new Point(100, 24);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(140, 23);
            txtPhoneNumber.TabIndex = 3;
            // 
            // txtLastname
            // 
            txtLastname.Location = new Point(466, 118);
            txtLastname.Name = "txtLastname";
            txtLastname.Size = new Size(145, 23);
            txtLastname.TabIndex = 2;
            // 
            // txtFirstname
            // 
            txtFirstname.Location = new Point(466, 72);
            txtFirstname.Name = "txtFirstname";
            txtFirstname.Size = new Size(145, 23);
            txtFirstname.TabIndex = 1;
            // 
            // txtSSN
            // 
            txtSSN.Location = new Point(466, 24);
            txtSSN.Name = "txtSSN";
            txtSSN.Size = new Size(145, 23);
            txtSSN.TabIndex = 0;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(268, 123);
            label6.Name = "label6";
            label6.Size = new Size(81, 15);
            label6.TabIndex = 5;
            label6.Text = "تاریخ عضویت :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(302, 75);
            label5.Name = "label5";
            label5.Size = new Size(40, 15);
            label5.TabIndex = 4;
            label5.Text = "آدرس :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(268, 27);
            label4.Name = "label4";
            label4.Size = new Size(74, 15);
            label4.TabIndex = 3;
            label4.Text = "شماره تماس :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(617, 126);
            label3.Name = "label3";
            label3.Size = new Size(75, 15);
            label3.TabIndex = 2;
            label3.Text = "نام خانوادگی :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(662, 75);
            label2.Name = "label2";
            label2.Size = new Size(30, 15);
            label2.TabIndex = 1;
            label2.Text = "نام  :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(646, 27);
            label1.Name = "label1";
            label1.Size = new Size(46, 15);
            label1.TabIndex = 0;
            label1.Text = "کدملی :";
            // 
            // btnAddMember
            // 
            btnAddMember.Location = new Point(38, 244);
            btnAddMember.Name = "btnAddMember";
            btnAddMember.Size = new Size(100, 25);
            btnAddMember.TabIndex = 6;
            btnAddMember.Text = "افزودن عضو";
            btnAddMember.UseVisualStyleBackColor = true;
            btnAddMember.Click += btnAddMember_Click;
            // 
            // btnDeleteMember
            // 
            btnDeleteMember.Location = new Point(144, 244);
            btnDeleteMember.Name = "btnDeleteMember";
            btnDeleteMember.Size = new Size(100, 25);
            btnDeleteMember.TabIndex = 7;
            btnDeleteMember.Text = "حذف عضو";
            btnDeleteMember.UseVisualStyleBackColor = true;
            btnDeleteMember.Click += btnDeleteMember_Click;
            // 
            // btnRestoreMember
            // 
            btnRestoreMember.Location = new Point(250, 244);
            btnRestoreMember.Name = "btnRestoreMember";
            btnRestoreMember.Size = new Size(100, 25);
            btnRestoreMember.TabIndex = 8;
            btnRestoreMember.Text = "بازیابی عضو";
            btnRestoreMember.UseVisualStyleBackColor = true;
            btnRestoreMember.Click += btnRestoreMember_Click;
            // 
            // btnUpdateMember
            // 
            btnUpdateMember.Location = new Point(356, 244);
            btnUpdateMember.Name = "btnUpdateMember";
            btnUpdateMember.Size = new Size(100, 25);
            btnUpdateMember.TabIndex = 9;
            btnUpdateMember.Text = "ویرایش عضو";
            btnUpdateMember.UseVisualStyleBackColor = true;
            btnUpdateMember.Click += btnUpdateMember_Click;
            // 
            // btnClearForm
            // 
            btnClearForm.Location = new Point(600, 244);
            btnClearForm.Name = "btnClearForm";
            btnClearForm.Size = new Size(100, 25);
            btnClearForm.TabIndex = 10;
            btnClearForm.Text = "پاک کردن فرم";
            btnClearForm.UseVisualStyleBackColor = true;
            btnClearForm.Click += btnClearForm_Click;
            // 
            // chkIsDeleted
            // 
            chkIsDeleted.AutoSize = true;
            chkIsDeleted.ForeColor = Color.Maroon;
            chkIsDeleted.Location = new Point(27, 292);
            chkIsDeleted.Name = "chkIsDeleted";
            chkIsDeleted.Size = new Size(162, 19);
            chkIsDeleted.TabIndex = 11;
            chkIsDeleted.Text = "نمایش عضو های حذف شده";
            chkIsDeleted.UseVisualStyleBackColor = true;
            chkIsDeleted.CheckedChanged += chkIsDeleted_CheckedChanged;
            // 
            // dgvMembers
            // 
            dgvMembers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMembers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMembers.Location = new Point(12, 330);
            dgvMembers.Name = "dgvMembers";
            dgvMembers.ReadOnly = true;
            dgvMembers.RightToLeft = RightToLeft.Yes;
            dgvMembers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMembers.Size = new Size(698, 192);
            dgvMembers.TabIndex = 18;
            dgvMembers.CellClick += dgvMembers_CellClick;
            // 
            // frmMember
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(722, 534);
            Controls.Add(chkIsDeleted);
            Controls.Add(dgvMembers);
            Controls.Add(groupBox1);
            Controls.Add(menuStrip1);
            Controls.Add(btnAddMember);
            Controls.Add(btnDeleteMember);
            Controls.Add(btnRestoreMember);
            Controls.Add(btnUpdateMember);
            Controls.Add(btnClearForm);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MainMenuStrip = menuStrip1;
            Name = "frmMember";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "مدیریت اعضا";
            Load += frmMember_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMembers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem مدیریتToolStripMenuItem;
        private ToolStripMenuItem frmBorrow;
        private ToolStripMenuItem frmBook;
        private ToolStripMenuItem گزارشاتToolStripMenuItem;
        private ToolStripMenuItem frmReposrtBorrow;
        private ToolStripMenuItem menuExit;
        private GroupBox groupBox1;
        private DateTimePicker dtpRegisterDate;
        private TextBox txtAddress;
        private TextBox txtPhoneNumber;
        private TextBox txtLastname;
        private TextBox txtFirstname;
        private TextBox txtSSN;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btnAddMember;
        private Button btnDeleteMember;
        private Button btnRestoreMember;
        private Button btnUpdateMember;
        private Button btnClearForm;
        private CheckBox chkIsDeleted;
        private DataGridView dgvMembers;
    }
}