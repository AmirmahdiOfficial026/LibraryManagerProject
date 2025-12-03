namespace AllameDehkhoda.Presentation
{
    partial class frmMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBox1 = new PictureBox();
            label1 = new Label();
            menuStrip1 = new MenuStrip();
            مدیریتToolStripMenuItem = new ToolStripMenuItem();
            frmBook = new ToolStripMenuItem();
            frmMember = new ToolStripMenuItem();
            frmBorrow = new ToolStripMenuItem();
            گزارشاتToolStripMenuItem = new ToolStripMenuItem();
            frmReportBorrow = new ToolStripMenuItem();
            frmReportBook = new ToolStripMenuItem();
            frmReportMember = new ToolStripMenuItem();
            ExitMenu = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.LibLogo;
            pictureBox1.Location = new Point(262, 51);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(275, 241);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("2  Badr", 27.7499962F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label1.Location = new Point(253, 310);
            label1.Name = "label1";
            label1.Size = new Size(294, 68);
            label1.TabIndex = 1;
            label1.Text = "سیستم مدیریت کتابخانه";
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { مدیریتToolStripMenuItem, گزارشاتToolStripMenuItem, ExitMenu });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 2;
            menuStrip1.Text = "menuStrip1";
            // 
            // مدیریتToolStripMenuItem
            // 
            مدیریتToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { frmBook, frmMember, frmBorrow });
            مدیریتToolStripMenuItem.Name = "مدیریتToolStripMenuItem";
            مدیریتToolStripMenuItem.Size = new Size(57, 20);
            مدیریتToolStripMenuItem.Text = "مدیریت";
            // 
            // frmBook
            // 
            frmBook.Name = "frmBook";
            frmBook.Size = new Size(171, 22);
            frmBook.Text = " بخش مدیریت کتاب";
            frmBook.Click += frmBook_Click;
            // 
            // frmMember
            // 
            frmMember.Name = "frmMember";
            frmMember.Size = new Size(171, 22);
            frmMember.Text = " بخش مدیریت اعضا";
            frmMember.Click += frmMember_Click;
            // 
            // frmBorrow
            // 
            frmBorrow.Name = "frmBorrow";
            frmBorrow.Size = new Size(171, 22);
            frmBorrow.Text = "بخش مدیریت امانت";
            frmBorrow.Click += frmBorrow_Click;
            // 
            // گزارشاتToolStripMenuItem
            // 
            گزارشاتToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { frmReportBorrow, frmReportBook, frmReportMember });
            گزارشاتToolStripMenuItem.Name = "گزارشاتToolStripMenuItem";
            گزارشاتToolStripMenuItem.Size = new Size(60, 20);
            گزارشاتToolStripMenuItem.Text = "گزارشات";
            // 
            // frmReportBorrow
            // 
            frmReportBorrow.Name = "frmReportBorrow";
            frmReportBorrow.Size = new Size(180, 22);
            frmReportBorrow.Text = "گزارش امانات";
            frmReportBorrow.Click += frmReportBorrow_Click;
            // 
            // frmReportBook
            // 
            frmReportBook.Name = "frmReportBook";
            frmReportBook.Size = new Size(180, 22);
            frmReportBook.Text = "گزارش کتاب";
            frmReportBook.Click += frmReportBook_Click;
            // 
            // frmReportMember
            // 
            frmReportMember.Name = "frmReportMember";
            frmReportMember.Size = new Size(180, 22);
            frmReportMember.Text = "گزارش اعضا";
            frmReportMember.Click += frmReportMember_Click;
            // 
            // ExitMenu
            // 
            ExitMenu.Name = "ExitMenu";
            ExitMenu.Size = new Size(44, 20);
            ExitMenu.Text = "خروج";
            ExitMenu.Click += ExitMenu_Click;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.SizableToolWindow;
            MainMenuStrip = menuStrip1;
            Name = "frmMain";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "سیستم مدیریت کتابخانه";
            Load += frmMain_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem مدیریتToolStripMenuItem;
        private ToolStripMenuItem frmBook;
        private ToolStripMenuItem frmMember;
        private ToolStripMenuItem frmBorrow;
        private ToolStripMenuItem گزارشاتToolStripMenuItem;
        private ToolStripMenuItem frmReportBorrow;
        private ToolStripMenuItem frmReportBook;
        private ToolStripMenuItem frmReportMember;
        private ToolStripMenuItem ExitMenu;
    }
}
