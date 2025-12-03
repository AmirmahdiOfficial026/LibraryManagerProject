using Microsoft.Extensions.DependencyInjection;

namespace AllameDehkhoda.Presentation
{
    public partial class frmMain : Form
    {
        private readonly IServiceProvider _serviceProvider;
        public frmMain(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
        }

        private void frmMain_Load(object sender, EventArgs e)
        {

        }

        private void ExitMenu_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void frmBook_Click(object sender, EventArgs e)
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

        private void frmReportBook_Click(object sender, EventArgs e)
        {
            using var scope = _serviceProvider.CreateAsyncScope();
            var form = scope.ServiceProvider.GetRequiredService<frmReport>();
            form.SelectTabByName("bookReportTab");
            form.ShowDialog();
        }

        private void frmReportMember_Click(object sender, EventArgs e)
        {
            using var scope = _serviceProvider.CreateAsyncScope();
            var form = scope.ServiceProvider.GetRequiredService<frmReport>();
            form.SelectTabByName("memberReportTab");
            form.ShowDialog();
        }
    }
}
