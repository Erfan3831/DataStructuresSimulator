using DataStructuresSimulator.PrintSystem;
using DataStructuresSimulator.BrowserSystem;

namespace DataStructuresSimulator.GUI
{
    public partial class MainForm : Form
    {
        private readonly PrintManager _printManager = new PrintManager();
        private readonly BrowserManager _browserManager = new BrowserManager();
        public MainForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnPrintManagement_Click(object sender, EventArgs e)
        {
            using (PrintManagementForm printForm =
                   new PrintManagementForm(_printManager))
            {
                printForm.ShowDialog(this);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnBrowserHistory_Click(object sender, EventArgs e)
        {
            using (BrowserManagementForm browserForm =
                    new BrowserManagementForm(_browserManager))
            {
                browserForm.ShowDialog(this);
            }
        }
    }
}
